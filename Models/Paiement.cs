using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionlocation.Models
{
    public class Paiement
    {
        public int Id { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(50)]
        public string ModePaiement { get; set; } = "Espece";

        [Required]
        [MaxLength(50)]
        public string Statut { get; set; } = "EnAttente";

        // Navigation property
        public Location? Location { get; set; }
    }
}