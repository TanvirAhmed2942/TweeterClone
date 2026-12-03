namespace TwitterClone.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public Permission(Guid id) : base(id)
        {
        }

        public required string PermissionNames { get; set; }

        public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
