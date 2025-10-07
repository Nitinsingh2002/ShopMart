using System.ComponentModel.DataAnnotations;

namespace ShoapMart.Api.DTOs
{
    public class ResetPasswordRequestDTO
    {
        [Required]
        [EmailAddress]
        public string email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [RegularExpression(@"^.*$", ErrorMessage = "Password must meet complexity requirements.")]
        public string password { get; set; } = string.Empty;

        [Required]
        public string token { get; set; } = string.Empty;
    }
}