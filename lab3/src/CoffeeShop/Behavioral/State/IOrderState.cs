using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Behavioral.State;

/// <summary>
/// State interface. Every operation an order supports is declared here;
/// each concrete state decides whether the operation is allowed and which state comes next.
/// </summary>
public interface IOrderState
{
    string Name { get; }

    void AddItem(Order order, ICoffee coffee);
    void RemoveItem(Order order, ICoffee coffee);
    Task PayAsync(Order order, IPaymentProcessor processor, string currency, CancellationToken cancellationToken);

    /// <summary>Moves the order one step forward in its lifecycle (Paid -> Preparing -> Ready -> Collected).</summary>
    void Advance(Order order);

    void Cancel(Order order);
}
