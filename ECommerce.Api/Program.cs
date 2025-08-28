using ECommerce.Domain;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddScoped<IInventory, InMemoryInventory>();   // implement fake
builder.Services.AddScoped<IPaymentGateway, FakePaymentGateway>();
builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();
builder.Services.AddScoped<PricingRules>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();

// Fakes (??n gi?n ?? test API)
public class InMemoryInventory : IInventory
{
    public Task<bool> HasEnoughAsync(string sku, int qty) => Task.FromResult(true);
    public Task ReserveAsync(string sku, int qty) => Task.CompletedTask;
}
public class FakePaymentGateway : IPaymentGateway
{
    public Task<string> ChargeAsync(string cardToken, decimal amount)
        => Task.FromResult("txn-" + Guid.NewGuid().ToString("N"));
}
public class ConsoleEmailSender : IEmailSender
{
    public Task SendAsync(string to, string subject, string body)
    {
        Console.WriteLine($"Email to {to}: {subject} - {body}");
        return Task.CompletedTask;
    }
}
