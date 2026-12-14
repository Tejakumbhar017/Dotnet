using DecoratorShop.Api.Models;
using DecoratorShop.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DecoratorShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orders;
    private readonly OrderStore _store;

    public OrdersController(OrderService orders, OrderStore store)
    {
        _orders = orders;
        _store = store;
    }

    /// <summary>
    /// Places an order and notifies the customer on the chosen channels.
    /// The response shows the wrapper structure and the real delivery order.
    /// </summary>
    [HttpPost]
    public ActionResult<PlaceOrderResponse> Place(PlaceOrderRequest request)
    {
        try
        {
            var result = _orders.PlaceOrder(request);
            return CreatedAtAction(nameof(Get), new { id = result.Order.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Title = "Invalid request", Detail = ex.Message });
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<Order>> GetAll() => Ok(_store.All());

    [HttpGet("{id:int}")]
    public ActionResult<Order> Get(int id) =>
        _store.Get(id) is { } o ? Ok(o) : NotFound();
}
