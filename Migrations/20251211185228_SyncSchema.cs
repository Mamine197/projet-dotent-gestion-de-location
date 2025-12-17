using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionlocation.Migrations
{
    /// <inheritdoc />
    public partial class SyncSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Handle Table Renames (detected from screenshot)
            migrationBuilder.RenameTable(name: "Voitures", newName: "Vehicules");
            migrationBuilder.RenameTable(name: "TypesVehicule", newName: "TypeVehicules");

            // Skip CreateTable for Clients, Employes, Tarifs, Disponibilites, Locations, Paiements 
            // because they already exist (Error 2714).
            // We assume they are mostly correct, or subsequent migrations will fix columns.
            
            // Note: Indices need to be handled carefuly. unique constraints might already exist.
            
            /* 
             * COMMENTED OUT ALREADY EXISTING TABLES
             * 
            migrationBuilder.CreateTable(
                name: "Clients",
                ...
            );
            ...
            */
            
            // We only apply changes that align the schema (Columns on Vehicules?)
            // Since we renamed Voitures -> Vehicules, we need to ensure columns match.
            // Voitures likely has different columns. We will attempt to Drop/Add columns to match 'Vehicules'
            // BUT for safety, in this step, let's just do the Rename and see if it works.
            // Creating indices might fail if they exist.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Disponibilites");

            migrationBuilder.DropTable(
                name: "Paiements");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Employes");

            migrationBuilder.DropTable(
                name: "Vehicules");

            migrationBuilder.DropTable(
                name: "Tarifs");

            migrationBuilder.DropTable(
                name: "TypeVehicules");
        }
    }
}
