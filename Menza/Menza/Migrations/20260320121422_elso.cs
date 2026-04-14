using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Menza.Migrations
{
    /// <inheritdoc />
    public partial class elso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Desszertek",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nev = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Desszertek", x => x.ID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Foetelek",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nev = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foetelek", x => x.ID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Levesek",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nev = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Levesek", x => x.ID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Vendegek",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    VendegNev = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Diak = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendegek", x => x.ID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NapiEtkezes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Datum = table.Column<DateOnly>(type: "date", nullable: false),
                    LevesId = table.Column<int>(type: "int", nullable: false),
                    FoetelId = table.Column<int>(type: "int", nullable: false),
                    DesszertId = table.Column<int>(type: "int", nullable: true),
                    VendegID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NapiEtkezes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_NapiEtkezes_Desszertek_DesszertId",
                        column: x => x.DesszertId,
                        principalTable: "Desszertek",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_NapiEtkezes_Foetelek_FoetelId",
                        column: x => x.FoetelId,
                        principalTable: "Foetelek",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NapiEtkezes_Levesek_LevesId",
                        column: x => x.LevesId,
                        principalTable: "Levesek",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NapiEtkezes_Vendegek_VendegID",
                        column: x => x.VendegID,
                        principalTable: "Vendegek",
                        principalColumn: "ID");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_NapiEtkezes_DesszertId",
                table: "NapiEtkezes",
                column: "DesszertId");

            migrationBuilder.CreateIndex(
                name: "IX_NapiEtkezes_FoetelId",
                table: "NapiEtkezes",
                column: "FoetelId");

            migrationBuilder.CreateIndex(
                name: "IX_NapiEtkezes_LevesId",
                table: "NapiEtkezes",
                column: "LevesId");

            migrationBuilder.CreateIndex(
                name: "IX_NapiEtkezes_VendegID",
                table: "NapiEtkezes",
                column: "VendegID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NapiEtkezes");

            migrationBuilder.DropTable(
                name: "Desszertek");

            migrationBuilder.DropTable(
                name: "Foetelek");

            migrationBuilder.DropTable(
                name: "Levesek");

            migrationBuilder.DropTable(
                name: "Vendegek");
        }
    }
}
