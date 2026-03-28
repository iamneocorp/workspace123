using dotnetapp2.DTOs;
using dotnetapp2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace dotnetapp2.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // ===================== GET CART =====================
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "CUSTOMER")]
        public IActionResult GetCart(long userId)
        {
            try
            {
                var cart = _cartService.GetCartByUserId(userId);
                var response = _cartService.GetCartWithItems(cart.Id);
                return Ok(response);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve cart" });
            }
        }

        // ===================== ADD TO CART =====================
        [HttpPost("add")]
        [Authorize(Roles = "CUSTOMER")]
        public IActionResult AddToCart([FromBody] AddToCartDto request)
        {
            try
            {
                var roles = User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList();

                if (roles.Contains("ADMIN"))
                {
                    return StatusCode(403, new
                    {
                        error = "Administrators cannot add items to cart. Only customers can use the shopping cart."
                    });
                }

                if (roles.Contains("SELLER"))
                {
                    return StatusCode(403, new
                    {
                        error = "Sellers cannot add items to cart. Only customers can use the shopping cart."
                    });
                }

                var cart = _cartService.AddItemToCart(
                    request.UserId,
                    request.ProductId,
                    request.Quantity,
                    request.Price
                );

                return Ok(new
                {
                    message = "Item added to cart",
                    cart
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Failed to add item to cart",
                    message = ex.Message
                });
            }
        }

        // ===================== REMOVE FROM CART =====================
        [HttpDelete("remove")]
        [Authorize(Roles = "CUSTOMER")]
        public IActionResult RemoveFromCart([FromQuery] long userId, [FromQuery] long productId)
        {
            try
            {
                var cart = _cartService.RemoveItemFromCart(userId, productId);
                return Ok(new
                {
                    message = "Item removed from cart",
                    cart
                });
            }
            catch
            {
                return BadRequest(new { error = "Failed to remove item from cart" });
            }
        }

        // ===================== UPDATE QUANTITY =====================
        // [HttpPut("update")]
        // [Authorize(Roles = "CUSTOMER")]
        // public IActionResult UpdateQuantity([FromBody] Dictionary<string, object> request)
        // {
        //     try
        //     {
        //         long userId = Convert.ToInt64(request["userId"]);
        //         long productId = Convert.ToInt64(request["productId"]);
        //         int quantity = Convert.ToInt32(request["quantity"]);

        //         var cart = _cartService.UpdateItemQuantity(userId, productId, quantity);

        //         return Ok(new
        //         {
        //             message = "Cart updated",
        //             cart
        //         });
        //     }
        //     catch
        //     {
        //         return BadRequest(new { error = "Failed to update cart" });
        //     }
        // }
        // ===================== UPDATE QUANTITY =====================
        [HttpPut("update")]
        [Authorize(Roles = "CUSTOMER")]
        public IActionResult UpdateQuantity(
            [FromBody] UpdateCartQuantityRequest request)
        {
            try
            {
                if (request.Quantity <= 0)
                {
                    return BadRequest(new
                    {
                        error = "Quantity must be greater than zero"
                    });
                }

                var cart = _cartService.UpdateItemQuantity(
                    request.UserId,
                    request.ProductId,
                    request.Quantity
                );

                return Ok(new
                {
                    message = "Cart updated",
                    cart
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Failed to update cart",
                    message = ex.Message
                });
            }
        }


        // ===================== CLEAR CART =====================
        [HttpDelete("clear/{userId}")]
        [Authorize(Roles = "CUSTOMER")]
        public IActionResult ClearCart(long userId)
        {
            try
            {
                _cartService.ClearCart(userId);
                return Ok(new { message = "Cart cleared" });
            }
            catch
            {
                return BadRequest(new { error = "Failed to clear cart" });
            }
        }
    }
}
