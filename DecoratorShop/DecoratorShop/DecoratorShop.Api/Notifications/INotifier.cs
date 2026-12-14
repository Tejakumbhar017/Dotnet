namespace DecoratorShop.Api.Notifications;

/// <summary>COMPONENT: the common interface every notifier (and decorator) implements.</summary>
public interface INotifier
{
    void Send(string message);
}
