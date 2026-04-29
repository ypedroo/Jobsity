# Financial Chat Application

A real-time browser-based chat application built with .NET 10 that allows users to communicate and get stock quotes using commands.

## Features

### Mandatory Features ✅
- ✅ User authentication and registration with ASP.NET Core Identity
- ✅ Real-time chatroom communication using SignalR
- ✅ Stock quote command `/stock=STOCK_CODE`
- ✅ Decoupled stock bot service using System.Threading.Channels
- ✅ Integration with stooq.com API for stock data
- ✅ CSV parsing for stock quotes
- ✅ Messages ordered by timestamp (last 50 messages displayed)
- ✅ Unit tests for core functionality

### Bonus Features ✅
- ✅ **Multiple chatrooms** with UI for creating and switching between rooms
- ✅ **ASP.NET Core Identity** for user authentication
- ✅ **Error handling** for invalid stock codes and bot exceptions

## Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
FinancialChat/
├── src/
│   ├── FinancialChat.Domain/           # Core entities (User, Message, Chatroom)
│   ├── FinancialChat.Application/      # Interfaces, DTOs, business logic contracts
│   ├── FinancialChat.Infrastructure/   # EF Core, SQLite, External APIs, Services
│   └── FinancialChat.Web/              # Razor Pages, SignalR Hubs, UI
└── tests/
    └── FinancialChat.Tests/            # Unit tests (xUnit)
```

### Technology Stack

- **.NET 10** (latest)
- **ASP.NET Core Razor Pages** for UI
- **SignalR** for real-time WebSocket communication
- **ASP.NET Core Identity** for authentication
- **Entity Framework Core 10** with SQLite for data persistence
- **System.Threading.Channels** for decoupled bot communication (replaces RabbitMQ)
- **xUnit**, **FluentAssertions**, **Moq** for testing

### Key Design Decisions

1. **Channels over RabbitMQ**: Used System.Threading.Channels for simpler deployment without external dependencies
2. **Clean Architecture**: Ensures testability, maintainability, and separation of concerns
3. **Background Services**: Two hosted services:
   - `StockBotBackgroundService`: Processes stock requests from channel
   - `StockResponseBroadcastService`: Broadcasts stock responses to SignalR clients
4. **Minimal Frontend**: Simple, functional Razor Pages with Bootstrap 5 styling

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A modern web browser (Chrome, Firefox, Edge, Safari)

## Getting Started

### 1. Clone the Repository

```bash
cd jobsity-test
```

### 2. Build the Solution

```bash
dotnet build FinancialChat.sln
```

### 3. Run the Application

```bash
cd src/FinancialChat.Web
dotnet run
```

The application will start on `http://localhost:5026` (or a similar port shown in the console).

### 4. First Time Setup

The database will be automatically created and seeded with:
- A default "General" chatroom
- Identity tables for user management

## Usage

### 1. Register a New User

- Navigate to `http://localhost:5026`
- Click "Register here"
- Fill in username, email, and password (minimum 6 characters)
- Submit the form

### 2. Login

- If not already logged in, use the Login page
- Enter your username and password

### 3. Chat

- After login, you'll be redirected to the chat page
- Type messages in the input box and press Enter or click "Send"
- Messages appear in real-time for all connected users

### 4. Get Stock Quotes

To retrieve a stock quote, use the command format:

```
/stock=STOCK_CODE
```

**Examples:**
- `/stock=aapl.us` - Get Apple stock quote
- `/stock=googl.us` - Get Google stock quote
- `/stock=msft.us` - Get Microsoft stock quote

The bot will respond with:
```
AAPL.US quote is $93.42 per share
```

**Note:** Stock commands are NOT saved to the database. The bot message IS saved.

### 5. Multiple Chatrooms

The application supports multiple chatrooms:

**View Chatrooms:**
- The left sidebar shows all available chatrooms
- The currently active chatroom is highlighted
- Click any chatroom name to switch to it

**Create New Chatroom:**
- Click the "Create Room" button in the sidebar
- Enter a chatroom name (3-50 characters)
- Click "Create" to create the new chatroom
- You'll be automatically redirected to the new room

**Features:**
- Each chatroom maintains its own message history
- Stock bot commands work in all chatrooms
- Messages are isolated per chatroom
- Last 50 messages displayed per chatroom

## Deployment

For production deployment, see [DEPLOYMENT.md](DEPLOYMENT.md) for detailed instructions on publishing for different platforms.

## Testing

### Run Unit Tests

```bash
dotnet test FinancialChat.sln
```

The test suite includes:
- Stock response formatting tests
- Message repository tests with in-memory database
- CSV parsing validation

All tests use xUnit, FluentAssertions, and EF Core InMemory provider.

## Project Structure Details

### Domain Layer (`FinancialChat.Domain`)
- **Entities**: `ApplicationUser`, `Message`, `Chatroom`
- No external dependencies (pure domain logic)

### Application Layer (`FinancialChat.Application`)
- **DTOs**: `MessageDto`, `StockRequest`, `StockResponse`
- **Interfaces**: Repository and service contracts
- Depends only on Domain layer

### Infrastructure Layer (`FinancialChat.Infrastructure`)
- **Data**: `ApplicationDbContext` with EF Core and SQLite
- **Repositories**: `MessageRepository`, `ChatroomRepository`
- **Services**:
  - `StockQuoteService` - Calls stooq.com API and parses CSV
  - `StockChannelService` - Manages request/response channels
  - `StockBotBackgroundService` - Processes stock requests in background
- Depends on Domain and Application layers

### Web Layer (`FinancialChat.Web`)
- **Pages**: Login, Register, Chat (Razor Pages)
- **Hubs**: `ChatHub` (SignalR) for real-time messaging
- **Services**: `StockResponseBroadcastService` - Broadcasts bot responses to clients
- Depends on all layers

## How It Works

### Message Flow

1. **Regular Message**:
   - User types message → SignalR Hub → Saved to DB → Broadcasted to all clients

2. **Stock Command**:
   - User types `/stock=aapl.us` → SignalR Hub detects command
   - Hub publishes `StockRequest` to Channel (NOT saved to DB)
   - `StockBotBackgroundService` reads from channel
   - Bot calls stooq.com API, parses CSV, creates `StockResponse`
   - Bot publishes `StockResponse` to response channel
   - `StockResponseBroadcastService` reads response
   - Service saves bot message to DB and broadcasts via SignalR
   - All clients receive: "AAPL.US quote is $93.42 per share"

### Stock API Integration

The application uses the stooq.com API:
```
https://stooq.com/q/l/?s=STOCK_CODE&f=sd2t2ohlcv&h&e=csv
```

CSV Response Format:
```
Symbol,Date,Time,Open,High,Low,Close,Volume
AAPL.US,2024-04-29,22:00:04,93.50,94.10,92.80,93.42,52000000
```

The bot extracts the **Close** price and formats it as a message.

## Database

- **Provider**: SQLite
- **Database File**: `financialchat.db` (created in Web project directory)
- **Migrations**: EF Core Code-First migrations

### Database Schema

**Users** (ASP.NET Identity):
- Id, UserName, Email, PasswordHash, etc.

**Messages**:
- Id, Content, Timestamp, IsFromBot, UserId (FK), ChatroomId (FK)

**Chatrooms**:
- Id, Name, CreatedAt

## Multi-User Testing

To test with multiple users:

1. Open the application in **two different browsers** (e.g., Chrome and Firefox) or use incognito/private windows
2. Register two different users (e.g., "Alice" and "Bob")
3. Login with each user in separate browser windows
4. Send messages from one user and observe real-time updates in the other window
5. Test stock commands from either user and verify both receive the bot response

## Security Considerations

- Passwords are hashed using ASP.NET Core Identity (PBKDF2)
- HTTPS redirection enabled
- SQL injection prevented by EF Core parameterized queries
- XSS protection via Razor Pages encoding
- CSRF protection via anti-forgery tokens

## Resource Management

- Background services use efficient async/await patterns
- Channels provide backpressure for stock requests
- Database connection pooling via EF Core
- SignalR manages WebSocket connections efficiently

## Troubleshooting

### Database Not Created
- Ensure the Web project can write to its directory
- Check logs for migration errors

### Stock Commands Not Working
- Verify internet connection (requires access to stooq.com)
- Check background service logs
- Ensure stock code format is correct (e.g., `aapl.us`)

### Real-Time Updates Not Working
- Ensure SignalR is connected (check browser console)
- Verify WebSocket support in browser
- Check firewall settings

## Future Enhancements

- Multiple chatroom UI implementation
- File/image sharing
- User typing indicators
- Message search functionality
- Admin panel for chatroom management

## License

This project was created as a technical assessment for Jobsity.

## Author

Technical Assessment Solution - 2026
