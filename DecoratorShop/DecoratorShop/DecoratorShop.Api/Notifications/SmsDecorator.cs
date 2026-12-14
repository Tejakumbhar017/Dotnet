namespace DecoratorShop.Api.Notifications;

/// <summary>CONCRETE DECORATOR: adds SMS on top of whatever it wraps.</summary>
public class SmsDecorator : BaseNotifierDecorator
{
    private readonly DeliveryLog _log;

    public SmsDecorator(INotifier wrapped, DeliveryLog log) : base(wrapped) => _log = log;

    public override void Send(string message)
    {
        base.Send(message);              // delegate inward first
        _log.Add("SMS", message);        // then add own behaviour
    }
}
