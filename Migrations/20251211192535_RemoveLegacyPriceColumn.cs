using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionlocation.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLegacyPriceColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrixJournalier",
                table: "Vehicules");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
