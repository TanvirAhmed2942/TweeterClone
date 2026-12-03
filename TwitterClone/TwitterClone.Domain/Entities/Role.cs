namespace TwitterClone.Domain.Entities
{
    public class Role : BaseEntity
    {
        public Role(Guid id) : base(id) { }
        public Role(Guid id, DateTime createdAt) : base(id, createdAt) { }

        public required string RoleNames { get; set; }

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
