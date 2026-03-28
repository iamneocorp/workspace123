using CommonLibrary.Models;
using dotnetapp4.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnetapp4.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // ===================== CREATE NOTIFICATION =====================
        [HttpPost("create")]
        public IActionResult CreateNotification([FromBody] Notification notification)
        {
            try
            {
                var created = _notificationService.CreateNotification(notification);
                return StatusCode(201, created);
            }
            catch
            {
                return BadRequest(new { error = "Failed to create notification" });
            }
        }

        // ===================== GET BY USER =====================
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult GetNotificationsByUserId(long userId)
        {
            try
            {
                var notifications = _notificationService.GetNotificationsByUserId(userId);
                return Ok(notifications);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve notifications" });
            }
        }

        // ===================== GET UNREAD =====================
        [HttpGet("user/{userId}/unread")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult GetUnreadNotifications(long userId)
        {
            try
            {
                var notifications = _notificationService.GetUnreadNotifications(userId);
                return Ok(notifications);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to retrieve notifications" });
            }
        }

        // ===================== MARK AS READ =====================
        [HttpPut("{id}/read")]
        [Authorize(Roles = "CUSTOMER,ADMIN,SELLER")]
        public IActionResult MarkAsRead(long id)
        {
            try
            {
                var notification = _notificationService.MarkAsRead(id);
                return Ok(notification);
            }
            catch
            {
                return StatusCode(500, new { error = "Failed to mark notification as read" });
            }
        }
    }
}
