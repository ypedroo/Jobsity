using FinancialChat.Application.Interfaces;
using FinancialChat.Domain.Entities;
using FinancialChat.Infrastructure.Data;
using FinancialChat.Infrastructure.Repositories;
using FinancialChat.Infrastructure.Services;
using FinancialChat.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddSignalR();

// Configure SQLite database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=financialchat.db",
        b => b.MigrationsAssembly("FinancialChat.Web")));

// Configure ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure authentication cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Register repositories
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IChatroomRepository, ChatroomRepository>();

// Register services
builder.Services.AddHttpClient();
builder.Services.AddScoped<IStockQuoteService, StockQuoteService>();

// Register Channel service as singleton
builder.Services.AddSingleton<StockChannelService>();
builder.Services.AddSingleton<IStockChannelService>(sp => sp.GetRequiredService<StockChannelService>());

// Register background services
builder.Services.AddHostedService<StockBotBackgroundService>();
builder.Services.AddHostedService<StockResponseBroadcastService>();

var app = builder.Build();

// Initialize database and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        context.Database.Migrate();

        // Seed default chatroom if needed
        if (!context.Chatrooms.Any())
        {
            context.Chatrooms.Add(new Chatroom
            {
                Name = "General",
                CreatedAt = DateTime.UtcNow
            });
            context.SaveChanges();
            logger.LogInformation("Default chatroom 'General' created");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database");
    }
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapHub<ChatHub>("/chatHub");

app.Run();
