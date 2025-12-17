using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SalarioPlus.Services;

namespace SalarioPlus.Controllers
{
    public class EmpleadoesController : Controller
    {
        private readonly BdSalarioplusContext _context;
        private readonly PasswordService _passwordService;

        public EmpleadoesController(BdSalarioplusContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        // ===================== INDEX =====================
        public async Task<IActionResult> Index()
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            var empleados = await _context.Empleados
                .AsNoTracking()
                .Where(e => e.Idempresa == idEmpresa.Value)
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return View(empleados);
        }

        // ===================== DETAILS =====================
        public async Task<IActionResult> Details(int? id)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");
            if (id == null) return NotFound();

            var empleado = await _context.Empleados
                .AsNoTracking()
                .Include(e => e.IdempresaNavigation)
                .FirstOrDefaultAsync(m => m.Idempleado == id && m.Idempresa == idEmpresa.Value);

            if (empleado == null) return NotFound();

            // ✅ Por seguridad: que nunca se muestre el hash si tu vista lo imprime
            empleado.Contrasena = "";
            return View(empleado);
        }

        // ===================== CREATE GET =====================
        [HttpGet]
        public IActionResult Create()
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            var empleado = new Empleado
            {
                Idempresa = idEmpresa.Value,
                SalarioBase = 0
            };

            return View(empleado);
        }

        // ===================== CREATE POST =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Documento,Correo,Contrasena,TipoContrato,SalarioBase")] Empleado empleado)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            // Nunca confiar en el form para Idempresa
            empleado.Idempresa = idEmpresa.Value;
            ModelState.Remove("IdempresaNavigation");

            // Validaciones básicas
            if (empleado.SalarioBase < 0)
                ModelState.AddModelError(nameof(Empleado.SalarioBase), "El salario base no puede ser negativo.");

            if (string.IsNullOrWhiteSpace(empleado.Correo))
                ModelState.AddModelError(nameof(Empleado.Correo), "El correo es obligatorio.");

            if (string.IsNullOrWhiteSpace(empleado.Contrasena))
                ModelState.AddModelError(nameof(Empleado.Contrasena), "La contraseña es obligatoria.");

            // Normalizar correo + validar único GLOBAL
            if (!string.IsNullOrWhiteSpace(empleado.Correo))
            {
                var correoNorm = empleado.Correo.Trim().ToLowerInvariant();
                empleado.Correo = correoNorm;

                var existeCorreo = await _context.Empleados.AnyAsync(e =>
                    e.Correo != null && e.Correo.ToLower() == correoNorm);

                if (existeCorreo)
                    ModelState.AddModelError(nameof(Empleado.Correo), "Ese correo ya está registrado por otro empleado.");
            }

            if (!ModelState.IsValid) return View(empleado);

            // ✅ Guardar hash en BD
            empleado.Contrasena = _passwordService.Hash(empleado.Contrasena);

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT GET =====================
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");
            if (id == null) return NotFound();

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Idempleado == id && e.Idempresa == idEmpresa.Value);

            if (empleado == null) return NotFound();

            // ✅ Para que NO aparezca el hash en el input
            empleado.Contrasena = "";
            return View(empleado);
        }

        // ===================== EDIT POST =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Idempleado,Nombre,Documento,Correo,Contrasena,TipoContrato,SalarioBase")] Empleado form)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");
            if (id != form.Idempleado) return NotFound();

            // 🔥 CLAVE: quitar validación obligatoria solo en Edit
            ModelState.Remove(nameof(Empleado.Contrasena));
            ModelState.Remove(nameof(Empleado.IdempresaNavigation));

            if (form.SalarioBase < 0)
                ModelState.AddModelError(nameof(Empleado.SalarioBase), "El salario base no puede ser negativo.");

            if (string.IsNullOrWhiteSpace(form.Correo))
                ModelState.AddModelError(nameof(Empleado.Correo), "El correo es obligatorio.");

            // Normalizar correo + validar único (excluyendo el mismo empleado)
            if (!string.IsNullOrWhiteSpace(form.Correo))
            {
                var correoNorm = form.Correo.Trim().ToLowerInvariant();
                form.Correo = correoNorm;

                var existeCorreo = await _context.Empleados.AnyAsync(e =>
                    e.Correo != null &&
                    e.Correo.ToLower() == correoNorm &&
                    e.Idempleado != form.Idempleado);

                if (existeCorreo)
                    ModelState.AddModelError(nameof(Empleado.Correo), "Ese correo ya está registrado por otro empleado.");
            }

            if (!ModelState.IsValid) return View(form);

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Idempleado == id && e.Idempresa == idEmpresa.Value);

            if (empleado == null) return NotFound();

            // ✅ Campos normales
            empleado.Nombre = form.Nombre;
            empleado.Documento = form.Documento;
            empleado.Correo = form.Correo;
            empleado.TipoContrato = form.TipoContrato;
            empleado.SalarioBase = form.SalarioBase;

            // 🔐 SOLO si escribieron una nueva contraseña
            if (!string.IsNullOrWhiteSpace(form.Contrasena))
            {
                empleado.Contrasena = _passwordService.Hash(form.Contrasena);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // ===================== DELETE GET =====================
        public async Task<IActionResult> Delete(int? id)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");
            if (id == null) return NotFound();

            var empleado = await _context.Empleados
                .AsNoTracking()
                .Include(e => e.IdempresaNavigation)
                .FirstOrDefaultAsync(m => m.Idempleado == id && m.Idempresa == idEmpresa.Value);

            if (empleado == null) return NotFound();

            // ✅ Nunca mostrar hash
            empleado.Contrasena = "";

            // 🔍 Última actividad = último desprendible
            var ultima = await _context.Desprendibles
                .Where(d => d.Idempleado == id.Value)
                .OrderByDescending(d => d.FechaEnvio) // cambia si tu campo se llama distinto
                .Select(d => (DateTime?)d.FechaEnvio)
                .FirstOrDefaultAsync();

            int dias = ultima == null ? 999999 : (int)Math.Floor((DateTime.Now - ultima.Value).TotalDays);
            bool puede = ultima == null || dias >= 90;

            var vm = new SalarioPlus.ViewModels.EmpleadoDeleteViewModel
            {
                Empleado = empleado,
                UltimaActividad = ultima,
                DiasInactividad = dias,
                PuedeEliminar = puede,
                MotivoBloqueo = puede
                    ? ""
                    : $"No puedes eliminar: el empleado tuvo actividad hace {dias} días. Deben pasar 90 días."
            };

            return View(vm);
        }


        // ===================== DELETE POST =====================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Idempleado == id && e.Idempresa == idEmpresa.Value);

            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
