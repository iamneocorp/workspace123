using dotnetapp3.DTOs;
using CommonLibrary.Models;

namespace dotnetapp3.Services
{
    public interface IAddressService
    {
        Address CreateAddress(AddressDto addressDto);
        Address GetAddressById(long id);
        IEnumerable<Address> GetAddressesByUserId(long userId);
        Address UpdateAddress(long id, AddressDto addressDto);
        void DeleteAddress(long id);
    }
}
