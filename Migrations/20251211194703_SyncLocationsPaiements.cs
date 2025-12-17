using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionlocation.Migrations
{
    /// <inheritdoc />
    public partial class SyncLocationsPaiements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add EmployeId to Locations
            migrationBuilder.AddColumn<int>(
                name: "EmployeId",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_EmployeId",
                table: "Locations",
                column: "EmployeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Employes_EmployeId",
                table: "Locations",
                column: "EmployeId",
                principalTable: "Employes",
                principalColumn: "Id");
                

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
