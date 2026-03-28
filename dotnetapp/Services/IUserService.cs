using dotnetapp.DTOs;
using CommonLibrary.Models;

namespace dotnetapp.Services
{
    public interface IUserService
    {
        UserResponseDto GetUserById(long id);
        UserResponseDto GetUserByUsername(string username);
        IEnumerable<UserResponseDto> GetAllUsers(int page, int size);
        IEnumerable<UserResponseDto> GetUsersByRole(UserRole role);
        UserResponseDto RegisterUser(UserRegistrationDto registrationDto);
        UserResponseDto UpdateUserProfile(long id, UpdateUserDto updateDto);
        UserResponseDto UpdateUserRole(long id, UserRole role);
        bool UsernameExists(string username);
        bool EmailExists(string email);
    }
}
