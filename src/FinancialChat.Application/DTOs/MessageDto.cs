namespace FinancialChat.Application.DTOs;

public class MessageDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Username { get; set; } = string.Empty;
    public bool IsFromBot { get; set; }
    public int ChatroomId { get; set; }
}
