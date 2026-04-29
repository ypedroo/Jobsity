using FinancialChat.Application.DTOs;
using FinancialChat.Application.Interfaces;
using FinancialChat.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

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
    public List<Chatroom> Chatrooms { get; set; } = new();
    public int CurrentChatroomId { get; set; } = 1;
    public string CurrentChatroomName { get; set; } = "General";

    [BindProperty]
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string? NewChatroomName { get; set; }

    public async Task<IActionResult> OnGetAsync(int chatroomId = 1)
    {
        await LoadChatroomsAsync();

        CurrentChatroomId = chatroomId;

        // Verify chatroom exists
        var chatroom = Chatrooms.FirstOrDefault(c => c.Id == chatroomId);
        if (chatroom == null && Chatrooms.Any())
        {
            // Default to first chatroom if specified one doesn't exist
            chatroomId = Chatrooms.First().Id;
            CurrentChatroomId = chatroomId;
            chatroom = Chatrooms.First();
        }

        CurrentChatroomName = chatroom?.Name ?? "General";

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

        return Page();
    }

    public async Task<IActionResult> OnPostCreateChatroomAsync()
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(NewChatroomName))
        {
            await LoadChatroomsAsync();
            return Page();
        }

        try
        {
            var newChatroom = new Chatroom
            {
                Name = NewChatroomName.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            var created = await _chatroomRepository.CreateChatroomAsync(newChatroom);
            _logger.LogInformation("Created new chatroom: {ChatroomName}", created.Name);

            return RedirectToPage("/Chat/Index", new { chatroomId = created.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating chatroom");
            ModelState.AddModelError(string.Empty, "Failed to create chatroom");
            await LoadChatroomsAsync();
            return Page();
        }
    }

    private async Task LoadChatroomsAsync()
    {
        Chatrooms = (await _chatroomRepository.GetAllChatroomsAsync()).ToList();
    }
}
