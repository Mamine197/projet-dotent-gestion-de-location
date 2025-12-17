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
    public class LocationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PdfService _pdfService;
        private readonly EmailService _emailService;
        private readonly ExcelService _excelService;

        public LocationsController(ApplicationDbContext context, PdfService pdfService, EmailService emailService, ExcelService excelService)
        {
            _context = context;
            _pdfService = pdfService;
            _emailService = emailService;
            _excelService = excelService;
        }

        // GET: Locations
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Locations.Include(l => l.Client).Include(l => l.Employe).Include(l => l.Vehicule);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Locations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Locations == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Employe)
                .Include(l => l.Vehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // GET: Locations/Create
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Nom");
            ViewData["EmployeId"] = new SelectList(_context.Employes, "Id", "Nom");
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation");
            return View();
        }

        // POST: Locations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ClientId,VehiculeId,DateDebut,DateFin,Statut,PrixTotal,EmployeId")] Location location)
        {
            // Set timestamps default
            location.CreeLe = DateTime.UtcNow;

            if (ModelState.IsValid)
            {
                _context.Add(location);
                await _context.SaveChangesAsync();

                // Load related data for email
                await _context.Entry(location)
                    .Reference(l => l.Client)
                    .Query()
                    .Include(c => c.User)
                    .LoadAsync();
                await _context.Entry(location).Reference(l => l.Vehicule).LoadAsync();
                if (location.EmployeId != null)
                {
                    await _context.Entry(location).Reference(l => l.Employe).LoadAsync();
                }

                // Generate PDF Contract
                var pdfBytes = _pdfService.GenerateContractPdf(location);

                // Send confirmation email with PDF
                await _emailService.SendLocationConfirmationAsync(location, pdfBytes);

                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Nom", location.ClientId);
            ViewData["EmployeId"] = new SelectList(_context.Employes, "Id", "Nom", location.EmployeId);
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation", location.VehiculeId);
            return View(location);
        }

        // GET: Locations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Locations == null)
            {
                return NotFound();
            }

            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return NotFound();
            }
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Nom", location.ClientId);
            ViewData["EmployeId"] = new SelectList(_context.Employes, "Id", "Nom", location.EmployeId);
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation", location.VehiculeId);
            return View(location);
        }

        // POST: Locations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClientId,VehiculeId,DateDebut,DateFin,Statut,PrixTotal,CreeLe,EmployeId")] Location location)
        {
            if (id != location.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(location);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LocationExists(location.Id))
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
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Nom", location.ClientId);
            ViewData["EmployeId"] = new SelectList(_context.Employes, "Id", "Nom", location.EmployeId);
            ViewData["VehiculeId"] = new SelectList(_context.Vehicules, "Id", "Immatriculation", location.VehiculeId);
            return View(location);
        }

        // GET: Locations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Locations == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Employe)
                .Include(l => l.Vehicule)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // POST: Locations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Locations == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Locations'  is null.");
            }
            var location = await _context.Locations.FindAsync(id);
            if (location != null)
            {
                _context.Locations.Remove(location);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Locations/DownloadContract/5
        public async Task<IActionResult> DownloadContract(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Vehicule)
                .Include(l => l.Employe)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (location == null)
            {
                return NotFound();
            }

            var pdfBytes = _pdfService.GenerateContractPdf(location);
            var fileName = $"Contrat_LOC-{location.Id:D6}_{DateTime.Now:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // GET: Locations/ExportToExcel
        public async Task<IActionResult> ExportToExcel()
        {
            var locations = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Vehicule)
                .Include(l => l.Employe)
                .ToListAsync();

            var excelBytes = _excelService.ExportLocationsToExcel(locations);
            var fileName = $"Locations_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private bool LocationExists(int id)
        {
          return (_context.Locations?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
