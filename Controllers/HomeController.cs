using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gestionlocation.Models;
using gestionlocation.Data;
using gestionlocation.ViewModels;

namespace gestionlocation.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Maintenance constants
        const int ALERT_THRESHOLD = 1000;

        // Get vehicles needing maintenance
        var vehiculesEntretien = await _context.Vehicules
            .Where(v => v.ProchainEntretienKm != null && 
                       v.Kilometrage >= (v.ProchainEntretienKm - ALERT_THRESHOLD))
            .Include(v => v.TypeVehicule)
            .ToListAsync();

        // Calculate Dashboard Stats
        var viewModel = new DashboardViewModel
        {
            TotalVehicules = await _context.Vehicules.CountAsync(),
            VehiculesDisponibles = await _context.Vehicules.CountAsync(v => v.Disponible),
            VehiculesEnLocation = await _context.Vehicules.CountAsync(v => !v.Disponible),
            TotalClients = await _context.Clients.CountAsync(),
            ChiffreAffaires = await _context.Paiements.Where(p => p.Statut == "Paye").SumAsync(p => p.Montant),
            VehiculesNeedingMaintenance = vehiculesEntretien.Count,
            VehiculesEntretienDu = vehiculesEntretien,
            LocationsRecentres = await _context.Locations
                                        .Include(l => l.Client)
                                        .Include(l => l.Vehicule)
                                        .OrderByDescending(l => l.CreeLe)
                                        .Take(5)
                                        .ToListAsync()
        };

        return View(viewModel);
    }
    
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null || _context.Vehicules == null)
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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
