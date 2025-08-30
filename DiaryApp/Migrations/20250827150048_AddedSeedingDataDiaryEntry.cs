using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDiaryEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "ID", "Content", "Created", "Title" },
                values: new object[,]
                {
                    { 1, "Went hiking with Joe.", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3565), "Went hiking!" },
                    { 2, "Watched Inception with friends.", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3960), "Movie night" },
                    { 3, "Seeded dummy data using HasData().", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3962), "Learning EF Core" },
                    { 4, "Visited Jaipur over the weekend.", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3963), "Weekend trip" },
                    { 5, "Tried making pasta — it was great!", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3964), "Cooking experiment" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 5);
        }
    }
}
