using System.ComponentModel.DataAnnotations;

namespace gestionlocation.Models
{
    public class Employe
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Role { get; set; }

        public DateTime DateEmbauche { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}