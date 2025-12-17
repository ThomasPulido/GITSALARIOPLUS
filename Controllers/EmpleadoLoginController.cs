using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SalarioPlus.Models;
using SalarioPlus.Services;
using System.Security.Cryptography;

namespace SalarioPlus.Controllers
{
    public class EmpleadoLoginController : Controller
    {
        private readonly BdSalarioplusContext _context;
        private readonly IEmailService _emailService;
        private readonly PasswordService _passwordService;

        public EmpleadoLoginController(BdSalarioplusContext context, IEmailService emailService, PasswordService passwordService)
        {
            _context = context;
            _emailService = emailService;
            _passwordService = passwordService;
        }

        // ===================== LOGIN =====================

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string documento, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(documento) || string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Documento y contraseña son obligatorios.";
                return View();
            }

            var empleado = await _context.Empleados
                .Include(e => e.IdempresaNavigation)
                .FirstOrDefaultAsync(e => e.Documento == documento);

            if (empleado == null)
            {
                ViewBag.Error = "El documento no existe.";
                return View();
            }

            // ✅ Validar contra HASH
            if (!_passwordService.Verify(contrasena, empleado.Contrasena))
            {
                ViewBag.Error = "Contraseña incorrecta.";
                return View();
            }

            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("IdEmpleado", empleado.Idempleado);
            HttpContext.Session.SetString("NombreEmpleado", empleado.Nombre);

            return RedirectToAction("Inicio", "EmpleadoDashboard");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // ===================== RECUPERAR CONTRASEÑA =====================

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string correo)
        {
            // ✅ Mensaje genérico siempre
            ViewBag.Ok = "Si el correo existe, se enviará un link de recuperación.";

            if (string.IsNullOrWhiteSpace(correo))
            {
                ViewBag.Error = "Ingresa tu correo.";
                return View();
            }

            correo = correo.Trim().ToLowerInvariant();

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e =>
                e.Correo != null && e.Correo.ToLower() == correo);

            if (empleado == null)
                return View();

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

            empleado.ResetToken = token;
            empleado.ResetTokenExpira = DateTime.Now.AddMinutes(30);
            empleado.ResetTokenUsado = false;

            await _context.SaveChangesAsync();

            var link = Url.Action("ResetPassword", "EmpleadoLogin", new { token }, Request.Scheme);

            // (en local) si link sale null, al menos no explota
            if (string.IsNullOrWhiteSpace(link))
                return View();

            await _emailService.SendAsync(
                empleado.Correo!,
                "Recuperación de contraseña - SalarioPlus",
                $@"
<h2>Recuperación de contraseña</h2>
<p>Haz clic para crear una nueva contraseña. Este link expira en 30 minutos.</p>
<p><a href='{link}'>{link}</a></p>
<p>Si tú no pediste este cambio, ignora este correo.</p>"
            );

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return BadRequest();

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.ResetToken == token);

            if (empleado == null ||
                empleado.ResetTokenUsado ||
                empleado.ResetTokenExpira == null ||
                empleado.ResetTokenExpira < DateTime.Now)
            {
                return View("ResetInvalid");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string token, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(nuevaContrasena))
            {
                ViewBag.Error = "Token y nueva contraseña son obligatorios.";
                ViewBag.Token = token;
                return View();
            }

            if (nuevaContrasena.Length < 6)
            {
                ViewBag.Error = "La contraseña debe tener mínimo 6 caracteres.";
                ViewBag.Token = token;
                return View();
            }

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.ResetToken == token);

            if (empleado == null ||
                empleado.ResetTokenUsado ||
                empleado.ResetTokenExpira == null ||
                empleado.ResetTokenExpira < DateTime.Now)
            {
                return View("ResetInvalid");
            }

            // ✅ Guardar HASH
            empleado.Contrasena = _passwordService.Hash(nuevaContrasena);

            // invalidar token
            empleado.ResetTokenUsado = true;
            empleado.ResetToken = null;
            empleado.ResetTokenExpira = null;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Contraseña actualizada. Ya puedes iniciar sesión.";
            return RedirectToAction("Index");
        }
    }
}
