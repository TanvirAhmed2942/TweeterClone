using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence
{
    public static class SeedData
    {
        public static Role[] Roles()
        {
            return new Role[]
            {
                new Role(Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e1")) { RoleName = RoleNames.Admin },
                new Role(Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e2")) { RoleName = RoleNames.Moderator },
                new Role(Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e3")) { RoleName = RoleNames.User },
            };
        }

        public static Permission[] Permissions()
        {
            return new Permission[]
            {
                new Permission(Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b111")) { PermissionName = PermissionNames.UsersRead },
                new Permission(Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b112")) { PermissionName = PermissionNames.RolesManage },
                new Permission(Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b113")) { PermissionName = PermissionNames.UsersDelete },
            };
        }

        public static RolePermissoin[] RolePermissions()
        {
            return new RolePermissoin[]
            {
                // Admin: everything
                new RolePermissoin(Guid.Parse("f247cc68-9264-469e-8931-43f679f1f8c7")) { RoleId = Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e7"), PermissionId = Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b111") },
                new RolePermissoin(Guid.Parse("f247cc68-9264-469e-8931-43f679f1f8c8")){ RoleId = Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e7"), PermissionId = Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b112") },
                new RolePermissoin(Guid.Parse("f247cc68-9264-469e-8931-43f679f1f8c9")) { RoleId = Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e7"), PermissionId = Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b113") },

                // Moderator: read and delete users
                new RolePermissoin(Guid.Parse("f247cc68-9264-469e-8931-43f679f1f8b7")) { RoleId = Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e2"), PermissionId = Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b111") },
                new RolePermissoin(Guid.Parse("f247cc68-9264-469e-8931-43f679f1f8b8")) { RoleId = Guid.Parse("f8685b0c-1caa-4af6-b985-4645b3d4d5e2"), PermissionId = Guid.Parse("3785201b-77e4-4474-ae0e-dff2c697b112") }
            };
        }
    }
}
