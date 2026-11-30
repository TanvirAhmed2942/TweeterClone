using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixedSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d184923401"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 333, DateTimeKind.Utc).AddTicks(6216));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 333, DateTimeKind.Utc).AddTicks(6968));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 333, DateTimeKind.Utc).AddTicks(6970));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(5941));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6760));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6764));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6766));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6768));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d184923401"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 635, DateTimeKind.Utc).AddTicks(7462));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 635, DateTimeKind.Utc).AddTicks(8209));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 635, DateTimeKind.Utc).AddTicks(8211));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 641, DateTimeKind.Utc).AddTicks(5762));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 641, DateTimeKind.Utc).AddTicks(6563));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 641, DateTimeKind.Utc).AddTicks(6566));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 641, DateTimeKind.Utc).AddTicks(6568));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 641, DateTimeKind.Utc).AddTicks(6570));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 637, DateTimeKind.Utc).AddTicks(2451));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 637, DateTimeKind.Utc).AddTicks(2881));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 20, 11, 8, 637, DateTimeKind.Utc).AddTicks(2882));
        }
    }
}
