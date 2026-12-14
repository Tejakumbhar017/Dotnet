using DecoratorShop.Api.Models;
using DecoratorShop.Api.Notifications;

namespace DecoratorShop.Api.Services;

public class OrderService
{
    private readonly ProductCatalog _catalog;
    private readonly OrderStore _store;
    private readonly NotifierFactory _factory;
    private readonly DeliveryLog _log;

    public OrderService(ProductCatalog catalog, OrderStore store,
                        NotifierFactory factory, DeliveryLog log)
    {
        _catalog = catalog;
        _store = store;
        _factory = factory;
        _log = log;
    }

    public PlaceOrderResponse PlaceOrder(PlaceOrderRequest request)
    {
        var lines = new List<OrderLine>();
        foreach (var item in request.Items)
        {
            var product = _catalog.Find(item.ProductId)
                ?? throw new ArgumentException($"Product {item.ProductId} not found.");
            lines.Add(new OrderLine(product.Id, product.Name, item.Quantity,
                                    product.Price * item.Quantity));
        }

        var order = new Order(_store.NextId(), lines, lines.Sum(l => l.LineTotal), DateTime.UtcNow);
        _store.Save(order);

        // The Decorator pattern in action: build wrappers at runtime, call send() once.
        var (notifier, structure) = _factory.Build(request.Channels);
        notifier.Send($"Order #{order.Id} placed! Total: {order.Total:0.00}");

        return new PlaceOrderResponse(order, structure, _log.Items);
    }
}
