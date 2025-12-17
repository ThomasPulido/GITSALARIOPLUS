using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace SalarioPlus.Controllers
{
    public class EmpresasController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public EmpresasController(BdSalarioplusContext context)
        {
            _context = context;
        }

        // GET: Empresas/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Empresa());
        }

        // POST: Empresas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empresa empresa)
        {
            if (empresa == null)
                return BadRequest();

            // ✅ Validar contraseña en texto (la del input)
            if (string.IsNullOrWhiteSpace(empresa.ContrasenaEmpresaTexto))
                ModelState.AddModelError(nameof(Empresa.ContrasenaEmpresaTexto), "La contraseña es obligatoria.");

            // ✅ Validar correo (obligatorio)
            if (string.IsNullOrWhiteSpace(empresa.Correo))
                ModelState.AddModelError(nameof(Empresa.Correo), "El correo es obligatorio.");
            else
            {
                empresa.Correo = empresa.Correo.Trim();

                // Validación básica de email (sin complicarlo)
                var okEmail = Regex.IsMatch(
                    empresa.Correo,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase
                );

                if (!okEmail)
                    ModelState.AddModelError(nameof(Empresa.Correo), "Correo inválido.");
            }

            // ✅ Normalizar NIT (si llega con espacios)
            if (!string.IsNullOrWhiteSpace(empresa.Nit))
                empresa.Nit = empresa.Nit.Trim();

            // ✅ No validar el hash directamente
            ModelState.Remove(nameof(Empresa.ContrasenaEmpresa));

            // (Opcional) si tu modelo tiene navegación/colecciones que a veces molestan:
            // ModelState.Remove("Empleados"); // descomenta si te genera error de validación

            // ✅ Validar duplicados (recomendado)
            if (ModelState.IsValid)
            {
                // NIT duplicado
                if (!string.IsNullOrWhiteSpace(empresa.Nit))
                {
                    var nitExiste = await _context.Empresas.AnyAsync(e => e.Nit == empresa.Nit);
                    if (nitExiste)
                        ModelState.AddModelError(nameof(Empresa.Nit), "Ese NIT ya está registrado.");
                }

                // Correo duplicado (si lo quieres único)
                if (!string.IsNullOrWhiteSpace(empresa.Correo))
                {
                    var correoExiste = await _context.Empresas.AnyAsync(e => e.Correo != null && e.Correo.ToLower() == empresa.Correo.ToLower());
                    if (correoExiste)
                        ModelState.AddModelError(nameof(Empresa.Correo), "Ese correo ya está registrado.");
                }
            }

            if (!ModelState.IsValid)
                return View(empresa);

            // ✅ Hashear contraseña (SHA-256 como vienes usando)
            using (var sha256 = SHA256.Create())
            {
                empresa.ContrasenaEmpresa = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(empresa.ContrasenaEmpresaTexto)
                );
            }

            // No guardamos el texto plano
            empresa.ContrasenaEmpresaTexto = string.Empty;

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();

            // Redirige al Login (empresas)
            return RedirectToAction("Index", "Login");
        }

        // GET: Empresas
        public async Task<IActionResult> Index()
        {
            var empresas = await _context.Empresas.ToListAsync();
            return View(empresas);
        }

        // CERRAR SESIÓN EMPRESA
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
