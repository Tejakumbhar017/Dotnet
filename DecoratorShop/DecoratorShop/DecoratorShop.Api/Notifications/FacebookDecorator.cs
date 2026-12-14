namespace DecoratorShop.Api.Notifications;

/// <summary>
/// Adding a new channel = ONE new class. No combination subclasses needed.
/// </summary>
public class FacebookDecorator : BaseNotifierDecorator
{
    private readonly DeliveryLog _log;

    public FacebookDecorator(INotifier wrapped, DeliveryLog log) : base(wrapped) => _log = log;

    public override void Send(string message)
    {
        base.Send(message);
        _log.Add("Facebook", message);
    }
}
