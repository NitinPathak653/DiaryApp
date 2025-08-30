using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class FixedDiaryEntrySeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 8, 25, 10, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 8, 26, 20, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 8, 27, 8, 30, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3565));

            migrationBuilder.UpdateData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3960));

            migrationBuilder.UpdateData(
                table: "DiaryEntries",
                keyColumn: "ID",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3962));

            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "ID", "Content", "Created", "Title" },
                values: new object[,]
                {
                    { 4, "Visited Jaipur over the weekend.", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3963), "Weekend trip" },
                    { 5, "Tried making pasta — it was great!", new DateTime(2025, 8, 27, 15, 0, 46, 781, DateTimeKind.Utc).AddTicks(3964), "Cooking experiment" }
                });
        }
    }
}
