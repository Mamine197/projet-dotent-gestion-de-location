using Microsoft.AspNetCore.Identity;

namespace gestionlocation.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public int? ClientId { get; set; }
        public virtual Client? Client { get; set; }
    }
}
