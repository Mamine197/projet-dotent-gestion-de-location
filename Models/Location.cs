using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionlocation.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int VehiculeId { get; set; }

        [Required]
        public DateTime DateDebut { get; set; }

        [Required]
        public DateTime DateFin { get; set; }

        [Required]
        [MaxLength(50)]
        public string Statut { get; set; } = "EnAttente";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixTotal { get; set; }

        public DateTime CreeLe { get; set; } = DateTime.UtcNow;

        public int? EmployeId { get; set; }

        // Navigation properties
        public Client? Client { get; set; }
        public Vehicule? Vehicule { get; set; }
        public Employe? Employe { get; set; }
        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }
}