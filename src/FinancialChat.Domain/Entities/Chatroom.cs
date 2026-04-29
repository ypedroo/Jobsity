namespace FinancialChat.Domain.Entities;

public class Chatroom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
