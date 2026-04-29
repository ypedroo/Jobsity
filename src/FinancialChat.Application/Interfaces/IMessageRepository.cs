using FinancialChat.Domain.Entities;

namespace FinancialChat.Application.Interfaces;

public interface IMessageRepository
{
    Task<IEnumerable<Message>> GetRecentMessagesAsync(int chatroomId, int count = 50);
    Task<Message> AddMessageAsync(Message message);
    Task<int> GetMessageCountAsync(int chatroomId);
}
