using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public interface IOrderRepository
    {
        Order FindById(long id);
        List<Order> FindAll();
        List<Order> FindByUserId(long userId);
        Order Save(Order order);
        void Delete(Order order);
    }
}
