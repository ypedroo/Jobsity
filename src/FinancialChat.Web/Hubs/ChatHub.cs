using FinancialChat.Application.DTOs;
using FinancialChat.Application.Interfaces;
using FinancialChat.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;

namespace FinancialChat.Infrastructure.Services;

[Authorize]
public partial class ChatHub : Hub
{
    private readonly IMessageRepository _messageRepository;
    private readonly IChatroomRepository _chatroomRepository;
    private readonly IStockChannelService _stockChannelService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ChatHub> _logger;

    [GeneratedRegex(@"^/stock=(.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex StockCommandRegex();

    public ChatHub(
        IMessageRepository messageRepository,
        IChatroomRepository chatroomRepository,
        IStockChannelService stockChannelService,
        UserManager<ApplicationUser> userManager,
        ILogger<ChatHub> logger)
    {
        _messageRepository = messageRepository;
        _chatroomRepository = chatroomRepository;
        _stockChannelService = stockChannelService;
        _userManager = userManager;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var chatroomId = Context.GetHttpContext()?.Request.Query["chatroomId"].ToString();

        if (!string.IsNullOrEmpty(chatroomId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"chatroom-{chatroomId}");
            _logger.LogInformation("User {ConnectionId} joined chatroom {ChatroomId}",
                Context.ConnectionId, chatroomId);
        }

        await base.OnConnectedAsync();
    }

    public async Task SendMessage(string message, int chatroomId)
    {
        try
        {
            var user = await _userManager.GetUserAsync(Context.User!);
            if (user == null)
            {
                _logger.LogWarning("User not found for connection {ConnectionId}", Context.ConnectionId);
                return;
            }

            var trimmedMessage = message.Trim();

            // Check if this is a stock command
            var match = StockCommandRegex().Match(trimmedMessage);
            if (match.Success)
            {
                var stockCode = match.Groups[1].Value.Trim();
                _logger.LogInformation("Stock command received: {StockCode} from user {Username}",
                    stockCode, user.UserName);

                // Publish stock request to channel (don't save as message)
                await _stockChannelService.PublishStockRequestAsync(new StockRequest
                {
                    StockCode = stockCode,
                    ChatroomId = chatroomId,
                    RequestedBy = user.UserName ?? "Unknown"
                });

                return;
            }

            // Regular message - save to database
            var newMessage = new Message
            {
                Content = trimmedMessage,
                Timestamp = DateTime.UtcNow,
                UserId = user.Id,
                ChatroomId = chatroomId,
                IsFromBot = false
            };

            await _messageRepository.AddMessageAsync(newMessage);

            // Broadcast message to all clients in the chatroom
            await Clients.Group($"chatroom-{chatroomId}").SendAsync("ReceiveMessage", new MessageDto
            {
                Id = newMessage.Id,
                Content = newMessage.Content,
                Timestamp = newMessage.Timestamp,
                Username = user.UserName ?? "Unknown",
                IsFromBot = false,
                ChatroomId = chatroomId
            });

            _logger.LogInformation("Message sent by {Username} in chatroom {ChatroomId}",
                user.UserName, chatroomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message");
            await Clients.Caller.SendAsync("Error", "Failed to send message");
        }
    }
}
