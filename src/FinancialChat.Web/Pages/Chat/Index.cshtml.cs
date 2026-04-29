using FinancialChat.Application.DTOs;
using FinancialChat.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinancialChat.Web.Pages.Chat;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IMessageRepository _messageRepository;
    private readonly IChatroomRepository _chatroomRepository;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        IMessageRepository messageRepository,
        IChatroomRepository chatroomRepository,
        ILogger<IndexModel> logger)
    {
        _messageRepository = messageRepository;
        _chatroomRepository = chatroomRepository;
        _logger = logger;
    }

    public List<MessageDto> RecentMessages { get; set; } = new();
    public int CurrentChatroomId { get; set; } = 1; // Default to first chatroom

    public async Task OnGetAsync(int chatroomId = 1)
    {
        CurrentChatroomId = chatroomId;

        try
        {
            var messages = await _messageRepository.GetRecentMessagesAsync(chatroomId, 50);

            RecentMessages = messages.Select(m => new MessageDto
            {
                Id = m.Id,
                Content = m.Content,
                Timestamp = m.Timestamp,
                Username = m.User?.UserName ?? "Unknown",
                IsFromBot = m.IsFromBot,
                ChatroomId = m.ChatroomId
            }).ToList();

            _logger.LogInformation("Loaded {Count} messages for chatroom {ChatroomId}",
                RecentMessages.Count, chatroomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading messages for chatroom {ChatroomId}", chatroomId);
        }
    }
}
