using Microsoft.AspNetCore.SignalR;

namespace HailouAICore.Hubs
{
    public class ChatHub : Hub
    {
        //public async Task JoinGame(string gameId)
        //{
        //    await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
        //    await Clients.Group(gameId).SendAsync("PlayerJoined", Context.ConnectionId);
        //}

        //public async Task LeaveGame(string gameId)
        //{
        //    await Groups.RemoveFromGroupAsync(Context.ConnectionId, gameId);
        //    await Clients.Group(gameId).SendAsync("PlayerLeft", Context.ConnectionId);
        //}

        //public async Task SendMessageToGroup(string gameId, string message)
        //{
        //    await Clients.Group(gameId).SendAsync("ReceiveMessage", message);
        //}

        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
