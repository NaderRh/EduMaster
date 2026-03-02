using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace EduMaster.App.SignalR
{
    [Authorize]
    public class NotificationHup:Hub
    {
        public override Task OnConnectedAsync()
        {
            var userId=Context.UserIdentifier;
            Groups.AddToGroupAsync(Context.ConnectionId, userId);
            return base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        { 
            var userId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
            
            } await base.OnDisconnectedAsync(exception); 
        }
    }
}
