using NUnit.Framework;
using Moq;
using ECommerce.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerce.Tests.NUnit;

public class OrderServiceTests
{
    [Test]
    public async Task FreeShipping_When_OverThreshold()
    {
        var inv = new Mock<IInventory>();
        var pay = new Mock<IPaymentGateway>();
        var mail = new Mock<IEmailSender>();
        var rules = new PricingRules { FreeShipThreshold = 1_000_000m, ShippingFlatFee = 30_000m };
        inv.Setup(i => i.HasEnoughAsync("TS", 2)).ReturnsAsync(true);
        inv.Setup(i => i.HasEnoughAsync("SH", 1)).ReturnsAsync(true);
        inv.Setup(i => i.ReserveAsync("TS", 2)).Returns(Task.CompletedTask);
        inv.Setup(i => i.ReserveAsync("SH", 1)).Returns(Task.CompletedTask);
        pay.Setup(p => p.ChargeAsync("tok", 1_200_000m)).ReturnsAsync("txn");
        mail.Setup(e => e.SendAsync("a@b.com","Order Confirmation", It.IsAny<string>())).Returns(Task.CompletedTask);

        var svc = new OrderService(inv.Object, pay.Object, mail.Object, rules);
        var items = new List<CartItem>{ new("TS","Áo",200_000m,2), new("SH","Giày",800_000m,1)};
        var order = await svc.PlaceOrderAsync(items, "a@b.com", "tok", null);

        Assert.That(order.ShippingFee, Is.EqualTo(0m));
        Assert.That(order.Total, Is.EqualTo(1_200_000m));
    }

    [TestCase(null, 30_000)]
    [TestCase("WELCOME10", 30_000)]
    [TestCase("FREESHIP", 0)]
    public async Task Shipping_ByCoupon(string? coupon, decimal expectedShip)
    {
        var inv = new Mock<IInventory>();
        var pay = new Mock<IPaymentGateway>();
        var mail = new Mock<IEmailSender>();
        var rules = new PricingRules { FreeShipThreshold = 1_000_000m, ShippingFlatFee = 30_000m };

        inv.Setup(i => i.HasEnoughAsync("SKU", 2)).ReturnsAsync(true);
        inv.Setup(i => i.ReserveAsync("SKU", 2)).Returns(Task.CompletedTask);

        var items = new List<CartItem> { new("SKU","Áo",200_000m,2) };
        var subtotal = 400_000m;
        var discount = rules.ApplyCoupon(coupon, subtotal);
        var ship = coupon == "FREESHIP" ? 0m : 30_000m;
        var total = subtotal - discount + ship;

        pay.Setup(p => p.ChargeAsync("tok", total)).ReturnsAsync("txn");
        mail.Setup(e => e.SendAsync("u@ex.com","Order Confirmation", It.IsAny<string>())).Returns(Task.CompletedTask);

        var order = await new OrderService(inv.Object, pay.Object, mail.Object, rules)
            .PlaceOrderAsync(items, "u@ex.com", "tok", coupon);

        Assert.That(order.ShippingFee, Is.EqualTo(expectedShip));
        Assert.That(order.Total, Is.EqualTo(total));
    }
}
