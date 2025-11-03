using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class customizeUpdatedProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "Suppliers",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "Products",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "Categories",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 397, DateTimeKind.Local).AddTicks(363), "10.3.21.108", new Guid("8a5af41b-de22-4eca-be54-cba8798b3412"), null });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 397, DateTimeKind.Local).AddTicks(6415), "10.3.21.108", new Guid("68fdffca-3c20-4b79-9fb9-c56a678742dd"), null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 398, DateTimeKind.Local).AddTicks(2737), "10.3.21.108", new Guid("aa209846-aa0d-4149-8b88-e1a984f061cc"), null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 398, DateTimeKind.Local).AddTicks(6359), "10.3.21.108", new Guid("dbba4a6d-4779-4b4d-b936-27f5c600dcd5"), null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 398, DateTimeKind.Local).AddTicks(9919), "10.3.21.108", new Guid("7dcf5b28-6101-4e79-aaff-430b5bd8ff9e"), null });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 399, DateTimeKind.Local).AddTicks(5284), "10.3.21.108", new Guid("7de0a990-de03-4230-bb49-a84f0fa63c2d"), null });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 22, 11, 3, 1, 399, DateTimeKind.Local).AddTicks(9017), "10.3.21.108", new Guid("99704846-78e1-47f6-af27-5509be1eb490"), null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "Suppliers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "Products",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModifiedDate",
                table: "Categories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(1280), "192.161.1.1", new Guid("60fcb901-5d99-4b5f-b062-f9749f75f1a2"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(1351), "192.161.1.1", new Guid("3d9931c1-6b69-46cf-95b0-c087029ea0b9"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(3239), "192.161.1.1", new Guid("a77da694-edd3-417e-809f-e2fef37031f1"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(3261), "192.161.1.1", new Guid("d0f233c2-24fc-4f98-95b7-af494081d5db"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(3264), "192.161.1.1", new Guid("63b735f3-ea24-4751-b0a2-76fbece73845"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(4801), "192.161.1.1", new Guid("6f16bbf5-fc4b-441b-89a6-22b203302667"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IpAddress", "MasterID", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 10, 21, 11, 14, 6, 306, DateTimeKind.Local).AddTicks(4817), "192.161.1.1", new Guid("5763cad2-e9eb-4f3e-b310-c45f53f70acc"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
