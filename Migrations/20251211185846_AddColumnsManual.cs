using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionlocation.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsManual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename PKs to match Model 'Id' convention
            migrationBuilder.RenameColumn(
                name: "VoitureID",
                table: "Vehicules",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ClientID",
                table: "Clients",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
