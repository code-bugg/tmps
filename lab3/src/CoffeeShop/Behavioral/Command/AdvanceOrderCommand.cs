using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Command;

/// <summary>Moves an order one step forward. What "one step" means is decided by the current state.</summary>
public sealed class AdvanceOrderCommand(Order order) : IOrderCommand
{
    public string Description => $"Advance order #{order.Id}";
    public bool CanUndo => false;

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        order.Advance();
        return Task.CompletedTask;
    }

    public void Undo() => throw new NotSupportedException("Advancing an order cannot be undone.");
}
