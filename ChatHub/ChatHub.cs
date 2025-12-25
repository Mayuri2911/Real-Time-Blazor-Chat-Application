using Microsoft.AspNetCore.SignalR;

namespace HubServer.ChatHub
{
    public class ChatHub:Hub
    {
        public override Task OnConnectedAsync()
        {
            Console.WriteLine("Connection client" + Context.ConnectionId);
            return base.OnConnectedAsync();   
        }
    }
}
