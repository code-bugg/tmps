using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Command;

/// <summary>Adds one coffee (possibly a Decorator chain) to an order. Undo removes that same item.</summary>
public sealed class AddItemCommand(Order order, ICoffee coffee) : IOrderCommand
{
    public string Description => $"Add '{coffee.Name}' to order #{order.Id}";
    public bool CanUndo => true;

    // Business rules live in Order and its states (the receiver), not here.
    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        order.AddItem(coffee);
        return Task.CompletedTask;
    }

    public void Undo() => order.RemoveItem(coffee);
}
