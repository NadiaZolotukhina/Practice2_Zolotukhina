using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetClinic.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Species = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    OwnerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pets_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Owners",
                columns: new[] { "Id", "Address", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, "м. Конотоп, вул. Миру, 12", "Коваленко Олена", "+380671112233" },
                    { 2, "м. Конотоп, вул. Соборна, 5", "Бондаренко Ігор", "+380502223344" },
                    { 3, "м. Конотоп, просп. Червоної Калини, 18", "Шевченко Марія", "+380933334455" }
                });

            migrationBuilder.InsertData(
                table: "Pets",
                columns: new[] { "Id", "BirthDate", "Name", "OwnerId", "Species", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Барсик", 1, "Кіт", 4.50m },
                    { 2, new DateTime(2021, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Рекс", 2, "Собака", 18.20m },
                    { 3, new DateTime(2026, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Кеша", 3, "Папуга", 0.12m },
                    { 4, new DateTime(2024, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Сніжок", 1, "Кролик", 1.85m },
                    { 5, new DateTime(2026, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Луна", 2, "Кішка", 1.40m },
                    { 6, new DateTime(2022, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Бім", 3, "Собака", 9.75m },
                    { 7, new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Буся", 1, "Хом'як", 0.08m },
                    { 8, new DateTime(2020, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Джек", 2, "Собака", 24.00m },
                    { 9, new DateTime(2024, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Міла", 3, "Кішка", 3.60m },
                    { 10, new DateTime(2023, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Том", 1, "Кіт", 5.10m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pets_Name_OwnerId",
                table: "Pets",
                columns: new[] { "Name", "OwnerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pets_OwnerId",
                table: "Pets",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropTable(
                name: "Owners");
        }
    }
}
