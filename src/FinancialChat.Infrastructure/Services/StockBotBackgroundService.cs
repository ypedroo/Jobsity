using FinancialChat.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinancialChat.Infrastructure.Services;

public class StockBotBackgroundService : BackgroundService
{
    private readonly StockChannelService _channelService;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<StockBotBackgroundService> _logger;

    public StockBotBackgroundService(
        StockChannelService channelService,
        IServiceProvider serviceProvider,
        ILogger<StockBotBackgroundService> logger)
    {
        _channelService = channelService;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Stock Bot Background Service started");

        await foreach (var request in _channelService.RequestReader.ReadAllAsync(stoppingToken))
        {
            try
            {
                _logger.LogInformation("Processing stock request for {StockCode}", request.StockCode);

                using var scope = _serviceProvider.CreateScope();
                var stockQuoteService = scope.ServiceProvider.GetRequiredService<IStockQuoteService>();

                var stockResponse = await stockQuoteService.GetStockQuoteAsync(request.StockCode);
                stockResponse.ChatroomId = request.ChatroomId;

                await _channelService.PublishStockResponseAsync(stockResponse);

                _logger.LogInformation("Stock response published for {StockCode}: {Success}",
                    request.StockCode, stockResponse.IsSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing stock request for {StockCode}", request.StockCode);

                // Publish error response
                await _channelService.PublishStockResponseAsync(new()
                {
                    StockCode = request.StockCode,
                    ChatroomId = request.ChatroomId,
                    IsSuccess = false,
                    ErrorMessage = "An error occurred while processing your request"
                });
            }
        }

        _logger.LogInformation("Stock Bot Background Service stopped");
    }
}
