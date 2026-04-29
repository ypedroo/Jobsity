using FinancialChat.Application.Interfaces;
using FinancialChat.Domain.Entities;
using FinancialChat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinancialChat.Infrastructure.Repositories;

public class ChatroomRepository : IChatroomRepository
{
    private readonly ApplicationDbContext _context;

    public ChatroomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Chatroom>> GetAllChatroomsAsync()
    {
        return await _context.Chatrooms
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Chatroom?> GetChatroomByIdAsync(int id)
    {
        return await _context.Chatrooms
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Chatroom> CreateChatroomAsync(Chatroom chatroom)
    {
        _context.Chatrooms.Add(chatroom);
        await _context.SaveChangesAsync();
        return chatroom;
    }
}
