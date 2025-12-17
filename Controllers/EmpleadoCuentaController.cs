using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SalarioPlus.Models;
using SalarioPlus.Services;

namespace SalarioPlus.Controllers
{
    public class EmpleadoCuentaController : Controller
    {
        private readonly BdSalarioplusContext _context;
        private readonly PasswordService _passwordService;

        public EmpleadoCuentaController(BdSalarioplusContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        // ===================== PANEL CUENTA =====================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var idEmpleado = HttpContext.Session.GetInt32("IdEmpleado");
            if (idEmpleado == null) return RedirectToAction("Index", "EmpleadoLogin");

            var empleado = await _context.Empleados
                .Include(e => e.IdempresaNavigation)
                .FirstOrDefaultAsync(e => e.Idempleado == idEmpleado.Value);

            if (empleado == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "EmpleadoLogin");
            }

            // nunca mandar el hash a la vista
            empleado.Contrasena = "";
            return View(empleado);
        }

        // ===================== CAMBIAR CORREO (REQUIERE CONTRASEÑA ACTUAL) =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarCorreo(string correoNuevo, string contrasenaActual)
        {
            var idEmpleado = HttpContext.Session.GetInt32("IdEmpleado");
            if (idEmpleado == null) return RedirectToAction("Index", "EmpleadoLogin");

            if (string.IsNullOrWhiteSpace(correoNuevo) || string.IsNullOrWhiteSpace(contrasenaActual))
            {
                TempData["Error"] = "Correo nuevo y contraseña actual son obligatorios.";
                return RedirectToAction(nameof(Index));
            }

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.Idempleado == idEmpleado.Value);
            if (empleado == null) return RedirectToAction("Index", "EmpleadoLogin");

            // validar contraseña actual
            if (!_passwordService.Verify(contrasenaActual, empleado.Contrasena))
            {
                TempData["Error"] = "Contraseña actual incorrecta.";
                return RedirectToAction(nameof(Index));
            }

            var correo = correoNuevo.Trim().ToLowerInvariant();

            // correo único GLOBAL (sin importar empresa)
            var existe = await _context.Empleados.AnyAsync(e =>
                e.Idempleado != empleado.Idempleado &&
                e.Correo != null &&
                e.Correo.ToLower() == correo);

            if (existe)
            {
                TempData["Error"] = "Ese correo ya está registrado por otro empleado.";
                return RedirectToAction(nameof(Index));
            }

            empleado.Correo = correo;
            await _context.SaveChangesAsync();

            TempData["Ok"] = "Correo actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ===================== CAMBIAR CONTRASEÑA =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarContrasena(string actual, string nueva, string confirmar)
        {
            var idEmpleado = HttpContext.Session.GetInt32("IdEmpleado");
            if (idEmpleado == null) return RedirectToAction("Index", "EmpleadoLogin");

            if (string.IsNullOrWhiteSpace(actual) || string.IsNullOrWhiteSpace(nueva) || string.IsNullOrWhiteSpace(confirmar))
            {
                TempData["Error"] = "Todos los campos de contraseña son obligatorios.";
                return RedirectToAction(nameof(Index));
            }

            if (nueva != confirmar)
            {
                TempData["Error"] = "Las contraseñas no coinciden.";
                return RedirectToAction(nameof(Index));
            }

            // regla mínima (ajústala si quieres)
            if (nueva.Length < 6)
            {
                TempData["Error"] = "La contraseña debe tener mínimo 6 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.Idempleado == idEmpleado.Value);
            if (empleado == null) return RedirectToAction("Index", "EmpleadoLogin");

            if (!_passwordService.Verify(actual, empleado.Contrasena))
            {
                TempData["Error"] = "La contraseña actual es incorrecta.";
                return RedirectToAction(nameof(Index));
            }

            empleado.Contrasena = _passwordService.Hash(nueva);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "Contraseña actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ===================== CERRAR SESIÓN =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "EmpleadoLogin");
        }
    }
}
