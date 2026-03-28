using dotnetapp4.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp4.Controllers
{
    [ApiController]
    [Route("api/users/wishlist")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpPost]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult AddToWishlist([FromBody] Dictionary<string, long> request)
        {
            try
            {
                var wishlist = _wishlistService.AddToWishlist(
                    request["userId"],
                    request["productId"]
                );

                return StatusCode(201, wishlist);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult GetWishlist(long userId)
        {
            try
            {
                var wishlist = _wishlistService.GetWishlistByUserId(userId);
                return Ok(wishlist);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve wishlist" });
            }
        }

        [HttpGet("check")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult CheckProductInWishlist([FromQuery] long userId, [FromQuery] long productId)
        {
            try
            {
                var exists = _wishlistService.IsProductInWishlist(userId, productId);
                return Ok(new { exists });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to check wishlist" });
            }
        }

        [HttpDelete]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult RemoveFromWishlist([FromQuery] long userId, [FromQuery] long productId)
        {
            try
            {
                _wishlistService.RemoveFromWishlist(userId, productId);
                return Ok(new { message = "Product removed from wishlist" });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to remove from wishlist" });
            }
        }

        [HttpDelete("user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult ClearWishlist(long userId)
        {
            try
            {
                _wishlistService.ClearWishlist(userId);
                return Ok(new { message = "Wishlist cleared" });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to clear wishlist" });
            }
        }
    }
}
