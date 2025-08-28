using Microsoft.AspNetCore.Mvc;
using ECommerce.Domain;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;

    public OrdersController(OrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest req)
    {
        var items = req.Items.Select(i => new CartItem(i.Sku, i.Name, i.Price, i.Quantity));
        try
        {
            var order = await _service.PlaceOrderAsync(items, req.Email, req.CardToken, req.Coupon);
            return Ok(order);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public record PlaceOrderRequest(
    string Email,
    string CardToken,
    string? Coupon,
    List<CartItemDto> Items);

public record CartItemDto(string Sku, string Name, decimal Price, int Quantity);


//POST http://localhost:5122/api/orders

/* 
{
  "email": "user@mail.com",
  "cardToken": "tok_visa",
  "coupon": "FREESHIP",
  "items": [
    { "sku": "SKU1", "name": "Áo thun", "price": 200000, "quantity": 2 },
    { "sku": "SKU2", "name": "Giày", "price": 800000, "quantity": 1 }
  ]
}
*/