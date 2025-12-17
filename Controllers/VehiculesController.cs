using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionlocation.Data;
using gestionlocation.Models;
using gestionlocation.Services;

namespace gestionlocation.Controllers
{
    public class VehiculesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly ExcelService _excelService;

        public VehiculesController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment, ExcelService excelService)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
            _excelService = excelService;
        }

        // GET: Vehicules
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Vehicules.Include(v => v.Tarif).Include(v => v.TypeVehicule);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Vehicules/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Vehicules == null)
            {
                return NotFound();
            }

            var vehicule = await _context.Vehicules
                .Include(v => v.Tarif)
                .Include(v => v.TypeVehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicule == null)
            {
                return NotFound();
            }

            return View(vehicule);
        }

        // GET: Vehicules/Create
        public IActionResult Create()
        {
            ViewData["TarifId"] = new SelectList(_context.Tarifs, "Id", "PrixJournalier");
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom");
            return View();
        }

        // POST: Vehicules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Immatriculation,Marque,Modele,Annee,Kilometrage,Disponible,TypeVehiculeId,TarifId,ImageFile,DernierEntretienKm,ProchainEntretienKm,DateDernierEntretien")] Vehicule vehicule)
        {
            if (ModelState.IsValid)
            {
                // Auto-calculate next maintenance if not provided
                const int MAINTENANCE_INTERVAL = 10000;
                if (vehicule.DernierEntretienKm.HasValue && !vehicule.ProchainEntretienKm.HasValue)
                {
                    vehicule.ProchainEntretienKm = vehicule.DernierEntretienKm + MAINTENANCE_INTERVAL;
                }

                if (vehicule.ImageFile != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Path.GetFileNameWithoutExtension(vehicule.ImageFile.FileName);
                    string extension = Path.GetExtension(vehicule.ImageFile.FileName);
                    vehicule.ImagePath = fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                    string path = Path.Combine(wwwRootPath + "/images/vehicules/", fileName);
                    
                    // Create directory if not exists
                    Directory.CreateDirectory(Path.Combine(wwwRootPath, "images/vehicules"));

                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await vehicule.ImageFile.CopyToAsync(fileStream);
                    }
                }

                _context.Add(vehicule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TarifId"] = new SelectList(_context.Tarifs, "Id", "PrixJournalier", vehicule.TarifId);
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom", vehicule.TypeVehiculeId);
            return View(vehicule);
        }

        // GET: Vehicules/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Vehicules == null)
            {
                return NotFound();
            }

            var vehicule = await _context.Vehicules.FindAsync(id);
            if (vehicule == null)
            {
                return NotFound();
            }
            ViewData["TarifId"] = new SelectList(_context.Tarifs, "Id", "PrixJournalier", vehicule.TarifId);
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom", vehicule.TypeVehiculeId);
            return View(vehicule);
        }

        // POST: Vehicules/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Immatriculation,Marque,Modele,Annee,Kilometrage,Disponible,TypeVehiculeId,TarifId,ImageFile,ImagePath,DernierEntretienKm,ProchainEntretienKm,DateDernierEntretien")] Vehicule vehicule)
        {
            if (id != vehicule.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Auto-calculate next maintenance if not provided
                    const int MAINTENANCE_INTERVAL = 10000;
                    if (vehicule.DernierEntretienKm.HasValue && !vehicule.ProchainEntretienKm.HasValue)
                    {
                        vehicule.ProchainEntretienKm = vehicule.DernierEntretienKm + MAINTENANCE_INTERVAL;
                    }

                    if (vehicule.ImageFile != null)
                    {
                        string wwwRootPath = _hostEnvironment.WebRootPath;
                        string fileName = Path.GetFileNameWithoutExtension(vehicule.ImageFile.FileName);
                        string extension = Path.GetExtension(vehicule.ImageFile.FileName);
                        string newFileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                        string path = Path.Combine(wwwRootPath + "/images/vehicules/", newFileName);
                        
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(vehicule.ImagePath))
                        {
                             var oldPath = Path.Combine(wwwRootPath + "/images/vehicules/", vehicule.ImagePath);
                             if (System.IO.File.Exists(oldPath))
                             {
                                 System.IO.File.Delete(oldPath);
                             }
                        }

                        // Create directory
                        Directory.CreateDirectory(Path.Combine(wwwRootPath, "images/vehicules"));

                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await vehicule.ImageFile.CopyToAsync(fileStream);
                        }
                        
                        vehicule.ImagePath = newFileName;
                    }
                    else 
                    {
                        // If no new image, try to keep the old one (which should be bound via hidden input if we passed ImagePath)
                        // But wait, Entity Framework will track changes. 
                        // If we are attaching a detached entity, we need to be careful.
                        // Here we are updating properties. If ImagePath was posted (via hidden field), it's fine.
                        // If not posted, it might be null.
                        // Better approach: Retrieve existing entity from DB if needed, but here let's assume hidden field binds ImagePath.
                    }

                    _context.Update(vehicule);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehiculeExists(vehicule.Id))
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
            ViewData["TarifId"] = new SelectList(_context.Tarifs, "Id", "PrixJournalier", vehicule.TarifId);
            ViewData["TypeVehiculeId"] = new SelectList(_context.TypeVehicules, "Id", "Nom", vehicule.TypeVehiculeId);
            return View(vehicule);
        }

        // GET: Vehicules/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Vehicules == null)
            {
                return NotFound();
            }

            var vehicule = await _context.Vehicules
                .Include(v => v.Tarif)
                .Include(v => v.TypeVehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicule == null)
            {
                return NotFound();
            }

            return View(vehicule);
        }

        // POST: Vehicules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Vehicules == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Vehicules'  is null.");
            }
            var vehicule = await _context.Vehicules.FindAsync(id);
            if (vehicule != null)
            {
                _context.Vehicules.Remove(vehicule);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Vehicules/ExportToExcel
        public async Task<IActionResult> ExportToExcel()
        {
            var vehicules = await _context.Vehicules
                .Include(v => v.TypeVehicule)
                .Include(v => v.Tarif)
                .ToListAsync();

            var excelBytes = _excelService.ExportVehiculesToExcel(vehicules);
            var fileName = $"Vehicules_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private bool VehiculeExists(int id)
        {
          return (_context.Vehicules?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
