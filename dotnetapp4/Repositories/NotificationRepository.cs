using dotnetapp4.Data;
using CommonLibrary.Models;

namespace dotnetapp4.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public Notification FindById(long id)
        {
            return _context.Notifications.Find(id);
        }

        public List<Notification> FindByUserId(long userId)
        {
            return _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public List<Notification> FindByUserIdAndIsReadFalse(long userId)
        {
            return _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public Notification Save(Notification notification)
        {
            if (notification.Id == 0)
            {
                _context.Notifications.Add(notification);
            }
            else
            {
                _context.Notifications.Update(notification);
            }
            _context.SaveChanges();
            return notification;
        }

        public void Delete(Notification notification)
        {
            _context.Notifications.Remove(notification);
            _context.SaveChanges();
        }
    }
}
