using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GalleryBusiness.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "ID", "Author", "Category", "CreatedAt", "ISBN", "Quantity", "Title" },
                values: new object[,]
                {
                    { 1, "John Smith", "IT", new DateTime(2026, 3, 12, 22, 2, 48, 907, DateTimeKind.Local).AddTicks(1293), "B001", 10, "C# Programming" },
                    { 2, "Andrew Lock", "IT", new DateTime(2026, 3, 12, 22, 2, 48, 907, DateTimeKind.Local).AddTicks(1295), "B002", 5, "ASP.NET Core in Action" },
                    { 3, "Robert C. Martin", "Software Engineering", new DateTime(2026, 3, 12, 22, 2, 48, 907, DateTimeKind.Local).AddTicks(1297), "B003", 3, "Clean Code" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ID", "CreatedAt", "Email", "FullName", "Password", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 12, 22, 2, 48, 907, DateTimeKind.Local).AddTicks(1197), "admin@library.com", "Admin User", "123", "Admin" },
                    { 2, new DateTime(2026, 3, 12, 22, 2, 48, 907, DateTimeKind.Local).AddTicks(1199), "student@library.com", "Student User", "123", "Student" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 2);
        }
    }
}
