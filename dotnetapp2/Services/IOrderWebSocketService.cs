using CommonLibrary.Models;

namespace dotnetapp2.Services
{
    public interface IOrderWebSocketService
    {
        Task SendOrderUpdate(long userId, Order order);
        Task SendOrderStatusUpdate(long userId, long orderId, OrderStatus status);
        Task SendOrderUpdateToCustomer(long userId, Order order);
        Task SendNewOrderNotificationToSeller(long sellerId, Order order);
        Task SendOrderStatusUpdateToSeller(long sellerId, long orderId, OrderStatus status);
        Task SendCartUpdate(long userId, object cartData);
    }
}
