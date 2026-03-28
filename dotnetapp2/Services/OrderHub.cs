using Microsoft.AspNetCore.SignalR;

namespace dotnetapp2.Services
{
    public class OrderHub : Hub
    {
        public async Task JoinOrderGroup(long userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"orders-{userId}");
        }

        public async Task LeaveOrderGroup(long userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"orders-{userId}");
        }

        public async Task JoinSellerOrderGroup(long sellerId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"orders-seller-{sellerId}");
        }

        public async Task LeaveSellerOrderGroup(long sellerId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"orders-seller-{sellerId}");
        }

        public async Task JoinCartGroup(long userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"cart-{userId}");
        }

        public async Task LeaveCartGroup(long userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"cart-{userId}");
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
