using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kilatok_backend_2023_junius.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "locations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    locationName = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locations", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "viewpoints",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    viewpointName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    mountain = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    height = table.Column<double>(type: "double", nullable: false),
                    description = table.Column<string>(type: "longtext", nullable: false),
                    built = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    imageUrl = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    location = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_viewpoints", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "locations",
                columns: new[] { "id", "locationName" },
                values: new object[,]
                {
                    { 1, "Börzsöny" },
                    { 2, "Bükk" },
                    { 3, "Mátra" }
                });

            migrationBuilder.InsertData(
                table: "viewpoints",
                columns: new[] { "id", "built", "description", "height", "imageUrl", "location", "mountain", "viewpointName" },
                values: new object[,]
                {
                    { 1, new DateTime(1939, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kőtorony panorámával", 15.199999999999999, "http://elit.jedlik.eu/viewpoints/julianus.jpg", 1, "Hegyestető", "Julianus-kilátó" },
                    { 2, new DateTime(2016, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Panorámás kilátó a Bükkben", 18.5, "http://elit.jedlik.eu/viewpoints/petofi.jpg", 2, "Bálvány", "Petőfi-kilátó" },
                    { 3, new DateTime(2015, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Magashegyi kilátótorony", 30.0, "http://elit.jedlik.eu/viewpoints/galya.jpg", 3, "Galyatető", "Galya-kilátó" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_locations_locationName",
                table: "locations",
                column: "locationName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_viewpoints_viewpointName",
                table: "viewpoints",
                column: "viewpointName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "locations");

            migrationBuilder.DropTable(
                name: "viewpoints");
        }
    }
}
