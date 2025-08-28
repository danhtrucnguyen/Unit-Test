namespace ECommerce.Domain;

public record CartItem(string Sku, string Name, decimal UnitPrice, int Quantity);
