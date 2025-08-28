using System.Threading.Tasks;

namespace ECommerce.Domain;

public interface IInventory
{
    Task<bool> HasEnoughAsync(string sku, int requestedQty);
    Task ReserveAsync(string sku, int qty);
}

public interface IPaymentGateway
{
    Task<string> ChargeAsync(string cardToken, decimal amount);
}

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body);
}
