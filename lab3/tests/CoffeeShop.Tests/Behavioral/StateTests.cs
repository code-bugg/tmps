using CoffeeShop.Behavioral.State;
using CoffeeShop.Domain;
using CoffeeShop.Tests.TestDoubles;

namespace CoffeeShop.Tests.Behavioral;

public sealed class StateTests
{
    private static Order DraftOrderWithOneEspresso()
    {
        var order = new Order(1);
        order.AddItem(new Espresso());
        return order;
    }

    private static async Task<Order> PaidOrderAsync()
    {
        var order = DraftOrderWithOneEspresso();
        await order.PayAsync(new FakePaymentProcessor(), "USD");
        return order;
    }

    [Fact]
    public async Task Order_WalksThroughTheWholeLifecycle_WhenEveryTransitionIsValid()
    {
        var order = DraftOrderWithOneEspresso();
        Assert.IsType<DraftState>(order.State);

        await order.PayAsync(new FakePaymentProcessor(), "USD");
        Assert.IsType<PaidState>(order.State);

        order.Advance();
        Assert.IsType<PreparingState>(order.State);

        order.Advance();
        Assert.IsType<ReadyState>(order.State);

        order.Advance();
        Assert.IsType<CollectedState>(order.State);
    }

    [Fact]
    public async Task ForbiddenOperations_AreRejected_AndLeaveTheStateUnchanged()
    {
        var draft = DraftOrderWithOneEspresso();
        Assert.Throws<OrderOperationException>(() => draft.Advance());
        Assert.IsType<DraftState>(draft.State);

        var paid = await PaidOrderAsync();
        Assert.Throws<OrderOperationException>(() => paid.AddItem(new Latte()));
        Assert.Throws<OrderOperationException>(() => paid.Cancel());
        Assert.IsType<PaidState>(paid.State);
        Assert.Single(paid.Items);

        var processor = new FakePaymentProcessor();
        await Assert.ThrowsAsync<OrderOperationException>(() => paid.PayAsync(processor, "USD"));
        Assert.Equal(0, processor.CallCount); // a forbidden payment must never reach the gateway
    }

    [Fact]
    public async Task TerminalStates_RejectEveryOperation()
    {
        var cancelled = DraftOrderWithOneEspresso();
        cancelled.Cancel();

        var collected = await PaidOrderAsync();
        collected.Advance();
        collected.Advance();
        collected.Advance();

        foreach (var order in new[] { cancelled, collected })
        {
            var item = new Espresso();
            Assert.Throws<OrderOperationException>(() => order.AddItem(item));
            Assert.Throws<OrderOperationException>(() => order.RemoveItem(item));
            Assert.Throws<OrderOperationException>(() => order.Advance());
            Assert.Throws<OrderOperationException>(() => order.Cancel());
            await Assert.ThrowsAsync<OrderOperationException>(
                () => order.PayAsync(new FakePaymentProcessor(), "USD"));
        }
    }

    [Fact]
    public async Task DeclinedPayment_KeepsOrderDraft_AndAllowsARetry()
    {
        var order = DraftOrderWithOneEspresso();
        var processor = new FakePaymentProcessor { Result = PaymentResult.Declined("Card declined.") };

        var error = await Assert.ThrowsAsync<OrderOperationException>(() => order.PayAsync(processor, "USD"));
        Assert.Contains("Card declined.", error.Message);
        Assert.IsType<DraftState>(order.State);
        Assert.Null(order.Payment);

        processor.Result = PaymentResult.Approved("TX-2");
        await order.PayAsync(processor, "USD");

        Assert.IsType<PaidState>(order.State);
        Assert.Equal("TX-2", order.Payment!.TransactionId);
    }

    [Fact]
    public async Task PayingAnEmptyOrder_IsRejected_BeforeAnyCharge()
    {
        var order = new Order(1);
        var processor = new FakePaymentProcessor();

        await Assert.ThrowsAsync<OrderOperationException>(() => order.PayAsync(processor, "USD"));

        Assert.Equal(0, processor.CallCount);
        Assert.IsType<DraftState>(order.State);
    }
}
