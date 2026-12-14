namespace DecoratorShop.Api.Notifications;

/// <summary>CONCRETE COMPONENT: the original object that we wrap.</summary>
public class EmailNotifier : INotifier
{
    private readonly DeliveryLog _log;
    public EmailNotifier(DeliveryLog log) => _log = log;

    public void Send(string message) => _log.Add("Email", message);
}
