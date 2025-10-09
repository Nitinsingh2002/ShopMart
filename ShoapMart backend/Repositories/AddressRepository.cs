// Add this if IAddressInterface is defined elsewhere

using Microsoft.EntityFrameworkCore;
using ShoapMart.Api.Data;
using ShoapMart.Api.interfaces;
using ShopMart.Api.Entities;

namespace ShoapMart.Api.Repositories
{
    public class AddressRepository : IAddressInterface
    {
        private readonly ShopMartContext _context;

        public AddressRepository(ShopMartContext _context)
        {
            this._context = _context;
        }
        public async Task<IEnumerable<Address>> GetAllAddressesAsync(string userId)
        {
            var addresses = await _context.Addresses.AsNoTracking().Where(a => a.UserId == userId).ToListAsync(); ;
            return addresses;
        }

        public Task<Address?> GetAddressByIdAsync(string userId, string addressId)
        {
            // Use .AsNoTracking() for read-only queries to improve performance and reduce memory usage by disabling change tracking.
            var address = _context.Addresses.AsNoTracking().FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            return address;
        }

        public async Task<Address> CreateAddressAsync(Address address)
        {
            var user = await _context.Users.FindAsync(address.UserId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found");
            }

            // Add the address
            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();
            return address;
        }

        public async Task<Address> UpdateAddressAsync(Address address, string userId, string addressId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found");
            }

            var existingAddress = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (existingAddress == null)
            {
                throw new KeyNotFoundException("Address not found or does not belong to the user");
            }
            existingAddress.Street = address.Street;
            existingAddress.City = address.City;
            existingAddress.State = address.State;
            existingAddress.ZipCode = address.ZipCode;
            existingAddress.Country = address.Country;
            existingAddress.PhoneNumber = address.PhoneNumber;
            existingAddress.IsDefault = address.IsDefault;

            await _context.SaveChangesAsync();
            return existingAddress;
        }

        public async Task<bool> DeleteAddressAsync(string userId, string addressId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found");
            }

            var address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (address == null)
            {
                throw new KeyNotFoundException("Address not found or does not belong to the user");
            }

            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}