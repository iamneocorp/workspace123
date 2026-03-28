using dotnetapp3.Data;
using dotnetapp3.DTOs;
using CommonLibrary.Models;

namespace dotnetapp3.Services
{
    public class AddressService : IAddressService
    {
        private readonly AppDbContext _context;

        public AddressService(AppDbContext context)
        {
            _context = context;
        }

        public Address CreateAddress(AddressDto addressDto)
        {
            var address = new Address
            {
                UserId = addressDto.UserId ?? 0,
                StreetAddress = addressDto.StreetAddress,
                City = addressDto.City,
                State = addressDto.State,
                Country = addressDto.Country,
                PostalCode = addressDto.PostalCode,
                IsDefault = addressDto.IsDefault ?? false,
                AddressType = addressDto.AddressType ?? CommonLibrary.Models.AddressType.SHIPPING,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // If this is set as default, unset other default addresses for this user
            if (address.IsDefault)
            {
                var existingDefaults = _context.Addresses
                    .Where(a => a.UserId == address.UserId && a.IsDefault)
                    .ToList();

                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                }
            }

            _context.Addresses.Add(address);
            _context.SaveChanges();

            return address;
        }

        public Address GetAddressById(long id)
        {
            return _context.Addresses.Find(id);
        }

        public IEnumerable<Address> GetAddressesByUserId(long userId)
        {
            return _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .ToList();
        }

        public Address UpdateAddress(long id, AddressDto addressDto)
        {
            var address = _context.Addresses.Find(id);
            if (address == null)
            {
                throw new KeyNotFoundException($"Address with ID {id} not found");
            }

            address.StreetAddress = addressDto.StreetAddress;
            address.City = addressDto.City;
            address.State = addressDto.State;
            address.Country = addressDto.Country;
            address.PostalCode = addressDto.PostalCode;
            address.IsDefault = addressDto.IsDefault ?? false;
            address.AddressType = addressDto.AddressType ?? CommonLibrary.Models.AddressType.SHIPPING;
            address.UpdatedAt = DateTime.UtcNow;

            // If this is set as default, unset other default addresses for this user
            if (address.IsDefault)
            {
                var existingDefaults = _context.Addresses
                    .Where(a => a.UserId == address.UserId && a.IsDefault && a.Id != id)
                    .ToList();

                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                }
            }

            _context.SaveChanges();

            return address;
        }

        public void DeleteAddress(long id)
        {
            var address = _context.Addresses.Find(id);
            if (address != null)
            {
                _context.Addresses.Remove(address);
                _context.SaveChanges();
            }
        }
    }
}
