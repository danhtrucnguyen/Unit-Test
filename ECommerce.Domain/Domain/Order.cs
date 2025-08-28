using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerce.Domain;

public class Order
{
    public string OrderId { get; init; } = Guid.NewGuid().ToString("N");
    public List<CartItem> Items { get; } = new();
    public decimal Subtotal => Items.Sum(i => i.UnitPrice * i.Quantity);
    public decimal DiscountAmount { get; internal set; }
    public decimal ShippingFee { get; internal set; }
    public decimal Total => Subtotal - DiscountAmount + ShippingFee;
    public string CustomerEmail { get; init; } = "";
}
