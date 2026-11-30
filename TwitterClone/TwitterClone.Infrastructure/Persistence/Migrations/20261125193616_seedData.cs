using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class seedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PermissionName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionName" },
                values: new object[,]
                {
                    { new Guid("0de2e620-3b56-42db-ba52-62d184923401"), new DateTime(2026, 11, 25, 19, 36, 15, 456, DateTimeKind.Utc).AddTicks(8630), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.read" },
                    { new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"), new DateTime(2026, 11, 25, 19, 36, 15, 456, DateTimeKind.Utc).AddTicks(9486), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "roles.manage" },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"), new DateTime(2026, 11, 25, 19, 36, 15, 456, DateTimeKind.Utc).AddTicks(9488), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.delete" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "RoleName" },
                values: new object[,]
                {
                    { new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"), new DateTime(2026, 11, 25, 19, 36, 15, 458, DateTimeKind.Utc).AddTicks(6331), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Admin" },
                    { new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"), new DateTime(2026, 11, 25, 19, 36, 15, 458, DateTimeKind.Utc).AddTicks(7163), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Moderator" },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"), new DateTime(2026, 11, 25, 19, 36, 15, 458, DateTimeKind.Utc).AddTicks(7166), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "User" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"), new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(3983), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("0de2e620-3b56-42db-ba52-62d184923401"), new Guid("0de2e620-3b56-42db-ba52-62d1849234ea") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"), new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4956), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"), new Guid("0de2e620-3b56-42db-ba52-62d1849234ea") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"), new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4960), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"), new Guid("0de2e620-3b56-42db-ba52-62d1849234ea") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"), new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4962), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("0de2e620-3b56-42db-ba52-62d184923401"), new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"), new DateTime(2026, 11, 25, 19, 36, 15, 467, DateTimeKind.Utc).AddTicks(4964), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"), new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Id",
                table: "Permissions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_PermissionName",
                table: "Permissions",
                column: "PermissionName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId",
                table: "RolePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                table: "Roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
