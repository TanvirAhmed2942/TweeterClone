using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.DTOs
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = "";

        [Required]
        [StringLength(15, MinimumLength = 3)]
        [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "Only Letters, Numbers and _ are allowed")]
        public required string UserName { get; set; }


        [StringLength(160)]
        public string Bio { get; set; } = "";

        [StringLength(200)]
        public string? AvatarUrl { get; set; } = "";
        public string Password { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";

    }

    public class PatchUpdateUserDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Password { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
    }

}
