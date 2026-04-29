using FinancialChat.Application.Interfaces;
using FinancialChat.Domain.Entities;
using FinancialChat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinancialChat.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly ApplicationDbContext _context;

    public MessageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Message>> GetRecentMessagesAsync(int chatroomId, int count = 50)
    {
        return await _context.Messages
            .Where(m => m.ChatroomId == chatroomId)
            .OrderByDescending(m => m.Timestamp)
            .Take(count)
            .Include(m => m.User)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task<Message> AddMessageAsync(Message message)
    {
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<int> GetMessageCountAsync(int chatroomId)
    {
        return await _context.Messages
            .Where(m => m.ChatroomId == chatroomId)
            .CountAsync();
    }
}
