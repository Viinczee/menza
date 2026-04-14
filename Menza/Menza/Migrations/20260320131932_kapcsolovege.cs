using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Menza.Migrations
{
    /// <inheritdoc />
    public partial class kapcsolovege : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VendegNapiEtkezesek_NapiEtkezes_kapcsoloNapiID",
                table: "VendegNapiEtkezesek");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VendegNapiEtkezesek",
                table: "VendegNapiEtkezesek");

            migrationBuilder.DropColumn(
                name: "NapiId",
                table: "VendegNapiEtkezesek");

            migrationBuilder.RenameColumn(
                name: "kapcsoloNapiID",
                table: "VendegNapiEtkezesek",
                newName: "NapiEtkezesId");

            migrationBuilder.RenameIndex(
                name: "IX_VendegNapiEtkezesek_kapcsoloNapiID",
                table: "VendegNapiEtkezesek",
                newName: "IX_VendegNapiEtkezesek_NapiEtkezesId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VendegNapiEtkezesek",
                table: "VendegNapiEtkezesek",
                columns: new[] { "VendegId", "NapiEtkezesId" });

            migrationBuilder.AddForeignKey(
                name: "FK_VendegNapiEtkezesek_NapiEtkezes_NapiEtkezesId",
                table: "VendegNapiEtkezesek",
                column: "NapiEtkezesId",
                principalTable: "NapiEtkezes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VendegNapiEtkezesek_NapiEtkezes_NapiEtkezesId",
                table: "VendegNapiEtkezesek");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VendegNapiEtkezesek",
                table: "VendegNapiEtkezesek");

            migrationBuilder.RenameColumn(
                name: "NapiEtkezesId",
                table: "VendegNapiEtkezesek",
                newName: "kapcsoloNapiID");

            migrationBuilder.RenameIndex(
                name: "IX_VendegNapiEtkezesek_NapiEtkezesId",
                table: "VendegNapiEtkezesek",
                newName: "IX_VendegNapiEtkezesek_kapcsoloNapiID");

            migrationBuilder.AddColumn<int>(
                name: "NapiId",
                table: "VendegNapiEtkezesek",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VendegNapiEtkezesek",
                table: "VendegNapiEtkezesek",
                columns: new[] { "VendegId", "NapiId" });

            migrationBuilder.AddForeignKey(
                name: "FK_VendegNapiEtkezesek_NapiEtkezes_kapcsoloNapiID",
                table: "VendegNapiEtkezesek",
                column: "kapcsoloNapiID",
                principalTable: "NapiEtkezes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
