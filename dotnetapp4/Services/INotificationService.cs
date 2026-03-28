using CommonLibrary.Models;

namespace dotnetapp4.Services
{
    public interface INotificationService
    {
        Notification CreateNotification(Notification notification);
        List<Notification> GetNotificationsByUserId(long userId);
        List<Notification> GetUnreadNotifications(long userId);
        Notification MarkAsRead(long id);
    }
}
