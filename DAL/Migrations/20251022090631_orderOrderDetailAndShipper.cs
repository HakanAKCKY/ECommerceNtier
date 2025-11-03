using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class orderOrderDetailAndShipper : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Shippers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    MasterID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shippers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShipperId = table.Column<int>(type: "int", nullable: false),
                    MasterID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Shippers_ShipperId",
                        column: x => x.ShipperId,
                        principalTable: "Shippers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<short>(type: "smallint", nullable: false),
                    MasterID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 507, DateTimeKind.Local).AddTicks(5703), new Guid("577f3a3f-6387-40e2-a513-b066328a1fcd") });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 508, DateTimeKind.Local).AddTicks(1335), new Guid("366200e0-3902-4328-bdab-894fc8a27d08") });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 508, DateTimeKind.Local).AddTicks(9357), new Guid("f9d05893-34e7-4c4b-a2a7-dd1c8d5e4977") });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 509, DateTimeKind.Local).AddTicks(4336), new Guid("68750a65-be26-43f7-a7b8-76c195caef1e") });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 509, DateTimeKind.Local).AddTicks(8451), new Guid("64d6164d-1b04-4e98-81d6-498f1e44e38f") });

            migrationBuilder.InsertData(
                table: "Shippers",
                columns: new[] { "ID", "CompanyName", "CreatedDate", "IpAddress", "IsActive", "MasterID", "ModifiedDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "Speedy Express", new DateTime(2025, 10, 22, 12, 6, 31, 512, DateTimeKind.Local).AddTicks(2688), "10.3.21.108", true, new Guid("ea3dc04c-9235-4dec-a90f-04223b17fb76"), null, "5035559831" },
                    { 2, "United Package", new DateTime(2025, 10, 22, 12, 6, 31, 512, DateTimeKind.Local).AddTicks(7589), "10.3.21.108", true, new Guid("dd71ce33-79af-4462-becf-760d4a632ba4"), null, "5035559832" },
                    { 3, "Federal Shipping", new DateTime(2025, 10, 22, 12, 6, 31, 513, DateTimeKind.Local).AddTicks(1677), "10.3.21.108", true, new Guid("5d52a67a-ee47-4a30-9c60-5241ac2fb79b"), null, "5035559833" }
                });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 510, DateTimeKind.Local).AddTicks(4271), new Guid("6d6f2d86-c2d8-44b6-91da-213d5b08560e") });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 12, 6, 31, 510, DateTimeKind.Local).AddTicks(7893), new Guid("e1548d09-5f42-4221-a2b5-142c6255dc60") });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ShipperId",
                table: "Orders",
                column: "ShipperId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Shippers");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 397, DateTimeKind.Local).AddTicks(363), new Guid("8a5af41b-de22-4eca-be54-cba8798b3412") });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 397, DateTimeKind.Local).AddTicks(6415), new Guid("68fdffca-3c20-4b79-9fb9-c56a678742dd") });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 398, DateTimeKind.Local).AddTicks(2737), new Guid("aa209846-aa0d-4149-8b88-e1a984f061cc") });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 398, DateTimeKind.Local).AddTicks(6359), new Guid("dbba4a6d-4779-4b4d-b936-27f5c600dcd5") });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 398, DateTimeKind.Local).AddTicks(9919), new Guid("7dcf5b28-6101-4e79-aaff-430b5bd8ff9e") });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 399, DateTimeKind.Local).AddTicks(5284), new Guid("7de0a990-de03-4230-bb49-a84f0fa63c2d") });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "MasterID" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 399, DateTimeKind.Local).AddTicks(9017), new Guid("99704846-78e1-47f6-af27-5509be1eb490") });
        }
    }
}
