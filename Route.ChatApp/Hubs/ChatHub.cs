using Microsoft.AspNetCore.SignalR;
using Route.ChatApp.Contexts;
using Route.ChatApp.Models;
namespace Route.ChatApp.wwwroot.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(ApplicationDbContext context, ILogger<ChatHub> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task Send(string username, string message)
        {
            await Clients.Others.SendAsync("ReceiveMessage", username, message);

            _context.Messages.Add(new Models.Message
            {
                Username = username,
                Text = message
            });

            await _context.SaveChangesAsync();
        }

        public async Task JoinGroup(string groupName, string username)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.OthersInGroup(groupName)
                        .SendAsync("NewMemberJoin", username, groupName);

            _logger.LogInformation("{Username} joined group {GroupName}", username, groupName);
        }

        public async Task SendToGroup(string groupName, string sender, string message)
        {
            await Clients.OthersInGroup(groupName)
                         .SendAsync("ReciveMessageFromGroup", sender, message);

            _context.Messages.Add(new Message
            {
                Username = sender,
                Text = message
            });

            await _context.SaveChangesAsync();

            _logger.LogInformation("{Sender} send message to group {GroupName}: {Message}", sender, groupName, message);
        }
    }
}
