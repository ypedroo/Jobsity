namespace FinancialChat.Domain.Entities;

public class Message
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool IsFromBot { get; set; }

    // Foreign keys
    public string UserId { get; set; } = string.Empty;
    public int ChatroomId { get; set; }

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public Chatroom Chatroom { get; set; } = null!;
}
