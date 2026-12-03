using CoffeeShop.Behavioral.Command;
using CoffeeShop.Behavioral.Observer;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Client;

/// <summary>
/// A narrated walk-through. Every step goes through the same path:
///   user action -> IOrderCommand (Command) -> Order.State (State) -> notification (Observer).
/// Client code only uses the abstractions: IOrderCommand, IOrderSubject, IOrderObserver, IPaymentProcessor.
/// </summary>
public sealed class ScriptedDemo(TextWriter output, CoffeeBuilder coffees, IPaymentProcessor payments)
{
    private const string Currency = "USD";

    public async Task RunAsync()
    {
        var barista = new BaristaDisplayObserver(output);
        var customer = new CustomerNotifierObserver(output);
        var ledger = new SalesLedgerObserver();

        // ---------------------------------------------------------------- order 1
        Title("ORDER #1  Command (with undo) building a Draft order; items come from Factory + Decorator");
        var order1 = new Order(1);
        var history1 = new CommandHistory();
        Subscribe(order1, barista, customer, ledger);

        var latte = coffees.Build(CoffeeKind.Latte, ["milk", "vanilla"]);
        var espresso = coffees.Build(CoffeeKind.Espresso, []);

        await CommandRunner.TryRunAsync(history1, new AddItemCommand(order1, latte), output);
        await CommandRunner.TryRunAsync(history1, new AddItemCommand(order1, espresso), output);
        Show(order1);

        output.WriteLine($"  Undo -> {history1.Undo()}");
        Show(order1);

        Title("STATE  Forbidden transition: a Draft order cannot be advanced");
        await CommandRunner.TryRunAsync(history1, new AdvanceOrderCommand(order1), output);

        Title("COMMAND + STATE + OBSERVER  Pay: Draft -> Paid, observers are notified");
        await CommandRunner.TryRunAsync(history1, new PayOrderCommand(order1, payments, Currency), output);
        Show(order1);

        Title("STATE  After payment items are frozen and the undo stack was cleared");
        await CommandRunner.TryRunAsync(history1, new AddItemCommand(order1, espresso), output);
        output.WriteLine($"  Can undo? {(history1.CanUndo ? "yes" : "no")}");

        Title("OBSERVER  The customer notifier unsubscribes at runtime, then the order moves on");
        ((IOrderSubject)order1).Detach(customer);
        await CommandRunner.TryRunAsync(history1, new AdvanceOrderCommand(order1), output);
        await CommandRunner.TryRunAsync(history1, new AdvanceOrderCommand(order1), output);
        output.WriteLine("    (Order is Ready, but no customer message: that observer is unsubscribed)");
        await CommandRunner.TryRunAsync(history1, new AdvanceOrderCommand(order1), output);
        await CommandRunner.TryRunAsync(history1, new AdvanceOrderCommand(order1), output);
        Show(order1);

        // ---------------------------------------------------------------- order 2
        Title("ORDER #2  Everyone subscribed again: the customer is told when the order is Ready");
        var order2 = new Order(2);
        var history2 = new CommandHistory();
        Subscribe(order2, barista, customer, ledger);

        await CommandRunner.TryRunAsync(history2, new AddItemCommand(order2, coffees.Build(CoffeeKind.Espresso, ["milk"])), output);
        await CommandRunner.TryRunAsync(history2, new PayOrderCommand(order2, payments, Currency), output);
        await CommandRunner.TryRunAsync(history2, new AdvanceOrderCommand(order2), output);
        await CommandRunner.TryRunAsync(history2, new AdvanceOrderCommand(order2), output);
        await CommandRunner.TryRunAsync(history2, new AdvanceOrderCommand(order2), output);
        Show(order2);

        // ---------------------------------------------------------------- order 3
        Title("ORDER #3  Cancelled while still a Draft");
        var order3 = new Order(3);
        var history3 = new CommandHistory();
        Subscribe(order3, barista, customer, ledger);

        await CommandRunner.TryRunAsync(history3, new AddItemCommand(order3, coffees.Build(CoffeeKind.Latte, [])), output);
        await CommandRunner.TryRunAsync(history3, new CancelOrderCommand(order3), output);
        await CommandRunner.TryRunAsync(history3, new PayOrderCommand(order3, payments, Currency), output);
        Show(order3);

        // ---------------------------------------------------------------- summary
        Title("SUMMARY");
        output.WriteLine($"  Sales ledger (observer): {ledger.PaidOrders} paid orders, revenue {ledger.TotalRevenue:0.00} {Currency}");
        output.WriteLine("  Command log of order #1:");
        foreach (var line in history1.Log)
        {
            output.WriteLine($"    {line}");
        }
    }

    private static void Subscribe(IOrderSubject subject, params IOrderObserver[] observers)
    {
        foreach (var observer in observers)
        {
            subject.Attach(observer);
        }
    }

    private void Title(string text)
    {
        output.WriteLine();
        output.WriteLine($"--- {text}");
    }

    private void Show(Order order) =>
        output.WriteLine(
            $"  Order #{order.Id} is {order.State.Name}; items: {order.Items.Count}; total: {order.Total:0.00} {Currency}");
}
