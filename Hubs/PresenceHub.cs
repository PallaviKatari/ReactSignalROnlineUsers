using ReactSignalR.Models;
using Microsoft.AspNetCore.SignalR;

namespace ReactSignalR.Hubs
{
    public class PresenceHub :Hub
    {
        private static readonly List<OnlineUser> OnlineUsers = new();

        public async Task RegisterUser(string userName)
        {
            var existing = OnlineUsers
                .FirstOrDefault(x =>
                    x.ConnectionId == Context.ConnectionId);

            if (existing == null)
            {
                OnlineUsers.Add(new OnlineUser
                {
                    ConnectionId = Context.ConnectionId,
                    UserName = userName
                });
            }

            await Clients.All.SendAsync(
                "UsersUpdated",
                OnlineUsers.Select(x => x.UserName).ToList()
            );
        }

        public override async Task OnDisconnectedAsync(
            Exception exception)
        {
            var user = OnlineUsers
                .FirstOrDefault(x =>
                    x.ConnectionId == Context.ConnectionId);

            if (user != null)
            {
                OnlineUsers.Remove(user);
            }

            await Clients.All.SendAsync(
                "UsersUpdated",
                OnlineUsers.Select(x => x.UserName).ToList()
            );

            await base.OnDisconnectedAsync(exception);
        }
    }
}
