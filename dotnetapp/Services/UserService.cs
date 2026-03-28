using dotnetapp.DTOs;
using CommonLibrary.Models;
using dotnetapp.Repositories;
using Microsoft.AspNetCore.Identity;

namespace dotnetapp.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public UserResponseDto GetUserById(long id)
        {
            var user = _userRepository.FindById(id);
            return user != null ? MapToDto(user) : null;
        }

        public UserResponseDto GetUserByUsername(string username)
        {
            var user = _userRepository.FindByUsername(username);
            return user != null ? MapToDto(user) : null;
        }

        public IEnumerable<UserResponseDto> GetAllUsers(int page, int size)
        {
            var users = _userRepository.FindAll()
                .Skip(page * size)
                .Take(size)
                .ToList();

            return users.Select(MapToDto);
        }

        public IEnumerable<UserResponseDto> GetUsersByRole(UserRole role)
        {
            var users = _userRepository.FindByRole(role);
            return users.Select(MapToDto);
        }

        public UserResponseDto RegisterUser(UserRegistrationDto registrationDto)
        {
            var user = new User
            {
                UserName = registrationDto.Username,
                Email = registrationDto.Email,
                FirstName = registrationDto.FirstName,
                LastName = registrationDto.LastName,
                Phone = registrationDto.Phone,
                DateOfBirth = registrationDto.DateOfBirth,
                Address = registrationDto.Address,
                Role = registrationDto.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            user.Password = _passwordHasher.HashPassword(user, registrationDto.Password);
            
            _userRepository.Save(user);

            return MapToDto(user);
        }

        public UserResponseDto UpdateUserProfile(long id, UpdateUserDto updateDto)
        {
            var user = _userRepository.FindById(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {id} not found");
            }

            user.FirstName = updateDto.FirstName ?? user.FirstName;
            user.LastName = updateDto.LastName ?? user.LastName;
            user.Phone = updateDto.Phone ?? user.Phone;
            user.DateOfBirth = updateDto.DateOfBirth ?? user.DateOfBirth;
            user.Address = updateDto.Address ?? user.Address;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepository.Save(user);

            return MapToDto(user);
        }

        public UserResponseDto UpdateUserRole(long id, UserRole role)
        {
            var user = _userRepository.FindById(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {id} not found");
            }

            user.Role = role;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepository.Save(user);

            return MapToDto(user);
        }

        public bool UsernameExists(string username)
        {
            return _userRepository.UsernameExists(username);
        }

        public bool EmailExists(string email)
        {
            return _userRepository.EmailExists(email);
        }

        private UserResponseDto MapToDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}
