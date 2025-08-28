using Xunit;
using Moq;
using ECommerce.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerce.Tests.xUnit;

public class OrderServiceTests
{
    [Fact]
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

        Assert.Equal(0m, order.ShippingFee);
        Assert.Equal(1_200_000m, order.Total);
    }
}
