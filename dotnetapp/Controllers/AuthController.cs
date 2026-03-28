using System.Security.Claims;
using dotnetapp.DTOs;
using CommonLibrary.Models;
using dotnetapp.Repositories;
using dotnetapp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtUtils _jwtUtils;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthController(
            IUserService userService,
            IJwtUtils jwtUtils,
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher)
        {
            _userService = userService;
            _jwtUtils = jwtUtils;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        // ========================= LOGIN =========================
        [HttpPost("login")]
        public IActionResult Login([FromBody] Dictionary<string, string> loginRequest)
        {
            try
            {
                var username = loginRequest["username"];
                var password = loginRequest["password"];

                var user = _userRepository.FindByUsername(username);
                if (user == null)
                {
                    return Unauthorized(new
                    {
                        error = "Invalid credentials"
                    });
                }

                var result = _passwordHasher.VerifyHashedPassword(
                    user, user.Password, password);

                if (result == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new
                    {
                        error = "Invalid credentials"
                    });
                }

                var userDto = _userService.GetUserByUsername(username);

                var claims = new Dictionary<string, object>();
                if (userDto != null)
                {
                    claims["userId"] = userDto.Id;
                    claims["role"] = userDto.Role.ToString();
                }

                var token = _jwtUtils.GenerateTokenWithClaims(username, claims);

                return Ok(new
                {
                    token,
                    type = "Bearer",
                    user = userDto
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new
                {
                    error = "Invalid credentials",
                    message = ex.Message
                });
            }
        }

        // ========================= REGISTER =========================
        [HttpPost("register")]
        public IActionResult Register([FromBody] UserRegistrationDto registrationDto)
        {
            try
            {
                if (_userService.UsernameExists(registrationDto.Username))
                {
                    return Conflict(new { error = "Username already exists" });
                }

                if (_userService.EmailExists(registrationDto.Email))
                {
                    return Conflict(new { error = "Email already exists" });
                }

                var userDto = _userService.RegisterUser(registrationDto);

                return StatusCode(201, new
                {
                    message = "User registered successfully",
                    user = userDto
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Registration failed",
                    message = ex.Message
                });
            }
        }

        // ========================= VALIDATE TOKEN =========================
        [HttpPost("validate")]
        public IActionResult ValidateToken([FromBody] Dictionary<string, string> tokenRequest)
        {
            try
            {
                if (!tokenRequest.ContainsKey("token") ||
                    string.IsNullOrEmpty(tokenRequest["token"]))
                {
                    return BadRequest(new { error = "Token is required" });
                }

                var token = tokenRequest["token"];
                var isValid = _jwtUtils.ValidateToken(token);

                var response = new Dictionary<string, object>
                {
                    ["valid"] = isValid
                };

                if (isValid)
                {
                    var username = _jwtUtils.ExtractUsername(token);
                    var userDto = _userService.GetUserByUsername(username);
                    response["user"] = userDto;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Token validation failed",
                    message = ex.Message
                });
            }
        }

        // ========================= REFRESH TOKEN =========================
        [HttpPost("refresh")]
        public IActionResult RefreshToken([FromBody] Dictionary<string, string> tokenRequest)
        {
            try
            {
                if (!tokenRequest.ContainsKey("token") ||
                    string.IsNullOrEmpty(tokenRequest["token"]))
                {
                    return BadRequest(new { error = "Token is required" });
                }

                var token = tokenRequest["token"];

                if (_jwtUtils.ValidateToken(token))
                {
                    var username = _jwtUtils.ExtractUsername(token);
                    var userDto = _userService.GetUserByUsername(username);

                    if (userDto != null)
                    {
                        var newToken = _jwtUtils.GenerateToken(username, userDto.Role);

                        return Ok(new
                        {
                            token = newToken,
                            type = "Bearer",
                            user = userDto
                        });
                    }
                }

                return Unauthorized(new { error = "Invalid token" });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Token refresh failed",
                    message = ex.Message
                });
            }
        }

        // ========================= CHANGE PASSWORD =========================
        [HttpPost("change-password")]
        public IActionResult ChangePassword([FromBody] Dictionary<string, string> passwordRequest)
        {
            try
            {
                if (!passwordRequest.ContainsKey("username") ||
                    !passwordRequest.ContainsKey("currentPassword") ||
                    !passwordRequest.ContainsKey("newPassword"))
                {
                    return BadRequest(new { error = "Missing required fields" });
                }

                var username = passwordRequest["username"];
                var currentPassword = passwordRequest["currentPassword"];
                var newPassword = passwordRequest["newPassword"];

                var user = _userRepository.FindByUsername(username);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                var result = _passwordHasher.VerifyHashedPassword(
                    user, user.Password, currentPassword);

                if (result == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new { error = "Current password is incorrect" });
                }

                if (newPassword.Length < 8)
                {
                    return BadRequest(new
                    {
                        error = "New password must be at least 8 characters long"
                    });
                }

                user.Password = _passwordHasher.HashPassword(user, newPassword);
                user.UpdatedAt = DateTime.UtcNow;

                _userRepository.Save(user);

                return Ok(new { message = "Password changed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Password change failed",
                    message = ex.Message
                });
            }
        }
    }
}
