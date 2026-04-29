using FinancialChat.Application.DTOs;
using FinancialChat.Application.Interfaces;
using FinancialChat.Domain.Entities;
using FinancialChat.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace FinancialChat.Web.Services;

public class StockResponseBroadcastService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly StockChannelService _channelService;
    private readonly IHubContext<ChatHub> _hubContext;
    private readonly ILogger<StockResponseBroadcastService> _logger;

    public StockResponseBroadcastService(
        IServiceProvider serviceProvider,
        StockChannelService channelService,
        IHubContext<ChatHub> hubContext,
        ILogger<StockResponseBroadcastService> logger)
    {
        _serviceProvider = serviceProvider;
        _channelService = channelService;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Stock Response Broadcast Service started");

        await foreach (var response in _channelService.ResponseReader.ReadAllAsync(stoppingToken))
        {
            try
            {
                _logger.LogInformation("Broadcasting stock response for {StockCode} in chatroom {ChatroomId}",
                    response.StockCode, response.ChatroomId);

                using var scope = _serviceProvider.CreateScope();
                var messageRepository = scope.ServiceProvider.GetRequiredService<IMessageRepository>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                // Get or create bot user
                var botUser = await GetOrCreateBotUserAsync(userManager);

                // Save bot message to database
                var botMessage = new Message
                {
                    Content = response.FormatMessage(),
                    Timestamp = DateTime.UtcNow,
                    UserId = botUser.Id,
                    ChatroomId = response.ChatroomId,
                    IsFromBot = true
                };

                await messageRepository.AddMessageAsync(botMessage);

                // Broadcast to all clients in the chatroom
                await _hubContext.Clients.Group($"chatroom-{response.ChatroomId}")
                    .SendAsync("ReceiveMessage", new MessageDto
                    {
                        Id = botMessage.Id,
                        Content = botMessage.Content,
                        Timestamp = botMessage.Timestamp,
                        Username = "StockBot",
                        IsFromBot = true,
                        ChatroomId = response.ChatroomId
                    }, cancellationToken: stoppingToken);

                _logger.LogInformation("Stock response broadcasted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error broadcasting stock response for {StockCode}", response.StockCode);
            }
        }

        _logger.LogInformation("Stock Response Broadcast Service stopped");
    }

    private async Task<ApplicationUser> GetOrCreateBotUserAsync(UserManager<ApplicationUser> userManager)
    {
        const string botUsername = "StockBot";
        const string botEmail = "stockbot@financialchat.local";

        var botUser = await userManager.FindByNameAsync(botUsername);

        if (botUser == null)
        {
            botUser = new ApplicationUser
            {
                UserName = botUsername,
                Email = botEmail,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(botUser);

            if (result.Succeeded)
            {
                _logger.LogInformation("Bot user created: {BotUsername}", botUsername);
            }
            else
            {
                _logger.LogError("Failed to create bot user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                throw new InvalidOperationException("Failed to create bot user");
            }
        }

        return botUser;
    }
}
