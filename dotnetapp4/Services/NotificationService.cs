using CommonLibrary.Models;
using dotnetapp4.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace dotnetapp4.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(
            INotificationRepository notificationRepository,
            IHubContext<NotificationHub> hubContext)
        {
            _notificationRepository = notificationRepository;
            _hubContext = hubContext;
        }

        // ===================== CREATE =====================
        public Notification CreateNotification(Notification notification)
        {
            notification.CreatedAt = DateTime.UtcNow;

            var saved = _notificationRepository.Save(notification);

            // Real-time push (WebSocket)
            _hubContext.Clients
                .Group($"notifications-{notification.UserId}")
                .SendAsync("NotificationReceived", saved);

            return saved;
        }

        // ===================== GET BY USER =====================
        public List<Notification> GetNotificationsByUserId(long userId)
        {
            return _notificationRepository.FindByUserId(userId);
        }

        // ===================== GET UNREAD =====================
        public List<Notification> GetUnreadNotifications(long userId)
        {
            return _notificationRepository.FindByUserIdAndIsReadFalse(userId);
        }

        // ===================== MARK AS READ =====================
        public Notification MarkAsRead(long id)
        {
            var notification = _notificationRepository.FindById(id)
                ?? throw new Exception("Notification not found");

            notification.IsRead = true;
            return _notificationRepository.Save(notification);
        }
    }
}
