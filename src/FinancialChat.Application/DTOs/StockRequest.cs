namespace FinancialChat.Application.DTOs;

public class StockRequest
{
    public string StockCode { get; set; } = string.Empty;
    public int ChatroomId { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
}
