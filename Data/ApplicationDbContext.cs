using Microsoft.EntityFrameworkCore;
using gestionlocation.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace gestionlocation.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TypeVehicule> TypeVehicules { get; set; } = null!;
        public DbSet<Tarif> Tarifs { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Employe> Employes { get; set; } = null!;
        public DbSet<Vehicule> Vehicules { get; set; } = null!;
        public DbSet<Disponibilite> Disponibilites { get; set; } = null!;
        public DbSet<Location> Locations { get; set; } = null!;
        public DbSet<Paiement> Paiements { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurer les relations et contraintes
            modelBuilder.Entity<Tarif>()
                .HasOne(t => t.TypeVehicule)
                .WithMany(tv => tv.Tarifs)
                .HasForeignKey(t => t.TypeVehiculeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vehicule>()
                .HasOne(v => v.TypeVehicule)
                .WithMany(tv => tv.Vehicules)
                .HasForeignKey(v => v.TypeVehiculeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vehicule>()
                .HasOne(v => v.Tarif)
                .WithMany(t => t.Vehicules)
                .HasForeignKey(v => v.TarifId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Disponibilite>()
                .HasOne(d => d.Vehicule)
                .WithMany(v => v.Disponibilites)
                .HasForeignKey(d => d.VehiculeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Location>()
                .HasOne(l => l.Client)
                .WithMany(c => c.Locations)
                .HasForeignKey(l => l.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Location>()
                .HasOne(l => l.Vehicule)
                .WithMany(v => v.Locations)
                .HasForeignKey(l => l.VehiculeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Location>()
                .HasOne(l => l.Employe)
                .WithMany(e => e.Locations)
                .HasForeignKey(l => l.EmployeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Location)
                .WithMany(l => l.Paiements)
                .HasForeignKey(p => p.LocationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contraintes d'unicité
            modelBuilder.Entity<Vehicule>()
                .HasIndex(v => v.Immatriculation)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .HasIndex(e => e.Email)
                .IsUnique();

            // Configure Client-ApplicationUser relationship
            modelBuilder.Entity<Client>()
                .HasOne(c => c.User)
                .WithOne(u => u.Client)
                .HasForeignKey<Client>(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}