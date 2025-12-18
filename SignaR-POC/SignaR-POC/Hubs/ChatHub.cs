using Microsoft.AspNetCore.SignalR;

namespace SignaR_POC.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string message)
        {
            // Send message to ALL connected users
            await Clients.All.SendAsync("ReceiveMessage", message);
        }

        public async Task SendMessageToUser(string userId, string message)
        {
            // Send a private message to a specific user by their UserIdentifier
            await Clients.User(userId).SendAsync("ReceiveMessage", message);
        }
    }
}
