using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;

namespace SalarioPlus.Controllers
{
    public class DetalleDesprendiblesController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public DetalleDesprendiblesController(BdSalarioplusContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var bdSalarioplusContext = _context.DetalleDesprendibles.Include(d => d.IddesprendibleNavigation).Include(d => d.IdhaberNavigation);
            return View(await bdSalarioplusContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDesprendible = await _context.DetalleDesprendibles
                .Include(d => d.IddesprendibleNavigation)
                .Include(d => d.IdhaberNavigation)
                .FirstOrDefaultAsync(m => m.Iddetalle == id);
            if (detalleDesprendible == null)
            {
                return NotFound();
            }

            return View(detalleDesprendible);
        }

        public IActionResult Create()
        {
            ViewData["Iddesprendible"] = new SelectList(_context.Desprendibles, "Iddesprendible", "Iddesprendible");
            ViewData["Idhaber"] = new SelectList(_context.Habers, "Idhaber", "Idhaber");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Iddetalle,Iddesprendible,Idhaber,Monto")] DetalleDesprendible detalleDesprendible)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleDesprendible);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Iddesprendible"] = new SelectList(_context.Desprendibles, "Iddesprendible", "Iddesprendible", detalleDesprendible.Iddesprendible);
            ViewData["Idhaber"] = new SelectList(_context.Habers, "Idhaber", "Idhaber", detalleDesprendible.Idhaber);
            return View(detalleDesprendible);
        }

  
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDesprendible = await _context.DetalleDesprendibles.FindAsync(id);
            if (detalleDesprendible == null)
            {
                return NotFound();
            }
            ViewData["Iddesprendible"] = new SelectList(_context.Desprendibles, "Iddesprendible", "Iddesprendible", detalleDesprendible.Iddesprendible);
            ViewData["Idhaber"] = new SelectList(_context.Habers, "Idhaber", "Idhaber", detalleDesprendible.Idhaber);
            return View(detalleDesprendible);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Iddetalle,Iddesprendible,Idhaber,Monto")] DetalleDesprendible detalleDesprendible)
        {
            if (id != detalleDesprendible.Iddetalle)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleDesprendible);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleDesprendibleExists(detalleDesprendible.Iddetalle))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Iddesprendible"] = new SelectList(_context.Desprendibles, "Iddesprendible", "Iddesprendible", detalleDesprendible.Iddesprendible);
            ViewData["Idhaber"] = new SelectList(_context.Habers, "Idhaber", "Idhaber", detalleDesprendible.Idhaber);
            return View(detalleDesprendible);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDesprendible = await _context.DetalleDesprendibles
                .Include(d => d.IddesprendibleNavigation)
                .Include(d => d.IdhaberNavigation)
                .FirstOrDefaultAsync(m => m.Iddetalle == id);
            if (detalleDesprendible == null)
            {
                return NotFound();
            }

            return View(detalleDesprendible);
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleDesprendible = await _context.DetalleDesprendibles.FindAsync(id);
            if (detalleDesprendible != null)
            {
                _context.DetalleDesprendibles.Remove(detalleDesprendible);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleDesprendibleExists(int id)
        {
            return _context.DetalleDesprendibles.Any(e => e.Iddetalle == id);
        }
    }
}
