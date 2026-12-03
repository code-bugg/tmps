using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Behavioral.Command;

/// <summary>Pays for an order through the IPaymentProcessor (Adapter). Money movement cannot be undone here.</summary>
public sealed class PayOrderCommand(Order order, IPaymentProcessor processor, string currency) : IOrderCommand
{
    public string Description => $"Pay order #{order.Id} ({currency.ToUpperInvariant()})";
    public bool CanUndo => false;

    public Task ExecuteAsync(CancellationToken cancellationToken = default) =>
        order.PayAsync(processor, currency, cancellationToken);

    public void Undo() => throw new NotSupportedException("A payment cannot be undone.");
}
