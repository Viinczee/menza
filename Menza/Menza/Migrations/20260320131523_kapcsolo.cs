using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Menza.Migrations
{
    /// <inheritdoc />
    public partial class kapcsolo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NapiEtkezes_Vendegek_VendegID",
                table: "NapiEtkezes");

            migrationBuilder.DropIndex(
                name: "IX_NapiEtkezes_VendegID",
                table: "NapiEtkezes");

            migrationBuilder.DropColumn(
                name: "VendegID",
                table: "NapiEtkezes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VendegID",
                table: "NapiEtkezes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NapiEtkezes_VendegID",
                table: "NapiEtkezes",
                column: "VendegID");

            migrationBuilder.AddForeignKey(
                name: "FK_NapiEtkezes_Vendegek_VendegID",
                table: "NapiEtkezes",
                column: "VendegID",
                principalTable: "Vendegek",
                principalColumn: "ID");
        }
    }
}
