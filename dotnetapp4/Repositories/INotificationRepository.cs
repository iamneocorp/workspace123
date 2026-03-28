using CommonLibrary.Models;

namespace dotnetapp4.Repositories
{
    public interface INotificationRepository
    {
        Notification FindById(long id);
        List<Notification> FindByUserId(long userId);
        List<Notification> FindByUserIdAndIsReadFalse(long userId);
        Notification Save(Notification notification);
        void Delete(Notification notification);
    }
}
