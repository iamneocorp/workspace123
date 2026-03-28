using CommonLibrary.Models;
using dotnetapp3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp3.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // ===================== PROCESS PAYMENT =====================
        [HttpPost]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public async Task<IActionResult> ProcessPayment([FromBody] Payment payment)
        {
            try
            {
                var token = ExtractTokenFromRequest();

                if (payment.OrderId == 0 ||
                    payment.UserId == 0 ||
                    payment.Amount <= 0)
                {
                    return BadRequest(new
                    {
                        error = "Missing required fields: orderId, userId, amount"
                    });
                }

                var processed = await _paymentService.ProcessPayment(payment, token);
                return StatusCode(201, processed);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Failed to process payment",
                    message = ex.Message
                });
            }
        }

        private string ExtractTokenFromRequest()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                return authHeader.Substring(7);
            }
            return null;
        }

        // ===================== GET BY USER =====================
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN")]
        public IActionResult GetPaymentsByUserId(long userId)
        {
            try
            {
                var payments = _paymentService.GetPaymentsByUserId(userId);
                return Ok(payments);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve payments" });
            }
        }

        // ===================== GET BY ORDER =====================
        [HttpGet("order/{orderId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult GetPaymentsByOrderId(long orderId)
        {
            try
            {
                var payments = _paymentService.GetPaymentsByOrderId(orderId);
                return Ok(payments);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve payments" });
            }
        }

        // ===================== GET BY ID =====================
        [HttpGet("{id}")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult GetPaymentById(long id)
        {
            try
            {
                var payment = _paymentService.GetPaymentById(id);
                if (payment == null)
                {
                    return NotFound(new { error = "Payment not found" });
                }

                return Ok(payment);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve payment" });
            }
        }
    }
}
