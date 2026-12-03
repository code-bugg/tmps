using CoffeeShop.Behavioral.Command;
using CoffeeShop.Domain;

namespace CoffeeShop.Client;

/// <summary>Runs a command through the history and prints a one-line, readable result.</summary>
public static class CommandRunner
{
    public static async Task<bool> TryRunAsync(CommandHistory history, IOrderCommand command, TextWriter output)
    {
        try
        {
            await history.ExecuteAsync(command);
            output.WriteLine($"  [ok]       {command.Description}");
            return true;
        }
        catch (OrderOperationException ex)
        {
            output.WriteLine($"  [rejected] {command.Description} -> {ex.Message}");
            return false;
        }
    }
}
