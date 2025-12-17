using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using SalarioPlus.ViewModels;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SalarioPlus.Controllers
{
    public class EmpleadoHabersController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public EmpleadoHabersController(BdSalarioplusContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var idEmpresa = HttpContext.Session.GetInt32("IdEmpresa");
            if (idEmpresa == null) return RedirectToAction("Index", "Login");

            var empleados = await _context.Empleados
                .Where(e => e.Idempresa == idEmpresa)
                .ToListAsync();

            var haberes = await _context.EmpleadoHabers
                .Include(x => x.IdhaberNavigation)
                .Include(x => x.IdempleadoNavigation)
                .Where(x => x.IdempleadoNavigation.Idempresa == idEmpresa)
                .ToListAsync();

            var resultado = new List<EmpleadoHaberResumenVM>();

            foreach (var emp in empleados)
            {
                decimal pagos = 0;
                decimal deducciones = 0;

                foreach (var h in haberes.Where(x => x.Idempleado == emp.Idempleado))
                {
                    if (h.IdhaberNavigation.TipoConcepto == TipoConcepto.PagoEmpleado)
                        pagos += h.MontoHaber;
                    else if (h.IdhaberNavigation.TipoConcepto == TipoConcepto.DeduccionEmpleado)
                        deducciones += h.MontoHaber;
                }

                resultado.Add(new EmpleadoHaberResumenVM
                {
                    IdEmpleado = emp.Idempleado,
                    NombreEmpleado = emp.Nombre,
                    SalarioTotal = pagos - deducciones
                });
            }

            return View(resultado);
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();

            var haberes = await _context.Habers.ToListAsync();
            var asignados = await _context.EmpleadoHabers
                .Where(x => x.Idempleado == id)
                .ToListAsync();

            var vm = new EmpleadoHaberesEdicionVM
            {
                IdEmpleado = empleado.Idempleado,
                NombreEmpleado = empleado.Nombre,
                SalarioBase = empleado.SalarioBase,
                Haberes = haberes.Select(h => new HaberAsignadoViewModel
                {
                    IdHaber = h.Idhaber,
                    NombreHaber = h.Nombre,
                    Asignado = asignados.Any(a => a.Idhaber == h.Idhaber),
                    Monto = asignados.FirstOrDefault(a => a.Idhaber == h.Idhaber)?.MontoHaber ?? 0,
                    Tipo = h.TipoConcepto
                }).ToList()
            };

            return View(vm);
        }

        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmpleadoHaberesEdicionVM model)
        {
            var empleado = await _context.Empleados
                .Include(e => e.EmpleadoHabers)
                .FirstOrDefaultAsync(e => e.Idempleado == model.IdEmpleado);

            if (empleado == null)
                return NotFound();

            // ✅ 1) Blindaje: NO permitir negativos (ni por UI ni por POST)
            foreach (var h in model.Haberes)
            {
                if (h.Monto < 0)
                    h.Monto = 0;

                // opcional: si no está asignado, no guardes monto
                if (!h.Asignado)
                    h.Monto = 0;
            }

            // ✅ 2) Guardado
            foreach (var h in model.Haberes)
            {
                var existente = empleado.EmpleadoHabers.FirstOrDefault(x => x.Idhaber == h.IdHaber);

                if (h.Asignado)
                {
                    if (existente == null)
                    {
                        empleado.EmpleadoHabers.Add(new EmpleadoHaber
                        {
                            Idhaber = h.IdHaber,
                            MontoHaber = h.Monto
                        });
                    }
                    else
                    {
                        existente.MontoHaber = h.Monto;
                    }
                }
                else
                {
                    if (existente != null)
                        _context.EmpleadoHabers.Remove(existente);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}