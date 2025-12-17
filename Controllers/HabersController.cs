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
    public class HabersController : Controller
    {
        private readonly BdSalarioplusContext _context;

        public HabersController(BdSalarioplusContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Habers.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var haber = await _context.Habers
                .FirstOrDefaultAsync(m => m.Idhaber == id);
            if (haber == null)
            {
                return NotFound();
            }

            return View(haber);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idhaber,Nombre,Descripcion")] Haber haber)
        {
            if (ModelState.IsValid)
            {
                _context.Add(haber);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(haber);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var haber = await _context.Habers.FindAsync(id);
            if (haber == null)
            {
                return NotFound();
            }
            return View(haber);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idhaber,Nombre,Descripcion")] Haber haber)
        {
            if (id != haber.Idhaber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(haber);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HaberExists(haber.Idhaber))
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
            return View(haber);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var haber = await _context.Habers
                .FirstOrDefaultAsync(m => m.Idhaber == id);
            if (haber == null)
            {
                return NotFound();
            }

            return View(haber);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var haber = await _context.Habers.FindAsync(id);
            if (haber != null)
            {
                _context.Habers.Remove(haber);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HaberExists(int id)
        {
            return _context.Habers.Any(e => e.Idhaber == id);
        }
    }
}
