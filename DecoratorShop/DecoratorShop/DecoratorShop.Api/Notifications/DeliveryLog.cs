namespace DecoratorShop.Api.Notifications;

public record Delivery(string Channel, string Message, DateTime SentAtUtc);

/// <summary>
/// Collects what each channel "sent" during one HTTP request, so the API
/// response can show the real execution order. A real app would call
/// SMTP / Twilio / Slack webhooks here instead.
/// </summary>
public class DeliveryLog
{
    private readonly List<Delivery> _items = new();
    public IReadOnlyList<Delivery> Items => _items;

    public void Add(string channel, string message) =>
        _items.Add(new Delivery(channel, message, DateTime.UtcNow));
}
