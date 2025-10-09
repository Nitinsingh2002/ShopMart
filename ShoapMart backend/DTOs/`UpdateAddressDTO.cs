using System.ComponentModel.DataAnnotations;

namespace ShoapMart.Api.DTOs
{
    public class UpdateAddressDTO
    {
        [Required]
        public string Id { get; set; } = string.Empty;
        [Required]
        [MinLength(2, ErrorMessage = "Street must be at least 2 characters long.")]
        [MaxLength(100, ErrorMessage = "Street cannot exceed 100 characters.")]
        public string Street { get; set; } = string.Empty;
        [Required]
        [MinLength(2, ErrorMessage = "City must be at least 2 characters long.")]
        [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string City { get; set; } = string.Empty;
        [Required]
        [MinLength(2, ErrorMessage = "State must be at least 2 characters long.")]
        [MaxLength(100, ErrorMessage = "State cannot exceed 100 characters.")]
        public string State { get; set; } = string.Empty;
        [Required]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "ZipCode must be exactly 6 characters long.")]
        public string ZipCode { get; set; } = string.Empty;
        [Required]
        [MinLength(2, ErrorMessage = "Country must be at least 2 characters long.")]
        [MaxLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        public string Country { get; set; } = string.Empty;
        public bool IsDefault { get; set; } = false;
        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "PhoneNumber must be exactly 10 characters long.")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}