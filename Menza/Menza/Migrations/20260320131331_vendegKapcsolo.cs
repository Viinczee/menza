using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Menza.Migrations
{
    /// <inheritdoc />
    public partial class vendegKapcsolo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VendegNapiEtkezesek",
                columns: table => new
                {
                    VendegId = table.Column<int>(type: "int", nullable: false),
                    NapiId = table.Column<int>(type: "int", nullable: false),
                    kapcsoloNapiID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendegNapiEtkezesek", x => new { x.VendegId, x.NapiId });
                    table.ForeignKey(
                        name: "FK_VendegNapiEtkezesek_NapiEtkezes_kapcsoloNapiID",
                        column: x => x.kapcsoloNapiID,
                        principalTable: "NapiEtkezes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VendegNapiEtkezesek_Vendegek_VendegId",
                        column: x => x.VendegId,
                        principalTable: "Vendegek",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_VendegNapiEtkezesek_kapcsoloNapiID",
                table: "VendegNapiEtkezesek",
                column: "kapcsoloNapiID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VendegNapiEtkezesek");
        }
    }
}
