namespace DecoratorShop.Api.Notifications;

/// <summary>CONCRETE DECORATOR: adds a Slack message.</summary>
public class SlackDecorator : BaseNotifierDecorator
{
    private readonly DeliveryLog _log;

    public SlackDecorator(INotifier wrapped, DeliveryLog log) : base(wrapped) => _log = log;

    public override void Send(string message)
    {
        base.Send(message);
        _log.Add("Slack", message);
    }
}
