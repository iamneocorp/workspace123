using dotnetapp.DTOs;
using CommonLibrary.Models;
using dotnetapp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "ADMIN,SELLER,CUSTOMER")]
        public IActionResult GetUserById(long id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Failed to retrieve user",
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public IActionResult GetAllUsers([FromQuery] int page = 0, [FromQuery] int size = 10)
        {
            try
            {
                var users = _userService.GetAllUsers(page, size);
                return Ok(users);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve users" });
            }
        }

        [HttpGet("sellers")]
        [Authorize(Roles = "ADMIN")]
        public IActionResult GetAllSellers()
        {
            try
            {
                var sellers = _userService.GetUsersByRole(UserRole.SELLER);
                return Ok(sellers);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve sellers" });
            }
        }

        [HttpGet("customers")]
        [Authorize(Roles = "ADMIN")]
        public IActionResult GetAllCustomers()
        {
            try
            {
                var customers = _userService.GetUsersByRole(UserRole.CUSTOMER);
                return Ok(customers);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve customers" });
            }
        }

        [HttpGet("username/{username}")]
        [Authorize(Roles = "ADMIN,SELLER,CUSTOMER")]
        public IActionResult GetUserByUsername(string username)
        {
            try
            {
                var user = _userService.GetUserByUsername(username);
                if (user == null)
                {
                    return NotFound(new { error = "User not found" });
                }

                return Ok(user);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to get user" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN,SELLER,CUSTOMER")]
        public IActionResult UpdateUser(long id, [FromBody] UpdateUserDto updateDto)
        {
            try
            {
                var updated = _userService.UpdateUserProfile(id, updateDto);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "User not found" });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to update user" });
            }
        }

        [HttpPut("{id}/role")]
        [Authorize(Roles = "ADMIN")]
        public IActionResult UpdateUserRole(long id, [FromBody] Dictionary<string, string> roleRequest)
        {
            try
            {
                var role = Enum.Parse<UserRole>(roleRequest["role"], true);
                var updated = _userService.UpdateUserRole(id, role);
                return Ok(updated);
            }
            catch
            {
                return BadRequest(new { error = "Failed to update user role" });
            }
        }
    }
}
