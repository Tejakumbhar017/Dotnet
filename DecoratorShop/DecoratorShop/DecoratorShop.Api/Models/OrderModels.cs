using System.ComponentModel.DataAnnotations;
using DecoratorShop.Api.Notifications;

namespace DecoratorShop.Api.Models;

public class OrderItemRequest
{
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}

public class PlaceOrderRequest
{
    [Required, MinLength(1)]
    public List<OrderItemRequest> Items { get; set; } = new();

    /// <summary>Any of: email, sms, slack, facebook. Email is always sent.</summary>
    public List<string> Channels { get; set; } = new() { "email" };
}

public record OrderLine(int ProductId, string Name, int Quantity, decimal LineTotal);

public record Order(int Id, IReadOnlyList<OrderLine> Lines, decimal Total, DateTime CreatedUtc);

public record PlaceOrderResponse(
    Order Order,
    string DecoratorStructure,
    IReadOnlyList<Delivery> Deliveries);
