namespace TwitterClone.Application.DTOs
{
    public class RoleDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();

        //false for superadmin: only configuration grants it
        public bool Assignable { get; set; }
    }
}
