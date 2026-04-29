using FinancialChat.Application.DTOs;

namespace FinancialChat.Application.Interfaces;

public interface IStockQuoteService
{
    Task<StockResponse> GetStockQuoteAsync(string stockCode);
}
