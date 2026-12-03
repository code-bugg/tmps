using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Command;

/// <summary>Cancels an order (only legal while it is still a Draft).</summary>
public sealed class CancelOrderCommand(Order order) : IOrderCommand
{
    public string Description => $"Cancel order #{order.Id}";
    public bool CanUndo => false;

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        order.Cancel();
        return Task.CompletedTask;
    }

    public void Undo() => throw new NotSupportedException("A cancelled order cannot be restored.");
}
