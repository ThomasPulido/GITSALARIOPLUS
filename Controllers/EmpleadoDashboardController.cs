using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SalarioPlus.Models;
using SalarioPlus.ViewModels;

namespace SalarioPlus.Controllers
{
    public class EmpleadoDashboardController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public EmpleadoDashboardController(BdSalarioplusContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Inicio()
        {
            var idEmpleado = HttpContext.Session.GetInt32("IdEmpleado");

            // Si no hay sesión -> volver al login de empleados
            if (idEmpleado == null)
            {
                return RedirectToAction("Index", "EmpleadoLogin");
            }

            // Traer empleado + empresa
            var empleado = await _context.Empleados
                .Include(e => e.IdempresaNavigation)
                .FirstOrDefaultAsync(e => e.Idempleado == idEmpleado.Value);

            if (empleado == null)
            {
                HttpContext.Session.Remove("IdEmpleado");
                return RedirectToAction("Index", "EmpleadoLogin");
            }

            // Traer desprendibles reales de la BD para ese empleado
            var desprendibles = await _context.Desprendibles
                .Where(d => d.Idempleado == idEmpleado.Value)
                .OrderByDescending(d => d.FechaEnvio)   // más recientes primero
                .ToListAsync();

            var vm = new EmpleadoDashboardViewModel
            {
                IdEmpleado = empleado.Idempleado,
                NombreEmpleado = empleado.Nombre,
                NombreEmpresa = empleado.IdempresaNavigation?.Nombre ?? "Sin empresa",
                TipoContrato = empleado.TipoContrato ?? "No especificado",
                Desprendibles = desprendibles.Select(d => new DesprendibleResumen
                {
                    IdDesprendible = d.Iddesprendible,
                    Periodo = d.Periodo,
                    SalarioBase = d.SalarioBase,
                    SalarioTotal = d.SalarioTotal,
                    // Usamos la fecha real de envío desde la BD
                    FechaCreacion = d.FechaEnvio
                }).ToList()
            };

            return View(vm);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IdEmpleado");
            return RedirectToAction("Index", "Home");
        }
    }
}
