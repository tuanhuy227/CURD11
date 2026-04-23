using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class UserLoginDto
    {
        [Required]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
