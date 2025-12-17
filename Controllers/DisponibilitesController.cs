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
    public class DisponibilitesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DisponibilitesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Disponibilites
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Disponibilites.Include(d => d.Vehicule);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Disponibilites/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Disponibilites == null)
            {
                return NotFound();
            }

            var disponibilite = await _context.Disponibilites
                .Include(d => d.Vehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (disponibilite == null)
            {
                return NotFound();
            }

            return View(disponibilite);
        }

        // GET: Disponibilites/Create
        public IActionResult Create()
        {
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation");
            return View();
        }

        // POST: Disponibilites/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,VehiculeId,DateDebut,DateFin,EstDisponible")] Disponibilite disponibilite)
        {
            if (ModelState.IsValid)
            {
                _context.Add(disponibilite);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation", disponibilite.VehiculeId);
            return View(disponibilite);
        }

        // GET: Disponibilites/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Disponibilites == null)
            {
                return NotFound();
            }

            var disponibilite = await _context.Disponibilites.FindAsync(id);
            if (disponibilite == null)
            {
                return NotFound();
            }
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation", disponibilite.VehiculeId);
            return View(disponibilite);
        }

        // POST: Disponibilites/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,VehiculeId,DateDebut,DateFin,EstDisponible")] Disponibilite disponibilite)
        {
            if (id != disponibilite.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(disponibilite);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DisponibiliteExists(disponibilite.Id))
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
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation", disponibilite.VehiculeId);
            return View(disponibilite);
        }

        // GET: Disponibilites/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Disponibilites == null)
            {
                return NotFound();
            }

            var disponibilite = await _context.Disponibilites
                .Include(d => d.Vehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (disponibilite == null)
            {
                return NotFound();
            }

            return View(disponibilite);
        }

        // POST: Disponibilites/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Disponibilites == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Disponibilites'  is null.");
            }
            var disponibilite = await _context.Disponibilites.FindAsync(id);
            if (disponibilite != null)
            {
                _context.Disponibilites.Remove(disponibilite);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DisponibiliteExists(int id)
        {
          return (_context.Disponibilites?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
