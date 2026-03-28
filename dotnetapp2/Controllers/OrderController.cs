using dotnetapp2.DTOs;
using CommonLibrary.Models;
using dotnetapp2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace dotnetapp2.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // ===================== CREATE ORDER =====================
        [HttpPost]
        [Authorize(Roles = "CUSTOMER")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest orderRequest)
        {
            try
            {
                // Basic validation
                if (orderRequest == null ||
                    orderRequest.UserId <= 0 ||
                    orderRequest.TotalAmount <= 0 ||
                    orderRequest.Items == null ||
                    !orderRequest.Items.Any())
                {
                    return BadRequest(new
                    {
                        error = "Invalid request. userId, totalAmount, and items are required."
                    });
                }

                // Role validation (extra safety even though Authorize is present)
                var roles = User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList();

                if (roles.Contains("ADMIN") || roles.Contains("SELLER"))
                {
                    return StatusCode(403, new
                    {
                        error = "Only customers can place orders."
                    });
                }

                // Create Order entity
                var order = new Order
                {
                    UserId = orderRequest.UserId,
                    TotalAmount = orderRequest.TotalAmount,
                    ShippingAddress = orderRequest.ShippingAddress
                };

                // JWT token (for downstream microservices)
                var token = Request.Headers["Authorization"]
                    .FirstOrDefault()
                    ?.Replace("Bearer ", "");

                // Call service
                var created = await _orderService.CreateOrder(
                    order,
                    orderRequest.Items,
                    token
                );

                return StatusCode(201, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Failed to create order",
                    message = ex.Message
                });
            }
        }



        // // ===================== CREATE ORDER =====================
        // [HttpPost]
        // [Authorize(Roles = "CUSTOMER")]
        // public async Task<IActionResult> CreateOrder([FromBody] Dictionary<string, object> orderRequest)
        // {
        //     try
        //     {
        //         if (!orderRequest.ContainsKey("userId") ||
        //             !orderRequest.ContainsKey("totalAmount") ||
        //             !orderRequest.ContainsKey("items"))
        //         {
        //             return BadRequest(new
        //             {
        //                 error = "Missing required fields: userId, totalAmount, items"
        //             });
        //         }

        //         var roles = User.Claims
        //             .Where(c => c.Type == ClaimTypes.Role)
        //             .Select(c => c.Value)
        //             .ToList();

        //         if (roles.Contains("ADMIN"))
        //         {
        //             return StatusCode(403, new
        //             {
        //                 error = "Administrators cannot create orders. Only customers can place orders."
        //             });
        //         }

        //         if (roles.Contains("SELLER"))
        //         {
        //             return StatusCode(403, new
        //             {
        //                 error = "Sellers cannot create orders. Only customers can place orders."
        //             });
        //         }

        //         long userId = Convert.ToInt64(orderRequest["userId"]);

        //         var order = new Order
        //         {
        //             UserId = userId,
        //             TotalAmount = Convert.ToDecimal(orderRequest["totalAmount"]),
        //             ShippingAddress = orderRequest["shippingAddress"]?.ToString()
        //         };

        //         var items = orderRequest["items"] as List<Dictionary<string, object>>;
        //         if (items == null || items.Count == 0)
        //         {
        //             return BadRequest(new { error = "Order must contain at least one item" });
        //         }

        //         var token = Request.Headers["Authorization"]
        //             .FirstOrDefault()?.Replace("Bearer ", "");

        //         var created = await _orderService.CreateOrder(order, items, token);
        //         return StatusCode(201, created);
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, new
        //         {
        //             error = "Failed to create order",
        //             message = ex.Message
        //         });
        //     }
        // }

        // ===================== GET ORDERS BY USER =====================
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult GetOrdersByUserId(long userId)
        {
            try
            {
                var orders = _orderService.GetOrdersByUserId(userId);
                return Ok(orders);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve orders" });
            }
        }

        // ===================== GET ORDER BY ID =====================
        [HttpGet("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult GetOrderById(long id)
        {
            try
            {
                var orderOpt = _orderService.GetOrderById(id);
                if (orderOpt == null)
                {
                    return NotFound(new { error = "Order not found" });
                }

                return Ok(new
                {
                    order = orderOpt,
                    items = _orderService.GetOrderItems(id)
                });
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve order" });
            }
        }

        // ===================== GET ALL ORDERS =====================
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        public IActionResult GetAllOrders()
        {
            try
            {
                return Ok(_orderService.GetAllOrders());
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve orders" });
            }
        }

        // ===================== SELLER ORDERS =====================
        // ===================== SELLER ORDERS =====================
        [HttpGet("seller/my-orders")]
        [Authorize(Roles = "SELLER,ADMIN")]
        public async Task<IActionResult> GetSellerOrders()
        {
            try
            {
                // Extract seller ID from JWT claims (using lowercase "userId" as set in AuthController)
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                
                if (userIdClaim == null || string.IsNullOrEmpty(userIdClaim.Value))
                {
                    return Unauthorized(new { error = "User ID not found in token" });
                }

                long sellerId = Convert.ToInt64(userIdClaim.Value);
                Console.WriteLine("sellet "+ sellerId);

                // Get orders that contain products from this seller
                var sellerOrders = await _orderService.GetOrdersBySellerId(sellerId);
                
                return Ok(sellerOrders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    error = "Failed to retrieve orders",
                    message = ex.Message 
                });
            }
        }

        [HttpGet("{id}/items")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult GetOrderItems(long id)
        {
            try
            {
                var order = _orderService.GetOrderById(id);
                if (order == null)
                {
                    return NotFound(new { error = "Order not found" });
                }

                var items = _orderService.GetOrderItems(id);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new 
                { 
                    error = "Failed to retrieve order items",
                    message = ex.Message
                });
            }
        }

        // // ===================== UPDATE ORDER STATUS =====================
        // [HttpPut("{id}/status")]
        // [Authorize(Roles = "ADMIN,SELLER")]
        // public async Task<IActionResult> UpdateOrderStatus(long id, [FromBody] Dictionary<string, string> statusRequest)
        // {
        //     try
        //     {
        //         var status = Enum.Parse<OrderStatus>(
        //             statusRequest["status"], true);

        //         var updated = await _orderService.UpdateOrderStatus(id, status);
        //         return Ok(updated);
        //     }
        //     catch
        //     {
        //         return BadRequest(new { error = "Failed to update order status" });
        //     }
        // }

        // ===================== UPDATE ORDER STATUS =====================
        [HttpPut("{id}/status")]
        [Authorize(Roles = "ADMIN,SELLER,CUSTOMER")]
        public async Task<IActionResult> UpdateOrderStatus(
            long id,
            [FromBody] UpdateOrderStatusRequest request)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), request.Status))
            {
                return BadRequest(new { error = "Invalid order status" });
            }

            var updated = await _orderService.UpdateOrderStatus(id, request.Status);
            return Ok(updated);
        }

    }
}
