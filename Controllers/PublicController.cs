using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gestionlocation.Data;
using gestionlocation.Models;

namespace gestionlocation.Controllers
{
    public class PublicController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PublicController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Public
        public async Task<IActionResult> Index()
        {
            // Get featured available vehicles
            var featuredVehicles = await _context.Vehicules
                .Include(v => v.TypeVehicule)
                .Include(v => v.Tarif)
                .Where(v => v.Disponible)
                .OrderByDescending(v => v.Id)
                .Take(6)
                .ToListAsync();

            return View(featuredVehicles);
        }

        // GET: Public/Catalog
        public async Task<IActionResult> Catalog(string? search, int? typeId)
        {
            var vehiculesQuery = _context.Vehicules
                .Include(v => v.TypeVehicule)
                .Include(v => v.Tarif)
                .Where(v => v.Disponible);

            // Filter by search
            if (!string.IsNullOrEmpty(search))
            {
                vehiculesQuery = vehiculesQuery.Where(v =>
                    v.Marque.Contains(search) ||
                    v.Modele.Contains(search));
            }

            // Filter by type
            if (typeId.HasValue)
            {
                vehiculesQuery = vehiculesQuery.Where(v => v.TypeVehiculeId == typeId);
            }

            var vehicules = await vehiculesQuery.ToListAsync();

            // Get all types for filter dropdown
            ViewBag.TypeVehicules = await _context.TypeVehicules.ToListAsync();
            ViewBag.Search = search;
            ViewBag.TypeId = typeId;

            return View(vehicules);
        }

        // GET: Public/VehicleDetails/5
        public async Task<IActionResult> VehicleDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicule = await _context.Vehicules
                .Include(v => v.TypeVehicule)
                .Include(v => v.Tarif)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vehicule == null)
            {
                return NotFound();
            }

            return View(vehicule);
        }
    }
}
