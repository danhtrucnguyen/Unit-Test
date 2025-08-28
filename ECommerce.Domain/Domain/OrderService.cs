using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Domain;

public class OrderService
{
    private readonly IInventory _inventory;
    private readonly IPaymentGateway _payment;
    private readonly IEmailSender _email;
    private readonly PricingRules _rules;

    public OrderService(IInventory inventory, IPaymentGateway payment, IEmailSender email, PricingRules rules)
    {
        _inventory = inventory;
        _payment = payment;
        _email = email;
        _rules = rules;
    }

    public async Task<Order> PlaceOrderAsync(
        IEnumerable<CartItem> items, string customerEmail, string cardToken, string? coupon)
    {
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new ArgumentException("Email required", nameof(customerEmail));
        if (items is null || !items.Any())
            throw new ArgumentException("Cart empty", nameof(items));

        foreach (var it in items)
            if (!await _inventory.HasEnoughAsync(it.Sku, it.Quantity))
                throw new InvalidOperationException($"Out of stock: {it.Sku}");

        var order = new Order { CustomerEmail = customerEmail };
        order.Items.AddRange(items);

        var discount = _rules.ApplyCoupon(coupon, order.Subtotal);
        order.DiscountAmount = discount;

        var shipping = order.Subtotal - discount >= _rules.FreeShipThreshold || coupon == "FREESHIP"
            ? 0m
            : _rules.ShippingFlatFee;
        order.ShippingFee = shipping;

        foreach (var it in items)
            await _inventory.ReserveAsync(it.Sku, it.Quantity);

        var txnId = await _payment.ChargeAsync(cardToken, order.Total);
        if (string.IsNullOrEmpty(txnId))
            throw new InvalidOperationException("Payment failed");

        await _email.SendAsync(customerEmail, "Order Confirmation",
            $"Order {order.OrderId} total {order.Total:n0} VND");

        return order;
    }
}
