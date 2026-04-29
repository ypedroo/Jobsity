using FinancialChat.Domain.Entities;

namespace FinancialChat.Application.Interfaces;

public interface IChatroomRepository
{
    Task<IEnumerable<Chatroom>> GetAllChatroomsAsync();
    Task<Chatroom?> GetChatroomByIdAsync(int id);
    Task<Chatroom> CreateChatroomAsync(Chatroom chatroom);
}
