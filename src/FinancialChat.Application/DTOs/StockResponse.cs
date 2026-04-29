namespace FinancialChat.Application.DTOs;

public class StockResponse
{
    public string StockCode { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public int ChatroomId { get; set; }
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    public string FormatMessage()
    {
        if (!IsSuccess || Price == null)
        {
            return $"Unable to retrieve quote for {StockCode.ToUpper()}. {ErrorMessage}";
        }

        return $"{StockCode.ToUpper()} quote is ${Price:F2} per share";
    }
}
