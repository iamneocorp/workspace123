using dotnetapp3.DTOs;
using dotnetapp3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp3.Controllers
{
    [ApiController]
    [Route("api/users/addresses")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpPost]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult CreateAddress([FromBody] AddressDto addressDto)
        {
            try
            {
                var created = _addressService.CreateAddress(addressDto);
                return StatusCode(201, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Failed to create address",
                    message = ex.Message
                });
            }
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult GetAddressesByUserId(long userId)
        {
            try
            {
                var addresses = _addressService.GetAddressesByUserId(userId);
                return Ok(addresses);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve addresses" });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult GetAddressById(long id)
        {
            try
            {
                var address = _addressService.GetAddressById(id);
                if (address == null)
                {
                    return NotFound(new { error = "Address not found" });
                }

                return Ok(address);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve address" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult UpdateAddress(long id, [FromBody] AddressDto addressDto)
        {
            try
            {
                var updated = _addressService.UpdateAddress(id, addressDto);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { error = "Address not found" });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to update address" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult DeleteAddress(long id)
        {
            try
            {
                _addressService.DeleteAddress(id);
                return Ok(new { message = "Address deleted successfully" });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to delete address" });
            }
        }
    }
}
