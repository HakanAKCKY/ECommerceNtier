using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class seedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "ID", "CategoryName", "CreatedDate", "Description", "IpAddress", "IsActive", "MasterID", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "Beverages", new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(1280), "Soft drinks, coffees, teas, beers, and ales", "192.161.1.1", true, new Guid("60fcb901-5d99-4b5f-b062-f9749f75f1a2"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Condiments", new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(1351), "Sweet and savory sauces, relishes, spreads, and seasonings", "192.161.1.1", true, new Guid("3d9931c1-6b69-46cf-95b0-c087029ea0b9"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "ID", "Address", "CompanyName", "ContactName", "CreatedDate", "IpAddress", "IsActive", "MasterID", "ModifiedDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, null, "Exotic Liquids", "Charlotte Cooper", new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(4801), "192.161.1.1", true, new Guid("6f16bbf5-fc4b-441b-89a6-22b203302667"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, null, "New Orleans Cajun Delights", "Shelley Burke", new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(4817), "192.161.1.1", true, new Guid("5763cad2-e9eb-4f3e-b310-c45f53f70acc"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ID", "CategoryId", "CreatedDate", "Description", "ImagePath", "IpAddress", "IsActive", "MasterID", "ModifiedDate", "ProductName", "SupplierId", "UnitPrice", "UnitsInStock" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(3239), "A spicy tea beverage", null, "192.161.1.1", true, new Guid("a77da694-edd3-417e-809f-e2fef37031f1"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chai", 1, 18m, (short)39 },
                    { 2, 2, new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(3261), "Sweet syrup with aniseed flavor", null, "192.161.1.1", true, new Guid("d0f233c2-24fc-4f98-95b7-af494081d5db"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aniseed Syrup", 1, 10m, (short)13 },
                    { 3, 2, new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(3264), "Spicy Cajun seasoning", null, "192.161.1.1", true, new Guid("63b735f3-ea24-4751-b0a2-76fbece73845"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chef Anton's Cajun Seasoning", 2, 22m, (short)53 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 2);
        }
    }
}
