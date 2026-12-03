namespace CoffeeShop.Behavioral.Command;

/// <summary>
/// Command interface: a user request turned into an object so it can be logged, queued and undone.
/// </summary>
public interface IOrderCommand
{
    string Description { get; }

    /// <summary>False for actions that cannot be reversed (payment, cancelling, advancing).</summary>
    bool CanUndo { get; }

    Task ExecuteAsync(CancellationToken cancellationToken = default);

    void Undo();
}
