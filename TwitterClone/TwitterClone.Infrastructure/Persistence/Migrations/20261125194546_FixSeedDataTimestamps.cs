using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedDataTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d184923401"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 19, DateTimeKind.Utc).AddTicks(1859));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 19, DateTimeKind.Utc).AddTicks(2962));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 19, DateTimeKind.Utc).AddTicks(2965));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 30, DateTimeKind.Utc).AddTicks(9643));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 31, DateTimeKind.Utc).AddTicks(732));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 31, DateTimeKind.Utc).AddTicks(737));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 31, DateTimeKind.Utc).AddTicks(739));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 31, DateTimeKind.Utc).AddTicks(742));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 21, DateTimeKind.Utc).AddTicks(3671));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 21, DateTimeKind.Utc).AddTicks(4235));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 45, 45, 21, DateTimeKind.Utc).AddTicks(4237));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d184923401"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 456, DateTimeKind.Utc).AddTicks(8630));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 456, DateTimeKind.Utc).AddTicks(9486));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 456, DateTimeKind.Utc).AddTicks(9488));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(3983));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4956));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4960));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4962));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4964));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 458, DateTimeKind.Utc).AddTicks(6331));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 458, DateTimeKind.Utc).AddTicks(7163));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 19, 36, 15, 458, DateTimeKind.Utc).AddTicks(7166));
        }
    }
}
