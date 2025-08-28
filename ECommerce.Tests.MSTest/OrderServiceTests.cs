using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ECommerce.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerce.Tests.MSTest;

[TestClass]
public class OrderServiceTests
{
    private Mock<IInventory> _inv = null!;
    private Mock<IPaymentGateway> _pay = null!;
    private Mock<IEmailSender> _mail = null!;
    private PricingRules _rules = null!;
    private OrderService _svc = null!;

    [TestInitialize]
    public void Setup()
    {
        _inv = new Mock<IInventory>(MockBehavior.Strict);
        _pay = new Mock<IPaymentGateway>(MockBehavior.Strict);
        _mail = new Mock<IEmailSender>(MockBehavior.Strict);
        _rules = new PricingRules { FreeShipThreshold = 1_000_000m, ShippingFlatFee = 30_000m };
        _svc = new OrderService(_inv.Object, _pay.Object, _mail.Object, _rules);
    }

    [TestMethod]
    public async Task FreeShipping_WhenOverThreshold()
    {
        var items = new List<CartItem>{ new("TS","Áo",200_000m,2), new("SH","Giày",800_000m,1)};
        _inv.Setup(i => i.HasEnoughAsync("TS", 2)).ReturnsAsync(true);
        _inv.Setup(i => i.HasEnoughAsync("SH", 1)).ReturnsAsync(true);
        _inv.Setup(i => i.ReserveAsync("TS", 2)).Returns(Task.CompletedTask);
        _inv.Setup(i => i.ReserveAsync("SH", 1)).Returns(Task.CompletedTask);
        _pay.Setup(p => p.ChargeAsync("tok", 1_200_000m)).ReturnsAsync("txn");
        _mail.Setup(e => e.SendAsync("a@b.com", "Order Confirmation", It.IsAny<string>())).Returns(Task.CompletedTask);

        var order = await _svc.PlaceOrderAsync(items, "a@b.com", "tok", null);

        Assert.AreEqual(0m, order.ShippingFee);
        Assert.AreEqual(1_200_000m, order.Total);
    }

    [DataTestMethod]
    [DataRow(null, 30_000)]
    [DataRow("WELCOME10", 30_000)]
    [DataRow("FREESHIP", 0)]
    public async Task Shipping_ByCoupon(string? coupon, int expectedShip)
    {
        var items = new List<CartItem> { new("SKU", "Áo", 200_000m, 2) };
        _inv.Setup(i => i.HasEnoughAsync("SKU", 2)).ReturnsAsync(true);
        _inv.Setup(i => i.ReserveAsync("SKU", 2)).Returns(Task.CompletedTask);

        var subtotal = 400_000m;
        var discount = _rules.ApplyCoupon(coupon, subtotal);
        var ship = coupon == "FREESHIP" ? 0m : 30_000m;
        var total = subtotal - discount + ship;

        _pay.Setup(p => p.ChargeAsync("tok", total)).ReturnsAsync("txn");
        _mail.Setup(e => e.SendAsync("u@ex.com", "Order Confirmation", It.IsAny<string>())).Returns(Task.CompletedTask);

        var order = await _svc.PlaceOrderAsync(items, "u@ex.com", "tok", coupon);

        Assert.AreEqual((decimal) expectedShip, order.ShippingFee);
        Assert.AreEqual(total, order.Total);
    }
}
