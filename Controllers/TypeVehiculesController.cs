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
    public class TypeVehiculesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TypeVehiculesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TypeVehicules
        public async Task<IActionResult> Index()
        {
              return _context.TypeVehicules != null ? 
                          View(await _context.TypeVehicules.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.TypeVehicules'  is null.");
        }

        // GET: TypeVehicules/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TypeVehicules == null)
            {
                return NotFound();
            }

            var typeVehicule = await _context.TypeVehicules
                .FirstOrDefaultAsync(m => m.Id == id);
            if (typeVehicule == null)
            {
                return NotFound();
            }

            return View(typeVehicule);
        }

        // GET: TypeVehicules/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TypeVehicules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Description")] TypeVehicule typeVehicule)
        {
            if (ModelState.IsValid)
            {
                _context.Add(typeVehicule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(typeVehicule);
        }

        // GET: TypeVehicules/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TypeVehicules == null)
            {
                return NotFound();
            }

            var typeVehicule = await _context.TypeVehicules.FindAsync(id);
            if (typeVehicule == null)
            {
                return NotFound();
            }
            return View(typeVehicule);
        }

        // POST: TypeVehicules/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description")] TypeVehicule typeVehicule)
        {
            if (id != typeVehicule.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(typeVehicule);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TypeVehiculeExists(typeVehicule.Id))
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
            return View(typeVehicule);
        }

        // GET: TypeVehicules/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.TypeVehicules == null)
            {
                return NotFound();
            }

            var typeVehicule = await _context.TypeVehicules
                .FirstOrDefaultAsync(m => m.Id == id);
            if (typeVehicule == null)
            {
                return NotFound();
            }

            return View(typeVehicule);
        }

        // POST: TypeVehicules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.TypeVehicules == null)
            {
                return Problem("Entity set 'ApplicationDbContext.TypeVehicules'  is null.");
            }
            var typeVehicule = await _context.TypeVehicules.FindAsync(id);
            if (typeVehicule != null)
            {
                _context.TypeVehicules.Remove(typeVehicule);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TypeVehiculeExists(int id)
        {
          return (_context.TypeVehicules?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
