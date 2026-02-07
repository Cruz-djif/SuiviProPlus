using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SuiviProPlus.Migrations
{
    /// <inheritdoc />
    public partial class AddIsValidatedAndCompteIdToDepense : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsValidated",
                table: "utilisateur",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CompteId",
                table: "Depenses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Depenses_CompteId",
                table: "Depenses",
                column: "CompteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Depenses_Comptes_CompteId",
                table: "Depenses",
                column: "CompteId",
                principalTable: "Comptes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Depenses_Comptes_CompteId",
                table: "Depenses");

            migrationBuilder.DropIndex(
                name: "IX_Depenses_CompteId",
                table: "Depenses");

            migrationBuilder.DropColumn(
                name: "IsValidated",
                table: "utilisateur");

            migrationBuilder.DropColumn(
                name: "CompteId",
                table: "Depenses");
        }
    }
}
