using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d184923401"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"));

            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "Users",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Users",
                type: "character varying(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "BookmarkId",
                table: "tweets",
                type: "uuid",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionName" },
                values: new object[,]
                {
                    { new Guid("3785201b-77e4-4474-ae0e-dff2c697b111"), new DateTime(2026, 11, 30, 7, 43, 43, 825, DateTimeKind.Utc).AddTicks(6636), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.read" },
                    { new Guid("3785201b-77e4-4474-ae0e-dff2c697b112"), new DateTime(2026, 11, 30, 7, 43, 43, 825, DateTimeKind.Utc).AddTicks(7415), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "roles.manage" },
                    { new Guid("3785201b-77e4-4474-ae0e-dff2c697b113"), new DateTime(2026, 11, 30, 7, 43, 43, 825, DateTimeKind.Utc).AddTicks(7417), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.delete" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "RoleName" },
                values: new object[,]
                {
                    { new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e1"), new DateTime(2026, 11, 30, 7, 43, 43, 827, DateTimeKind.Utc).AddTicks(1564), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Admin" },
                    { new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e2"), new DateTime(2026, 11, 30, 7, 43, 43, 827, DateTimeKind.Utc).AddTicks(2009), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Moderator" },
                    { new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e3"), new DateTime(2026, 11, 30, 7, 43, 43, 827, DateTimeKind.Utc).AddTicks(2011), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "User" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("f247cc68-9264-469e-8931-43f679f1f8b7"), new DateTime(2026, 11, 30, 7, 43, 43, 831, DateTimeKind.Utc).AddTicks(6551), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3785201b-77e4-4474-ae0e-dff2c697b111"), new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e2") },
                    { new Guid("f247cc68-9264-469e-8931-43f679f1f8b8"), new DateTime(2026, 11, 30, 7, 43, 43, 831, DateTimeKind.Utc).AddTicks(6553), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3785201b-77e4-4474-ae0e-dff2c697b112"), new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e2") },
                    { new Guid("f247cc68-9264-469e-8931-43f679f1f8c7"), new DateTime(2026, 11, 30, 7, 43, 43, 831, DateTimeKind.Utc).AddTicks(5706), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3785201b-77e4-4474-ae0e-dff2c697b111"), new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e7") },
                    { new Guid("f247cc68-9264-469e-8931-43f679f1f8c8"), new DateTime(2026, 11, 30, 7, 43, 43, 831, DateTimeKind.Utc).AddTicks(6546), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3785201b-77e4-4474-ae0e-dff2c697b112"), new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e7") },
                    { new Guid("f247cc68-9264-469e-8931-43f679f1f8c9"), new DateTime(2026, 11, 30, 7, 43, 43, 831, DateTimeKind.Utc).AddTicks(6549), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3785201b-77e4-4474-ae0e-dff2c697b113"), new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e7") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tweets_BookmarkId",
                table: "tweets",
                column: "BookmarkId");

            migrationBuilder.AddForeignKey(
                name: "FK_tweets_Bookmarks_BookmarkId",
                table: "tweets",
                column: "BookmarkId",
                principalTable: "Bookmarks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tweets_Bookmarks_BookmarkId",
                table: "tweets");

            migrationBuilder.DropIndex(
                name: "IX_tweets_BookmarkId",
                table: "tweets");

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f247cc68-9264-469e-8931-43f679f1f8b7"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f247cc68-9264-469e-8931-43f679f1f8b8"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f247cc68-9264-469e-8931-43f679f1f8c7"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f247cc68-9264-469e-8931-43f679f1f8c8"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f247cc68-9264-469e-8931-43f679f1f8c9"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e1"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e3"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3785201b-77e4-4474-ae0e-dff2c697b111"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3785201b-77e4-4474-ae0e-dff2c697b112"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3785201b-77e4-4474-ae0e-dff2c697b113"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e2"));

            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BookmarkId",
                table: "tweets");

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionName" },
                values: new object[,]
                {
                    { new Guid("0de2e620-3b56-42db-ba52-62d184923401"), new DateTime(2026, 11, 25, 20, 19, 24, 333, DateTimeKind.Utc).AddTicks(6216), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.read" },
                    { new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"), new DateTime(2026, 11, 25, 20, 19, 24, 333, DateTimeKind.Utc).AddTicks(6968), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "roles.manage" },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"), new DateTime(2026, 11, 25, 20, 19, 24, 333, DateTimeKind.Utc).AddTicks(6970), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.delete" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "RoleName" },
                values: new object[,]
                {
                    { new Guid("0de2e620-3b56-42db-ba52-62d1849234ea"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Admin" },
                    { new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Moderator" },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e85f"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "User" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e501"), new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(5941), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("0de2e620-3b56-42db-ba52-62d184923401"), new Guid("0de2e620-3b56-42db-ba52-62d1849234ea") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e502"), new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6760), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"), new Guid("0de2e620-3b56-42db-ba52-62d1849234ea") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e503"), new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6764), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("b9d25054-8918-4131-bf18-a3cd86d1e803"), new Guid("0de2e620-3b56-42db-ba52-62d1849234ea") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e601"), new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6766), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("0de2e620-3b56-42db-ba52-62d184923401"), new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1") },
                    { new Guid("b9d25054-8918-4131-bf18-a3cd86d1e602"), new DateTime(2026, 11, 25, 20, 19, 24, 339, DateTimeKind.Utc).AddTicks(6768), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("5e74994f-5528-4cca-913b-b25d90e1dc02"), new Guid("5e74994f-5528-4cca-913b-b25d90e1dcf1") }
                });
        }
    }
}
