using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public interface IOrderItemRepository
    {
        OrderItem FindById(long id);
        List<OrderItem> FindByOrderId(long orderId);
        OrderItem Save(OrderItem orderItem);
        void Delete(OrderItem orderItem);
    }
}
