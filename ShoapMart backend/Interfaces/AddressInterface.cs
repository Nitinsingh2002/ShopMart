using ShopMart.Api.Entities;

namespace ShoapMart.Api.interfaces
{
    public interface IAddressInterface
    {
        Task<IEnumerable<Address>> GetAllAddressesAsync(string userId);
        Task<Address?> GetAddressByIdAsync(string id, string userId);
        Task<Address> CreateAddressAsync(Address address);
        Task<Address> UpdateAddressAsync(Address address, string userId, string addressId);
        Task<bool> DeleteAddressAsync(string id, string userId);
    }
}