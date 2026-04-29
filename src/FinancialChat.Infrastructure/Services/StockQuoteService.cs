using FinancialChat.Application.DTOs;
using FinancialChat.Application.Interfaces;
using System.Globalization;

namespace FinancialChat.Infrastructure.Services;

public class StockQuoteService : IStockQuoteService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private const string StooqApiUrl = "https://stooq.com/q/l/?s={0}&f=sd2t2ohlcv&h&e=csv";

    public StockQuoteService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<StockResponse> GetStockQuoteAsync(string stockCode)
    {
        try
        {
            var url = string.Format(StooqApiUrl, stockCode);
            var httpClient = _httpClientFactory.CreateClient();

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var csvContent = await response.Content.ReadAsStringAsync();
            var stockResponse = ParseCsvResponse(csvContent, stockCode);

            return stockResponse;
        }
        catch (Exception ex)
        {
            return new StockResponse
            {
                StockCode = stockCode,
                IsSuccess = false,
                ErrorMessage = $"Error fetching stock quote: {ex.Message}"
            };
        }
    }

    private StockResponse ParseCsvResponse(string csvContent, string stockCode)
    {
        try
        {
            var lines = csvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length < 2)
            {
                return new StockResponse
                {
                    StockCode = stockCode,
                    IsSuccess = false,
                    ErrorMessage = "Invalid CSV format"
                };
            }

            // CSV format: Symbol,Date,Time,Open,High,Low,Close,Volume
            var dataLine = lines[1];
            var fields = dataLine.Split(',');

            if (fields.Length < 7)
            {
                return new StockResponse
                {
                    StockCode = stockCode,
                    IsSuccess = false,
                    ErrorMessage = "Incomplete data received"
                };
            }

            // Close price is at index 6
            var closePriceStr = fields[6].Trim();

            if (string.IsNullOrEmpty(closePriceStr) || closePriceStr == "N/D")
            {
                return new StockResponse
                {
                    StockCode = stockCode,
                    IsSuccess = false,
                    ErrorMessage = "Stock quote not available"
                };
            }

            if (decimal.TryParse(closePriceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var closePrice))
            {
                return new StockResponse
                {
                    StockCode = stockCode,
                    Price = closePrice,
                    IsSuccess = true
                };
            }

            return new StockResponse
            {
                StockCode = stockCode,
                IsSuccess = false,
                ErrorMessage = "Unable to parse stock price"
            };
        }
        catch (Exception ex)
        {
            return new StockResponse
            {
                StockCode = stockCode,
                IsSuccess = false,
                ErrorMessage = $"Error parsing CSV: {ex.Message}"
            };
        }
    }
}
