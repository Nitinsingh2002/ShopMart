namespace ShoapMart.Api.DTOs
{
    public class AddressResponseDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public bool IsDefault { get; set; } = false;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}