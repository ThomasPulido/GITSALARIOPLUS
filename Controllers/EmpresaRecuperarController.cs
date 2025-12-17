using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using SalarioPlus.Services;

namespace SalarioPlus.Controllers
{
    public class EmpresaRecuperarController : Controller
    {
        private readonly BdSalarioplusContext _context;
        private readonly IEmailService _email;

        public EmpresaRecuperarController(BdSalarioplusContext context, IEmailService email)
        {
            _context = context;
            _email = email;
        }

        // ===================== OLVIDÉ CONTRASEÑA (EMPRESA) =====================
        [HttpGet]
        public IActionResult Olvide()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olvide(string correo)
        {
            ViewBag.Ok = "Si el correo está registrado, te llegará un enlace para restablecer tu contraseña.";

            if (string.IsNullOrWhiteSpace(correo))
                return View();

            correo = correo.Trim().ToLowerInvariant();

            var empresa = await _context.Empresas
                .FirstOrDefaultAsync(e => e.Correo != null && e.Correo.ToLower() == correo);

            if (empresa == null)
                return View();

            // token + hash
            var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            var tokenHash = Sha256(token);

            // invalidar tokens previos no usados (opcional)
            var prev = await _context.EmpresaResetTokens
                .Where(t => t.IdEmpresa == empresa.Idempresa && t.UsedAt == null && t.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var t in prev)
                t.ExpiresAt = DateTime.UtcNow.AddSeconds(-1);

            // guardar token
            var reset = new EmpresaResetToken
            {
                IdEmpresa = empresa.Idempresa,
                TokenHash = tokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30),
                UsedAt = null
            };

            _context.EmpresaResetTokens.Add(reset);
            await _context.SaveChangesAsync();

            // link robusto
            var path = Url.Action("Restablecer", "EmpresaRecuperar", new { token });
            if (string.IsNullOrWhiteSpace(path))
            {
                ViewBag.Error = "No se pudo generar el enlace de recuperación.";
                return View();
            }

            var link = $"{Request.Scheme}://{Request.Host}{path}";

            var html = $@"
<div style='font-family:Arial,sans-serif'>
  <h2>Restablecer contraseña - SalarioPlus (Empresa)</h2>
  <p>Recibimos una solicitud para restablecer la contraseña de tu cuenta de empresa.</p>
  <p>
    <a href='{link}' style='display:inline-block;padding:10px 16px;border-radius:10px;background:#0ea5e9;color:#0b1220;text-decoration:none;font-weight:700'>
      Restablecer contraseña
    </a>
  </p>
  <p style='color:#64748b'>Este enlace expira en 30 minutos.</p>
  <p style='color:#64748b'>Si no fuiste tú, ignora este correo.</p>
</div>";

            try
            {
                await _email.SendAsync(correo, "SalarioPlus - Restablecer contraseña (Empresa)", html);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "No se pudo enviar el correo. Detalle: " + ex.Message;
            }

            return View();
        }

        // ===================== RESTABLECER (GET) =====================
        [HttpGet]
        public async Task<IActionResult> Restablecer(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return View("TokenInvalido");

            var tokenHash = Sha256(token);

            var reset = await _context.EmpresaResetTokens
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);

            if (reset == null || reset.UsedAt != null || reset.ExpiresAt < DateTime.UtcNow)
                return View("TokenInvalido");

            ViewBag.Token = token;
            return View();
        }

        // ===================== RESTABLECER (POST) =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restablecer(string token, string nueva, string confirmar)
        {
            if (string.IsNullOrWhiteSpace(token))
                return View("TokenInvalido");

            if (string.IsNullOrWhiteSpace(nueva) || nueva.Length < 4)
            {
                ViewBag.Error = "La contraseña debe tener al menos 4 caracteres (por ahora).";
                ViewBag.Token = token;
                return View();
            }

            if (nueva != confirmar)
            {
                ViewBag.Error = "Las contraseñas no coinciden.";
                ViewBag.Token = token;
                return View();
            }

            var tokenHash = Sha256(token);

            var reset = await _context.EmpresaResetTokens
                .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);

            if (reset == null || reset.UsedAt != null || reset.ExpiresAt < DateTime.UtcNow)
                return View("TokenInvalido");

            var empresa = await _context.Empresas
                .FirstOrDefaultAsync(e => e.Idempresa == reset.IdEmpresa);

            if (empresa == null)
                return View("TokenInvalido");

            // ✅ OJO: aquí tú estás usando ContrasenaEmpresa varbinary(32).
            // Si ya tienes PasswordService, úsalo. Si no, por ahora lo dejamos como HASH SHA256.
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(nueva));
                empresa.ContrasenaEmpresa = bytes; // varbinary(32)
            }

            reset.UsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Contraseña actualizada. Ya puedes iniciar sesión como empresa.";
            return RedirectToAction("Index", "Login");
        }

        private static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
