using System.Collections.Concurrent;
using DecoratorShop.Api.Models;

namespace DecoratorShop.Api.Services;

/// <summary>Tiny in-memory store (registered as a singleton).</summary>
public class OrderStore
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();
    private int _nextId;

    public int NextId() => Interlocked.Increment(ref _nextId);
    public void Save(Order order) => _orders[order.Id] = order;
    public Order? Get(int id) => _orders.TryGetValue(id, out var o) ? o : null;
    public IReadOnlyList<Order> All() => _orders.Values.OrderBy(o => o.Id).ToList();
}
