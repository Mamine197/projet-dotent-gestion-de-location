using System.ComponentModel.DataAnnotations;

namespace gestionlocation.Models
{
    public class Disponibilite
    {
        public int Id { get; set; }

        [Required]
        public int VehiculeId { get; set; }

        [Required]
        public DateTime DateDebut { get; set; }

        [Required]
        public DateTime DateFin { get; set; }

        [Required]
        public bool EstDisponible { get; set; } = true;

        // Navigation property
        public Vehicule? Vehicule { get; set; }
    }
}