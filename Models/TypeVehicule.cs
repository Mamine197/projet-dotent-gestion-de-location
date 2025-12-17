using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionlocation.Models
{
    public class TypeVehicule
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        // Navigation properties
        public ICollection<Tarif> Tarifs { get; set; } = new List<Tarif>();
        public ICollection<Vehicule> Vehicules { get; set; } = new List<Vehicule>();
    }
}