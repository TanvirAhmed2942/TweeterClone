using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.DTOs
{
    public class SetUsersRoleDto
    {
        [Required]
        public List<string> Roles { get; set; } = new List<string>();
    }
}
