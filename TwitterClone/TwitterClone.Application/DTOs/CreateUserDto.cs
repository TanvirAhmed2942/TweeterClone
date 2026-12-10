using System.ComponentModel.DataAnnotations;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.DTOs
{
    //public class CreateUserDto
    //{
    //    public string FirstName { get; set; } = "";
    //    public string LastName { get; set; } = "";
    //    [EmailAddress]
    //    public string Email { get; set; } = "";

    //    public required string PassWordHash { get; set; } = "";
    //    public string Gender { get; set; } = "";
    //    public string Phone { get; set; } = "";
    //}
    public class CreateUserDto
    {
        [Required]
        [StringLength(50)]
        public required string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public required string LastName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        public required string Password { get; set; }

        [Required]
        [StringLength(15, MinimumLength = 3)]
        [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "Only Letters, Numbers and _ are allowed")]
        public required string UserName { get; set; }
        public string Bio { get; set; } = "";
        public string? AvatarUrl { get; set; } = "";

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }

    public class ResponseUserDto
    {
        public Guid? Id { get; set; }
        public string? FirstName { get; set; } = "";
        public string? LastName { get; set; } = "";
        public string? UserName { get; set; } = "";
        public string? Bio { get; set; } = "";
        public string? AvatarUrl { get; set; } = "";
        public string? Email { get; set; } = "";
        public string? Gender { get; set; } = "";
        public string? Phone { get; set; } = "";
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
        public List<string> Permissions { get; set; } = new List<string>();

    }
}
