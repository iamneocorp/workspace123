using dotnetapp2.DTOs;
using CommonLibrary.Models;

namespace dotnetapp2.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrder(Order order, List<OrderItemRequest> items, string token);
        Order CreateOrder(Order order, List<OrderItemRequest> items);
        Order CreateOrder(Order order);
        Order GetOrderById(long id);
        List<OrderItem> GetOrderItems(long orderId);
        List<Order> GetAllOrders();
        List<Order> GetOrdersByUserId(long userId);
        Task<List<Order>> GetOrdersBySellerId(long sellerId);

        Task<Order> UpdateOrderStatus(long id, OrderStatus status);
    }
}
