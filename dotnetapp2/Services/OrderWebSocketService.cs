using CommonLibrary.Models;
using Microsoft.AspNetCore.SignalR;

namespace dotnetapp2.Services
{
    public class OrderWebSocketService : IOrderWebSocketService
    {
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderWebSocketService(IHubContext<OrderHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // ====================== CUSTOMER ======================

        public async Task SendOrderUpdate(long userId, Order order)
        {
            await _hubContext.Clients
                .Group($"orders-{userId}")
                .SendAsync("OrderUpdate", order);
        }

        public async Task SendOrderStatusUpdate(long userId, long orderId, OrderStatus status)
        {
            var message = new OrderUpdateMessage
            {
                OrderId = orderId,
                Status = status.ToString(),
                UserId = userId
            };

            await _hubContext.Clients
                .Group($"orders-{userId}")
                .SendAsync("OrderStatusUpdate", message);
        }

        public async Task SendOrderUpdateToCustomer(long userId, Order order)
        {
            var message = new OrderUpdateMessage
            {
                OrderId = order.Id,
                Status = order.Status.ToString(),
                UserId = userId,
                TotalAmount = order.TotalAmount
            };

            await _hubContext.Clients
                .Group($"orders-{userId}")
                .SendAsync("OrderUpdate", message);
        }

        // ====================== SELLER ======================

        public async Task SendNewOrderNotificationToSeller(long sellerId, Order order)
        {
            var notification = new NewOrderNotification
            {
                OrderId = order.Id,
                OrderStatus = order.Status.ToString(),
                TotalAmount = order.TotalAmount,
                CustomerId = order.UserId,
                CreatedAt = order.CreatedAt.ToString("O")
            };

            await _hubContext.Clients
                .Group($"orders-seller-{sellerId}")
                .SendAsync("NewOrder", notification);
        }

        public async Task SendOrderStatusUpdateToSeller(long sellerId, long orderId, OrderStatus status)
        {
            var message = new OrderUpdateMessage
            {
                OrderId = orderId,
                Status = status.ToString()
            };

            await _hubContext.Clients
                .Group($"orders-seller-{sellerId}")
                .SendAsync("OrderStatusUpdate", message);
        }

        // ====================== CART ======================

        public async Task SendCartUpdate(long userId, object cartData)
        {
            await _hubContext.Clients
                .Group($"cart-{userId}")
                .SendAsync("CartUpdate", cartData);
        }
    }

    // ====================== MESSAGE DTOs ======================

    public class OrderUpdateMessage
    {
        public long OrderId { get; set; }
        public string Status { get; set; }
        public long UserId { get; set; }
        public decimal? TotalAmount { get; set; }
    }

    public class NewOrderNotification
    {
        public long OrderId { get; set; }
        public string OrderStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public long CustomerId { get; set; }
        public string CreatedAt { get; set; }
        public string Message { get; set; } = "New order received!";
    }
}
