namespace CoffeeShop.Behavioral.Observer;

/// <summary>
/// Subject interface. Clients can subscribe and unsubscribe at runtime
/// without knowing anything about the concrete Order class.
/// </summary>
public interface IOrderSubject
{
    void Attach(IOrderObserver observer);

    /// <returns>true if the observer was subscribed and has now been removed.</returns>
    bool Detach(IOrderObserver observer);
}
