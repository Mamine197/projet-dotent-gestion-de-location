using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionlocation.Models
{
    public class Tarif
    {
        public int Id { get; set; }

        [Required]
        public int TypeVehiculeId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixJournalier { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PrixHebdomadaire { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PrixMensuel { get; set; }

        // Navigation properties
        public TypeVehicule? TypeVehicule { get; set; }
        public ICollection<Vehicule> Vehicules { get; set; } = new List<Vehicule>();
    }
}