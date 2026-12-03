namespace CoffeeShop.Behavioral.Command;

/// <summary>
/// Command INVOKER. It knows only IOrderCommand: it executes commands, keeps an audit log
/// and an undo stack. It has no idea what an order, a payment or a coffee is.
/// </summary>
public sealed class CommandHistory
{
    private readonly Stack<IOrderCommand> _undoStack = new();
    private readonly List<string> _log = [];

    public IReadOnlyList<string> Log => _log;
    public bool CanUndo => _undoStack.Count > 0;

    public async Task ExecuteAsync(IOrderCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        // If this throws (forbidden transition, declined payment...) nothing below runs:
        // a failed command is neither logged as done nor offered for undo.
        await command.ExecuteAsync(cancellationToken);
        _log.Add($"DO   {command.Description}");

        if (command.CanUndo)
        {
            _undoStack.Push(command);
        }
        else
        {
            // An irreversible step happened. Older commands may no longer be valid to undo
            // (you cannot remove an item from an order that is already paid), so forget them.
            _undoStack.Clear();
        }
    }

    /// <returns>The description of the command that was undone.</returns>
    public string Undo()
    {
        if (!CanUndo)
        {
            throw new InvalidOperationException("There is nothing to undo.");
        }

        var command = _undoStack.Pop();
        command.Undo();
        _log.Add($"UNDO {command.Description}");
        return command.Description;
    }
}
