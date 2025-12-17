using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using gestionlocation.Models;

namespace gestionlocation.Models
{
    [Table("Vehicules")]
    public class Vehicule
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Immatriculation { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Marque { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Modele { get; set; } = string.Empty;

        public int Annee { get; set; }

        public int Kilometrage { get; set; }

        public bool Disponible { get; set; } = true;

        [MaxLength(255)]
        public string? ImagePath { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        // Maintenance tracking
        public int? DernierEntretienKm { get; set; }
        public int? ProchainEntretienKm { get; set; }
        public DateTime? DateDernierEntretien { get; set; }
        
        // Foreign keys
        public int? TypeVehiculeId { get; set; }
        public int? TarifId { get; set; }

        // Navigation properties
        public TypeVehicule? TypeVehicule { get; set; }
        public Tarif? Tarif { get; set; }
        public ICollection<Disponibilite> Disponibilites { get; set; } = new List<Disponibilite>();
        public ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}