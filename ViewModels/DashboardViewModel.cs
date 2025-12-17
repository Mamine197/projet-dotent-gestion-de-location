using System;
using System.Collections.Generic;
using gestionlocation.Models;

namespace gestionlocation.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalVehicules { get; set; }
        public int VehiculesDisponibles { get; set; }
        public int VehiculesEnLocation { get; set; }
        public int TotalClients { get; set; }
        public decimal ChiffreAffaires { get; set; }
        public int VehiculesNeedingMaintenance { get; set; }
        public List<Location> LocationsRecentres { get; set; } = new List<Location>();
        public List<Vehicule> VehiculesEntretienDu { get; set; } = new List<Vehicule>();
    }
}
