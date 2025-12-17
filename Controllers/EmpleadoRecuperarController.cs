using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using SalarioPlus.Services;

namespace SalarioPlus.Controllers
{
    public class EmpleadoRecuperarController : Controller
    {
        private readonly BdSalarioplusContext _context;
        private readonly IEmailService _email;

        public EmpleadoRecuperarController(BdSalarioplusContext context, IEmailService email)
        {
            _context = context;
            _email = email;
        }

        // ===================== OLVIDÉ =====================
        [HttpGet]
        public IActionResult Olvide() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olvide(string correo)
        {
            ViewBag.Ok = "Si el correo está registrado, recibirás un enlace para restablecer tu contraseña.";

            if (string.IsNullOrWhiteSpace(correo))
                return View();

            correo = correo.Trim().ToLower();

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Correo != null && e.Correo.ToLower() == correo);

            if (empleado == null)
                return View();

            // 🔐 Token
            var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            var tokenHash = Sha256(token);

            empleado.ResetToken = tokenHash;
            empleado.ResetTokenExpira = DateTime.Now.AddMinutes(30);
            empleado.ResetTokenUsado = false;

            await _context.SaveChangesAsync();

            var link = Url.Action(
                "Restablecer",
                "EmpleadoRecuperar",
                new { token },
                Request.Scheme
            );

            var html = $@"
<h2>Restablecer contraseña</h2>
<p>
<a href='{link}'>Haz clic aquí para restablecer tu contraseña</a>
</p>
<p>Este enlace expira en 30 minutos.</p>";

            await _email.SendAsync(correo, "SalarioPlus - Recuperar contraseña", html);

            return View();
        }

        // ===================== RESTABLECER =====================
        [HttpGet]
        public async Task<IActionResult> Restablecer(string token)
        {
            var hash = Sha256(token);

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e =>
                e.ResetToken == hash &&
                e.ResetTokenExpira > DateTime.Now &&
                e.ResetTokenUsado == false
            );

            if (empleado == null)
                return View("TokenInvalido");

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restablecer(string token, string nueva, string confirmar)
        {
            if (nueva != confirmar)
            {
                ViewBag.Error = "Las contraseñas no coinciden";
                ViewBag.Token = token;
                return View();
            }

            var hash = Sha256(token);

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e =>
                e.ResetToken == hash &&
                e.ResetTokenExpira > DateTime.Now &&
                e.ResetTokenUsado == false
            );

            if (empleado == null)
                return View("TokenInvalido");

            empleado.Contrasena = nueva;
            empleado.ResetTokenUsado = true;
            empleado.ResetToken = null;
            empleado.ResetTokenExpira = null;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "EmpleadoLogin");
        }

        private static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
