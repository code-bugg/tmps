using CoffeeShop.Behavioral.Command;
using CoffeeShop.Behavioral.State;
using CoffeeShop.Domain;
using CoffeeShop.Tests.TestDoubles;

namespace CoffeeShop.Tests.Behavioral;

public sealed class CommandTests
{
    [Fact]
    public async Task ExecutingThenUndoingAddItem_RestoresTheOriginalState()
    {
        var order = new Order(1);
        var history = new CommandHistory();

        await history.ExecuteAsync(new AddItemCommand(order, new Latte()));
        Assert.Single(order.Items);
        Assert.Equal(4.00m, order.Total);

        history.Undo();

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.False(history.CanUndo);
    }

    [Fact]
    public async Task Undo_ReversesCommandsInLastInFirstOutOrder()
    {
        var order = new Order(1);
        var history = new CommandHistory();
        var latte = new Latte();
        var espresso = new Espresso();

        await history.ExecuteAsync(new AddItemCommand(order, latte));
        await history.ExecuteAsync(new AddItemCommand(order, espresso));

        history.Undo();
        Assert.Same(latte, Assert.Single(order.Items));

        history.Undo();
        Assert.Empty(order.Items);
    }

    [Fact]
    public async Task PayOrderCommand_IsNotUndoable_AndClearsTheUndoStack()
    {
        var order = new Order(1);
        var history = new CommandHistory();
        var pay = new PayOrderCommand(order, new FakePaymentProcessor(), "USD");

        await history.ExecuteAsync(new AddItemCommand(order, new Espresso()));
        Assert.True(history.CanUndo);

        await history.ExecuteAsync(pay);

        Assert.False(pay.CanUndo);
        Assert.False(history.CanUndo);
        Assert.Throws<InvalidOperationException>(() => history.Undo());
        Assert.Throws<NotSupportedException>(() => pay.Undo());
        Assert.IsType<PaidState>(order.State);
    }

    [Fact]
    public async Task FailedCommand_IsNotLogged_AndDoesNotDisturbTheUndoStack()
    {
        var order = new Order(1);
        var history = new CommandHistory();
        await history.ExecuteAsync(new AddItemCommand(order, new Espresso()));

        await Assert.ThrowsAsync<OrderOperationException>(
            () => history.ExecuteAsync(new AdvanceOrderCommand(order))); // Draft cannot be advanced

        Assert.Single(history.Log);
        Assert.True(history.CanUndo);
    }

    [Fact]
    public async Task History_LogsExecutedAndUndoneCommandsInOrder()
    {
        var order = new Order(7);
        var history = new CommandHistory();

        await history.ExecuteAsync(new AddItemCommand(order, new Espresso()));
        history.Undo();

        Assert.Equal(2, history.Log.Count);
        Assert.Equal("DO   Add 'Espresso' to order #7", history.Log[0]);
        Assert.Equal("UNDO Add 'Espresso' to order #7", history.Log[1]);
    }
}
