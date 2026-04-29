using FinancialChat.Domain.Entities;
using FinancialChat.Infrastructure.Data;
using FinancialChat.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinancialChat.Tests;

public class MessageRepositoryTests
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetRecentMessagesAsync_ReturnsLast50Messages_OrderedByTimestamp()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var repository = new MessageRepository(context);

        var user = new ApplicationUser { Id = "user1", UserName = "testuser", CreatedAt = DateTime.UtcNow };
        var chatroom = new Chatroom { Id = 1, Name = "Test", CreatedAt = DateTime.UtcNow };

        context.Users.Add(user);
        context.Chatrooms.Add(chatroom);
        await context.SaveChangesAsync();

        // Add 60 messages
        for (int i = 0; i < 60; i++)
        {
            context.Messages.Add(new Message
            {
                Content = $"Message {i}",
                Timestamp = DateTime.UtcNow.AddMinutes(i),
                UserId = user.Id,
                ChatroomId = chatroom.Id,
                IsFromBot = false
            });
        }
        await context.SaveChangesAsync();

        // Act
        var messages = await repository.GetRecentMessagesAsync(chatroom.Id, 50);
        var messageList = messages.ToList();

        // Assert
        messageList.Should().HaveCount(50);
        messageList.Should().BeInAscendingOrder(m => m.Timestamp);
        messageList.First().Content.Should().Be("Message 10"); // Should skip first 10 (oldest)
        messageList.Last().Content.Should().Be("Message 59");
    }

    [Fact]
    public async Task AddMessageAsync_SavesMessageToDatabase()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var repository = new MessageRepository(context);

        var user = new ApplicationUser { Id = "user1", UserName = "testuser", CreatedAt = DateTime.UtcNow };
        var chatroom = new Chatroom { Id = 1, Name = "Test", CreatedAt = DateTime.UtcNow };

        context.Users.Add(user);
        context.Chatrooms.Add(chatroom);
        await context.SaveChangesAsync();

        var message = new Message
        {
            Content = "Test message",
            Timestamp = DateTime.UtcNow,
            UserId = user.Id,
            ChatroomId = chatroom.Id,
            IsFromBot = false
        };

        // Act
        var result = await repository.AddMessageAsync(message);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        var savedMessage = await context.Messages.FindAsync(result.Id);
        savedMessage.Should().NotBeNull();
        savedMessage!.Content.Should().Be("Test message");
    }

    [Fact]
    public async Task GetMessageCountAsync_ReturnsCorrectCount()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var repository = new MessageRepository(context);

        var user = new ApplicationUser { Id = "user1", UserName = "testuser", CreatedAt = DateTime.UtcNow };
        var chatroom1 = new Chatroom { Id = 1, Name = "Test1", CreatedAt = DateTime.UtcNow };
        var chatroom2 = new Chatroom { Id = 2, Name = "Test2", CreatedAt = DateTime.UtcNow };

        context.Users.Add(user);
        context.Chatrooms.AddRange(chatroom1, chatroom2);
        await context.SaveChangesAsync();

        // Add messages to different chatrooms
        for (int i = 0; i < 10; i++)
        {
            context.Messages.Add(new Message
            {
                Content = $"Message {i}",
                Timestamp = DateTime.UtcNow,
                UserId = user.Id,
                ChatroomId = chatroom1.Id,
                IsFromBot = false
            });
        }

        for (int i = 0; i < 5; i++)
        {
            context.Messages.Add(new Message
            {
                Content = $"Message {i}",
                Timestamp = DateTime.UtcNow,
                UserId = user.Id,
                ChatroomId = chatroom2.Id,
                IsFromBot = false
            });
        }

        await context.SaveChangesAsync();

        // Act
        var count1 = await repository.GetMessageCountAsync(chatroom1.Id);
        var count2 = await repository.GetMessageCountAsync(chatroom2.Id);

        // Assert
        count1.Should().Be(10);
        count2.Should().Be(5);
    }
}
