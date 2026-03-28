using Microsoft.AspNetCore.SignalR;

namespace dotnetapp4.Services
{
    public class NotificationHub : Hub
    {
        public async Task JoinNotificationGroup(long userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"notifications-{userId}");
        }

        public async Task LeaveNotificationGroup(long userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"notifications-{userId}");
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
