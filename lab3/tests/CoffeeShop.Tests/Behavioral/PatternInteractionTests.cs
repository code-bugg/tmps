using CoffeeShop.Behavioral.Command;
using CoffeeShop.Behavioral.State;
using CoffeeShop.Client;
using CoffeeShop.Creational;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Decorator;
using CoffeeShop.Tests.TestDoubles;

namespace CoffeeShop.Tests.Behavioral;

/// <summary>
/// End-to-end paths that cross patterns:
///   Command -> State -> Observer, with the order items built by Factory + Decorator (Lab 2)
///   and the money moved through the Adapter abstraction IPaymentProcessor.
/// </summary>
public sealed class PatternInteractionTests
{
    private static CoffeeBuilder Builder() =>
        new(new CoffeeFactory(), [new MilkAddon(), new VanillaSyrupAddon()]);

    [Fact]
    public async Task PayCommand_ChangesState_ChargesTheDecoratedPrice_AndNotifiesObservers()
    {
        var order = new Order(1);
        var observer = new RecordingObserver();
        var processor = new FakePaymentProcessor();
        var history = new CommandHistory();
        order.Attach(observer);

        var latte = Builder().Build(CoffeeKind.Latte, ["milk", "vanilla"]);
        await history.ExecuteAsync(new AddItemCommand(order, latte));
        await history.ExecuteAsync(new PayOrderCommand(order, processor, "usd"));

        Assert.IsType<PaidState>(order.State);
        Assert.Equal(5.25m, processor.LastAmount);

        var change = Assert.Single(observer.Received);
        Assert.Equal("Draft", change.From);
        Assert.Equal("Paid", change.To);
        Assert.Equal(5.25m, change.Total);
        Assert.Equal(new[] { "Latte + milk + vanilla syrup" }, change.ItemNames);
    }

    [Fact]
    public async Task DeclinedPayment_FailsTheCommand_AndNobodyIsNotified()
    {
        var order = new Order(1);
        var observer = new RecordingObserver();
        var processor = new FakePaymentProcessor { Result = PaymentResult.Declined("No funds.") };
        var history = new CommandHistory();
        order.Attach(observer);
        await history.ExecuteAsync(new AddItemCommand(order, new Espresso()));

        await Assert.ThrowsAsync<OrderOperationException>(
            () => history.ExecuteAsync(new PayOrderCommand(order, processor, "USD")));

        Assert.IsType<DraftState>(order.State);
        Assert.Empty(observer.Received);
        Assert.True(history.CanUndo); // nothing irreversible happened, the cart can still be edited
    }

    [Fact]
    public void CoffeeBuilder_RejectsUnknownAddons()
    {
        Assert.Throws<ArgumentException>(() => Builder().Build(CoffeeKind.Espresso, ["caramel"]));
    }

    [Fact]
    public async Task Console_TogglingAnObserverAtRuntime_ChangesWhatTheUserSees()
    {
        // 1 add coffee -> 2 (Latte) -> "milk"; 3 pay; 7 toggle -> 1 (Barista display OFF); 4 advance; 0 exit
        var script = string.Join('\n', "1", "2", "milk", "3", "7", "1", "4", "0");
        var output = new StringWriter();

        await new InteractiveConsole(new StringReader(script), output, Builder(), new FakePaymentProcessor()).RunAsync();

        var text = output.ToString();
        Assert.Contains("NEW TICKET #1: Latte + milk", text);          // barista was ON when the order was paid
        Assert.Contains("Barista display is now OFF.", text);
        Assert.DoesNotContain("is being prepared", text);              // ...and OFF when it moved to Preparing
    }

    [Fact]
    public async Task Console_ReportsForbiddenActions_InsteadOfCrashing()
    {
        var output = new StringWriter();

        await new InteractiveConsole(new StringReader("4\n0\n"), output, Builder(), new FakePaymentProcessor()).RunAsync();

        Assert.Contains("Cannot advance an order that is Draft.", output.ToString());
    }
}
