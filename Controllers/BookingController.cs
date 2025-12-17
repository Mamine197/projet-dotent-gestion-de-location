using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gestionlocation.Data;
using gestionlocation.Models;
using gestionlocation.Services;

namespace gestionlocation.Controllers
{
    [Authorize(Roles = "Customer")]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly PdfService _pdfService;

        public BookingController(ApplicationDbContext context, EmailService emailService, PdfService pdfService)
        {
            _context = context;
            _emailService = emailService;
            _pdfService = pdfService;
        }

        // GET: Booking/Create/5
        public async Task<IActionResult> Create(int? vehicleId)
        {
            if (vehicleId == null)
            {
                return NotFound();
            }

            var vehicule = await _context.Vehicules
                .Include(v => v.TypeVehicule)
                .Include(v => v.Tarif)
                .FirstOrDefaultAsync(v => v.Id == vehicleId && v.Disponible);

            if (vehicule == null)
            {
                return NotFound();
            }

            ViewBag.Vehicule = vehicule;
            return View();
        }

        // POST: Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int vehicleId, DateTime dateDebut, DateTime dateFin)
        {
            // Get current user's client record
            var userEmail = User.Identity?.Name;
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == userEmail);

            if (client == null)
            {
                return BadRequest("Client not found");
            }

            var vehicule = await _context.Vehicules
                .Include(v => v.Tarif)
                .FirstOrDefaultAsync(v => v.Id == vehicleId);

            if (vehicule == null || !vehicule.Disponible)
            {
                return BadRequest("Vehicle not available");
            }

            // Calculate price
            var days = (dateFin - dateDebut).Days;
            if (days <= 0)
            {
                ModelState.AddModelError("", "La date de fin doit être après la date de début");
                ViewBag.Vehicule = vehicule;
                return View();
            }

            var prixTotal = vehicule.Tarif?.PrixJournalier * days ?? 0;

            // Create location
            var location = new Location
            {
                ClientId = client.Id,
                VehiculeId = vehicule.Id,
                DateDebut = dateDebut,
                DateFin = dateFin,
                Statut = "EnAttente",
                PrixTotal = prixTotal,
                CreeLe = DateTime.Now
            };

            _context.Locations.Add(location);
            await _context.SaveChangesAsync();

            // Send confirmation email
            try
            {
                await _emailService.SendLocationConfirmationAsync(location);
            }
            catch
            {
                // Email failed but booking created
            }

            return RedirectToAction(nameof(Confirmation), new { id = location.Id });
        }

        // GET: Booking/Confirmation/5
        public async Task<IActionResult> Confirmation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Vehicule)
                    .ThenInclude(v => v.TypeVehicule)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // GET: Booking/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            var userEmail = User.Identity?.Name;
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == userEmail);

            if (client == null)
            {
                return NotFound();
            }

            var bookings = await _context.Locations
                .Include(l => l.Vehicule)
                    .ThenInclude(v => v.TypeVehicule)
                .Where(l => l.ClientId == client.Id)
                .OrderByDescending(l => l.CreeLe)
                .ToListAsync();

            return View(bookings);
        }

        // GET: Booking/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userEmail = User.Identity?.Name;
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == userEmail);

            var location = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Vehicule)
                    .ThenInclude(v => v.TypeVehicule)
                .Include(l => l.Employe)
                .FirstOrDefaultAsync(l => l.Id == id && l.ClientId == client.Id);

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // GET: Booking/DownloadPDF/5
        public async Task<IActionResult> DownloadPDF(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userEmail = User.Identity?.Name;
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == userEmail);

            var location = await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Vehicule)
                    .ThenInclude(v => v.TypeVehicule)
                .Include(l => l.Employe)
                .FirstOrDefaultAsync(l => l.Id == id && l.ClientId == client.Id);

            if (location == null)
            {
                return NotFound();
            }

            var pdfBytes = _pdfService.GenerateContractPdf(location);
            return File(pdfBytes, "application/pdf", $"Reservation-{location.Id}.pdf");
        }
    }
}
