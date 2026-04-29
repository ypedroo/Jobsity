using FinancialChat.Application.DTOs;
using FluentAssertions;
using Xunit;

namespace FinancialChat.Tests;

public class StockResponseTests
{
    [Fact]
    public void FormatMessage_WithSuccessfulResponse_ReturnsFormattedQuote()
    {
        // Arrange
        var response = new StockResponse
        {
            StockCode = "aapl.us",
            Price = 93.42m,
            IsSuccess = true
        };

        // Act
        var message = response.FormatMessage();

        // Assert
        message.Should().Be("AAPL.US quote is $93.42 per share");
    }

    [Fact]
    public void FormatMessage_WithFailedResponse_ReturnsErrorMessage()
    {
        // Arrange
        var response = new StockResponse
        {
            StockCode = "invalid",
            IsSuccess = false,
            ErrorMessage = "Stock not found"
        };

        // Act
        var message = response.FormatMessage();

        // Assert
        message.Should().Contain("Unable to retrieve quote for INVALID");
        message.Should().Contain("Stock not found");
    }

    [Fact]
    public void FormatMessage_WithNullPrice_ReturnsErrorMessage()
    {
        // Arrange
        var response = new StockResponse
        {
            StockCode = "test.us",
            Price = null,
            IsSuccess = false,
            ErrorMessage = "Price unavailable"
        };

        // Act
        var message = response.FormatMessage();

        // Assert
        message.Should().Contain("Unable to retrieve quote for TEST.US");
    }

    [Theory]
    [InlineData("aapl.us", 150.25, "AAPL.US quote is $150.25 per share")]
    [InlineData("googl.us", 2750.50, "GOOGL.US quote is $2750.50 per share")]
    [InlineData("msft.us", 0.01, "MSFT.US quote is $0.01 per share")]
    public void FormatMessage_WithVariousPrices_FormatsCorrectly(string stockCode, decimal price, string expected)
    {
        // Arrange
        var response = new StockResponse
        {
            StockCode = stockCode,
            Price = price,
            IsSuccess = true
        };

        // Act
        var message = response.FormatMessage();

        // Assert
        message.Should().Be(expected);
    }
}
