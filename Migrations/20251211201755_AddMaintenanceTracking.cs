using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionlocation.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateDernierEntretien",
                table: "Vehicules",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DernierEntretienKm",
                table: "Vehicules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProchainEntretienKm",
                table: "Vehicules",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateDernierEntretien",
                table: "Vehicules");

            migrationBuilder.DropColumn(
                name: "DernierEntretienKm",
                table: "Vehicules");

            migrationBuilder.DropColumn(
                name: "ProchainEntretienKm",
                table: "Vehicules");
        }
    }
}
