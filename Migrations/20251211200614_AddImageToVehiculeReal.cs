using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionlocation.Migrations
{
    /// <inheritdoc />
    public partial class AddImageToVehiculeReal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Vehicules",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Vehicules");
        }
    }
}
