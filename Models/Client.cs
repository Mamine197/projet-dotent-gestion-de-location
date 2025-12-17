using System.ComponentModel.DataAnnotations;

namespace gestionlocation.Models
{
    public class Client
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

        [MaxLength(30)]
        public string? Telephone { get; set; }

        [MaxLength(255)]
        public string? Adresse { get; set; }

        public DateTime? DateNaissance { get; set; }

        // Identity integration
        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }

        // Navigation properties
        public ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}