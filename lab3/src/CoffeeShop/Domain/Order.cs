using CoffeeShop.Behavioral.Observer;
using CoffeeShop.Behavioral.State;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Domain;

/// <summary>
/// A customer order that lives over time.
///   - State pattern:    this class is the CONTEXT. Every operation is delegated to the current IOrderState.
///   - Observer pattern: this class is the SUBJECT. After every transition it notifies IOrderObserver instances.
/// The items are ICoffee objects, so they can be plain Factory products or Decorator chains from Lab 2.
/// </summary>
public sealed class Order : IOrderSubject
{
    private readonly List<ICoffee> _items = [];
    private readonly List<IOrderObserver> _observers = [];

    // The initial state is the only place where the context names a concrete state.
    private IOrderState _state = new DraftState();

    public Order(int id)
    {
        Id = id;
    }

    public int Id { get; }
    public IOrderState State => _state;
    public IReadOnlyList<ICoffee> Items => _items;
    public decimal Total => _items.Sum(item => item.Cost);
    public PaymentResult? Payment { get; private set; }

    // ----- public operations: the context only delegates, it never decides -----

    public void AddItem(ICoffee coffee)
    {
        ArgumentNullException.ThrowIfNull(coffee);
        _state.AddItem(this, coffee);
    }

    public void RemoveItem(ICoffee coffee)
    {
        ArgumentNullException.ThrowIfNull(coffee);
        _state.RemoveItem(this, coffee);
    }

    public Task PayAsync(IPaymentProcessor processor, string currency, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(processor);
        return _state.PayAsync(this, processor, currency, cancellationToken);
    }

    public void Advance() => _state.Advance(this);

    public void Cancel() => _state.Cancel(this);

    // ----- Observer: subject side -----

    public void Attach(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public bool Detach(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return _observers.Remove(observer);
    }

    // ----- members used by the state classes only (internal = invisible to client code) -----

    internal void AppendItem(ICoffee coffee) => _items.Add(coffee);

    internal bool DetachItem(ICoffee coffee) => _items.Remove(coffee);

    internal void RecordPayment(PaymentResult payment) => Payment = payment;

    internal void TransitionTo(IOrderState next)
    {
        var change = new OrderStateChanged(
            Id,
            _state.Name,
            next.Name,
            Total,
            _items.Select(item => item.Name).ToList());

        _state = next;
        Notify(change);
    }

    private void Notify(OrderStateChanged change)
    {
        // Iterate over a copy so an observer may unsubscribe itself while being notified.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnOrderStateChanged(change);
        }
    }
}
