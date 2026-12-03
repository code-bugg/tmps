using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Behavioral.State;

/// <summary>
/// Convenience base class: every operation is FORBIDDEN by default.
/// A concrete state overrides only the operations it allows, so a new operation or a new
/// state never silently becomes legal in the existing states.
/// </summary>
public abstract class OrderState : IOrderState
{
    public abstract string Name { get; }

    public virtual void AddItem(Order order, ICoffee coffee) => throw Forbidden("add items to");

    public virtual void RemoveItem(Order order, ICoffee coffee) => throw Forbidden("remove items from");

    public virtual Task PayAsync(
        Order order,
        IPaymentProcessor processor,
        string currency,
        CancellationToken cancellationToken) => throw Forbidden("pay for");

    public virtual void Advance(Order order) => throw Forbidden("advance");

    public virtual void Cancel(Order order) => throw Forbidden("cancel");

    private OrderOperationException Forbidden(string action) =>
        new($"Cannot {action} an order that is {Name}.");
}
