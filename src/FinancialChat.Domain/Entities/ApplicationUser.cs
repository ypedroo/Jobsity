using Microsoft.AspNetCore.Identity;

namespace FinancialChat.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
