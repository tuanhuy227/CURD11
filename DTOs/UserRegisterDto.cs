using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class UserRegisterDto
    {
        [Required]
        public required string Username { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public required string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
        public required string Password { get; set; }

        public string? Role { get; set; }
    }
}