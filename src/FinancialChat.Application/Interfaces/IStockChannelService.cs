using FinancialChat.Application.DTOs;

namespace FinancialChat.Application.Interfaces;

public interface IStockChannelService
{
    Task PublishStockRequestAsync(StockRequest request);
    Task PublishStockResponseAsync(StockResponse response);
}
