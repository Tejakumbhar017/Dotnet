namespace DecoratorShop.Api.Notifications;

/// <summary>
/// Builds the wrapper chain at RUNTIME from the channels the customer chose.
/// Email is always the base object; every extra channel wraps the previous one.
/// ["sms","slack"] =>  SlackDecorator( SmsDecorator( EmailNotifier ) )
/// </summary>
public class NotifierFactory
{
    private readonly DeliveryLog _log;
    public NotifierFactory(DeliveryLog log) => _log = log;

    public (INotifier Notifier, string Structure) Build(IEnumerable<string> channels)
    {
        INotifier notifier = new EmailNotifier(_log);
        var structure = "EmailNotifier";

        foreach (var channel in channels.Select(c => c.Trim().ToLowerInvariant()).Distinct())
        {
            switch (channel)
            {
                case "email":
                    continue; // already the base object
                case "sms":
                    notifier = new SmsDecorator(notifier, _log);
                    structure = $"SmsDecorator({structure})";
                    break;
                case "slack":
                    notifier = new SlackDecorator(notifier, _log);
                    structure = $"SlackDecorator({structure})";
                    break;
                case "facebook":
                    notifier = new FacebookDecorator(notifier, _log);
                    structure = $"FacebookDecorator({structure})";
                    break;
                default:
                    throw new ArgumentException(
                        $"Unknown channel '{channel}'. Use: email, sms, slack, facebook.");
            }
        }

        return (notifier, structure);
    }
}
