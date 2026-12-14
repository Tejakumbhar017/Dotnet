namespace DecoratorShop.Api.Notifications;

/// <summary>
/// BASE DECORATOR: is an INotifier (IS-A) and holds an INotifier (HAS-A).
/// By default it simply delegates to the wrapped object.
/// </summary>
public abstract class BaseNotifierDecorator : INotifier
{
    private readonly INotifier _wrapped;

    protected BaseNotifierDecorator(INotifier wrapped) => _wrapped = wrapped;

    public virtual void Send(string message) => _wrapped.Send(message);
}
