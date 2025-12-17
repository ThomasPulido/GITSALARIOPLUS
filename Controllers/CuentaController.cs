using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SalarioPlus.Models;
using System.Security.Cryptography;
using System.Text;

namespace SalarioPlus.Controllers
{
    public class CuentaController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public CuentaController(BdSalarioplusContext context)
        {
            _context = context;
        }

        // ===================== PANEL CUENTA =====================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            var empresa = await _context.Empresas
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Idempresa == idEmpresa.Value);

            if (empresa == null) return RedirectToAction("Index", "Login");

            return View(empresa);
        }

        // ===================== CAMBIAR NOMBRE + NIT (REQUIERE CONTRASEÑA) ✅ =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarDatos(string nombre, string nit, string contrasenaActual)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            if (string.IsNullOrWhiteSpace(nombre))
            {
                TempData["Error"] = "El nombre es obligatorio.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(nit))
            {
                TempData["Error"] = "El NIT es obligatorio.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(contrasenaActual))
            {
                TempData["Error"] = "Debes confirmar tu contraseña para cambiar estos datos.";
                return RedirectToAction(nameof(Index));
            }

            var empresa = await _context.Empresas
                .FirstOrDefaultAsync(e => e.Idempresa == idEmpresa.Value);

            if (empresa == null) return RedirectToAction("Index", "Login");

            // 🔐 validar contraseña
            if (!ValidarPasswordEmpresa(empresa, contrasenaActual))
            {
                TempData["Error"] = "Contraseña incorrecta.";
                return RedirectToAction(nameof(Index));
            }

            empresa.Nombre = nombre.Trim();
            empresa.Nit = nit.Trim();

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("NombreEmpresa", empresa.Nombre);

            TempData["Ok"] = "Nombre y NIT actualizados correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ===================== CAMBIAR CORREO (REQUIERE CONTRASEÑA ACTUAL) =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarCorreo(string correoNuevo, string contrasenaActual)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            if (string.IsNullOrWhiteSpace(correoNuevo) || string.IsNullOrWhiteSpace(contrasenaActual))
            {
                TempData["Error"] = "Correo nuevo y contraseña actual son obligatorios.";
                return RedirectToAction(nameof(Index));
            }

            var empresa = await _context.Empresas.FirstOrDefaultAsync(e => e.Idempresa == idEmpresa.Value);
            if (empresa == null) return RedirectToAction("Index", "Login");

            if (!ValidarPasswordEmpresa(empresa, contrasenaActual))
            {
                TempData["Error"] = "Contraseña actual incorrecta.";
                return RedirectToAction(nameof(Index));
            }

            var nuevo = correoNuevo.Trim();

            // ✅ opcional: evitar correos repetidos entre empresas
            var existe = await _context.Empresas.AnyAsync(e => e.Idempresa != empresa.Idempresa && e.Correo == nuevo);
            if (existe)
            {
                TempData["Error"] = "Ese correo ya está usado por otra empresa.";
                return RedirectToAction(nameof(Index));
            }

            empresa.Correo = nuevo;
            await _context.SaveChangesAsync();

            TempData["Ok"] = "Correo actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ===================== CAMBIAR CONTRASEÑA =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarContrasena(string actual, string nueva, string confirmar)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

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

            if (nueva.Length < 6)
            {
                TempData["Error"] = "La contraseña nueva debe tener mínimo 6 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var empresa = await _context.Empresas.FirstOrDefaultAsync(e => e.Idempresa == idEmpresa.Value);
            if (empresa == null) return RedirectToAction("Index", "Login");

            if (!ValidarPasswordEmpresa(empresa, actual))
            {
                TempData["Error"] = "La contraseña actual es incorrecta.";
                return RedirectToAction(nameof(Index));
            }

            empresa.ContrasenaEmpresa = HashSha256Bytes(nueva);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "Contraseña actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ===================== ELIMINAR CUENTA (REQUIERE CONTRASEÑA + CONFIRMACIÓN) =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarCuenta(string contrasenaActual, string confirmacion)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            if (confirmacion?.Trim().ToUpperInvariant() != "ELIMINAR")
            {
                TempData["Error"] = "Escribe ELIMINAR para confirmar.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(contrasenaActual))
            {
                TempData["Error"] = "Debes escribir tu contraseña actual.";
                return RedirectToAction(nameof(Index));
            }

            var empresa = await _context.Empresas
                .Include(e => e.Empleados)
                .FirstOrDefaultAsync(e => e.Idempresa == idEmpresa.Value);

            if (empresa == null) return RedirectToAction("Index", "Login");

            if (!ValidarPasswordEmpresa(empresa, contrasenaActual))
            {
                TempData["Error"] = "Contraseña incorrecta.";
                return RedirectToAction(nameof(Index));
            }

            // ✅ borrar en orden seguro (sin depender de cascade)
            var idsEmpleados = empresa.Empleados.Select(x => x.Idempleado).ToList();

            var idsDespr = await _context.Desprendibles
                .Where(d => idsEmpleados.Contains(d.Idempleado))
                .Select(d => d.Iddesprendible)
                .ToListAsync();

            var detalles = await _context.DetalleDesprendibles
                .Where(dd => idsDespr.Contains(dd.Iddesprendible))
                .ToListAsync();
            _context.DetalleDesprendibles.RemoveRange(detalles);

            var desprendibles = await _context.Desprendibles
                .Where(d => idsEmpleados.Contains(d.Idempleado))
                .ToListAsync();
            _context.Desprendibles.RemoveRange(desprendibles);

            var empHab = await _context.EmpleadoHabers
                .Where(eh => idsEmpleados.Contains(eh.Idempleado))
                .ToListAsync();
            _context.EmpleadoHabers.RemoveRange(empHab);

            _context.Empleados.RemoveRange(empresa.Empleados);
            _context.Empresas.Remove(empresa);

            await _context.SaveChangesAsync();

            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ===================== CERRAR SESIÓN =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ===================== HELPERS =====================
        private static bool ValidarPasswordEmpresa(Empresa empresa, string passwordPlano)
        {
            var hash = HashSha256Bytes(passwordPlano);
            return empresa.ContrasenaEmpresa != null && hash.SequenceEqual(empresa.ContrasenaEmpresa);
        }

        private static byte[] HashSha256Bytes(string input)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }
}
