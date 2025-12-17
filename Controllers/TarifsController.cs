using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionlocation.Data;
using gestionlocation.Models;

namespace gestionlocation.Controllers
{
    public class TarifsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TarifsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tarifs
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Tarifs.Include(t => t.TypeVehicule);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Tarifs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Tarifs == null)
            {
                return NotFound();
            }

            var tarif = await _context.Tarifs
                .Include(t => t.TypeVehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tarif == null)
            {
                return NotFound();
            }

            return View(tarif);
        }

        // GET: Tarifs/Create
        public IActionResult Create()
        {
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom");
            return View();
        }

        // POST: Tarifs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TypeVehiculeId,PrixJournalier,PrixHebdomadaire,PrixMensuel")] Tarif tarif)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tarif);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom", tarif.TypeVehiculeId);
            return View(tarif);
        }

        // GET: Tarifs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Tarifs == null)
            {
                return NotFound();
            }

            var tarif = await _context.Tarifs.FindAsync(id);
            if (tarif == null)
            {
                return NotFound();
            }
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom", tarif.TypeVehiculeId);
            return View(tarif);
        }

        // POST: Tarifs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TypeVehiculeId,PrixJournalier,PrixHebdomadaire,PrixMensuel")] Tarif tarif)
        {
            if (id != tarif.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tarif);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TarifExists(tarif.Id))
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
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom", tarif.TypeVehiculeId);
            return View(tarif);
        }

        // GET: Tarifs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Tarifs == null)
            {
                return NotFound();
            }

            var tarif = await _context.Tarifs
                .Include(t => t.TypeVehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tarif == null)
            {
                return NotFound();
            }

            return View(tarif);
        }

        // POST: Tarifs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Tarifs == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Tarifs'  is null.");
            }
            var tarif = await _context.Tarifs.FindAsync(id);
            if (tarif != null)
            {
                _context.Tarifs.Remove(tarif);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TarifExists(int id)
        {
          return (_context.Tarifs?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
