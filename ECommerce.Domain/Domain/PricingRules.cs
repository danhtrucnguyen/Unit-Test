namespace ECommerce.Domain;

public class PricingRules
{
    public decimal FreeShipThreshold { get; init; } = 1_000_000m;
    public decimal ShippingFlatFee { get; init; } = 30_000m;

    public decimal ApplyCoupon(string? code, decimal subtotal)
        => code switch
        {
            "WELCOME10" => decimal.Round(subtotal * 0.10m, 0),
            "FREESHIP"  => 0m,
            _           => 0m
        };
}
