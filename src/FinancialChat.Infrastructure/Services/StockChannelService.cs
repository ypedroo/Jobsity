using FinancialChat.Application.DTOs;
using FinancialChat.Application.Interfaces;
using System.Threading.Channels;

namespace FinancialChat.Infrastructure.Services;

public class StockChannelService : IStockChannelService
{
    private readonly Channel<StockRequest> _requestChannel;
    private readonly Channel<StockResponse> _responseChannel;

    public StockChannelService()
    {
        _requestChannel = Channel.CreateUnbounded<StockRequest>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

        _responseChannel = Channel.CreateUnbounded<StockResponse>(new UnboundedChannelOptions
        {
            SingleReader = false,
            SingleWriter = true
        });
    }

    public ChannelReader<StockRequest> RequestReader => _requestChannel.Reader;
    public ChannelReader<StockResponse> ResponseReader => _responseChannel.Reader;

    public async Task PublishStockRequestAsync(StockRequest request)
    {
        await _requestChannel.Writer.WriteAsync(request);
    }

    public async Task PublishStockResponseAsync(StockResponse response)
    {
        await _responseChannel.Writer.WriteAsync(response);
    }
}
