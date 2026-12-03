using TwitterClone.Domain.Constants;

namespace TwitterClone.Infrastructure.Persistence
{
    public static class SeedData
    {
        private static readonly DateTime SeedCreatedAt = new DateTime(2026, 11, 23, 0, 0, 0, DateTimeKind.Utc);

        public static readonly Guid AdminRoleId = new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e1");
        public static readonly Guid ModeratorRoleId = new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e2");
        public static readonly Guid UserRoleId = new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d5e3");
        public static readonly Guid SuperAdminRoleId = new Guid("f8685b0c-1caa-4af6-b985-4645b3d4d555");


        public static readonly Guid UsersReadPermissionId = new Guid("3785201b-77e4-4474-ae0e-dff2c697b111");
        public static readonly Guid UsersDeletePermissionId = new Guid("3785201b-77e4-4474-ae0e-dff2c697b112");
        public static readonly Guid RolesManagePermissionId = new Guid("3785201b-77e4-4474-ae0e-dff2c697b113");



        public static object[] Roles()
        {
            return new object[]
            {
               new {Id = AdminRoleId, RoleNames = RoleNames.Admin, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty},
               new {Id = ModeratorRoleId, RoleNames = RoleNames.Moderator, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty},
               new {Id = UserRoleId, RoleNames = RoleNames.User, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty},
               new {Id = SuperAdminRoleId, RoleNames = RoleNames.SuperAdmin, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty}

            };
        }

        public static object[] Permissions()
        {
            return new object[]
            {
                new { Id = UsersReadPermissionId, PermissionNames = PermissionNames.UsersRead, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = UsersDeletePermissionId, PermissionNames = PermissionNames.UsersDelete, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = RolesManagePermissionId, PermissionNames = PermissionNames.RolesManage, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
            };
        }


        public static object[] RolePermissions()
        {
            return new object[]
            {
                // Admin: everything
                new { Id = new Guid("0985ea89-e859-421c-ac32-d25ae956464e"), RoleId = AdminRoleId, PermissionId = UsersReadPermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = new Guid("1401901b-3fe6-4e3f-9854-9c31338de432"), RoleId = AdminRoleId, PermissionId = UsersDeletePermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = new Guid("3850ecbd-8ed0-4f76-a437-e566fd5ed490"), RoleId = AdminRoleId, PermissionId = RolesManagePermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },

                // Moderator: read and delete users
                new { Id = new Guid("9f09f2e7-1255-4c97-8a05-3369f1b6290f"), RoleId = ModeratorRoleId, PermissionId = UsersReadPermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = new Guid("dbf270d8-faf9-4f66-a180-72f543824190"), RoleId = ModeratorRoleId, PermissionId = UsersDeletePermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
            };
        }
    }
}
