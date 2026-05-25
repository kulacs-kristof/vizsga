using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Friends_2024.junius_backend.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Episodes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    url = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    seasonId = table.Column<int>(type: "int", nullable: false),
                    number = table.Column<int>(type: "int", nullable: false),
                    airstamp = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    runtime = table.Column<int>(type: "int", nullable: false),
                    image_medium = table.Column<string>(type: "longtext", nullable: false),
                    image_original = table.Column<string>(type: "longtext", nullable: false),
                    summary = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Episodes", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Seasons",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    season = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    years = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seasons", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Episodes",
                columns: new[] { "id", "airstamp", "image_medium", "image_original", "name", "number", "runtime", "seasonId", "summary", "url" },
                values: new object[,]
                {
                    { 701, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://bgs.jedlik.eu/no_image.png", "https://bgs.jedlik.eu/no_image.png", "The One Where Monica Gets a Roommate", 1, 30, 1, "", "" },
                    { 702, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://bgs.jedlik.eu/no_image.png", "https://bgs.jedlik.eu/no_image.png", "The One with the Sonogram at the End", 2, 30, 1, "", "" },
                    { 703, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "https://bgs.jedlik.eu/no_image.png", "https://bgs.jedlik.eu/no_image.png", "The One with the Thumb", 3, 30, 1, "", "" }
                });

            migrationBuilder.InsertData(
                table: "Seasons",
                columns: new[] { "id", "season", "years" },
                values: new object[,]
                {
                    { 1, "first", "1994 - 1995" },
                    { 2, "second", "1995 - 1996" },
                    { 3, "third", "1996 - 1997" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Episodes_seasonId",
                table: "Episodes",
                column: "seasonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Episodes");

            migrationBuilder.DropTable(
                name: "Seasons");
        }
    }
}
