using CoffeeShop.Behavioral.Observer;
using CoffeeShop.Domain;
using CoffeeShop.Tests.TestDoubles;

namespace CoffeeShop.Tests.Behavioral;

public sealed class ObserverTests
{
    private static Order OrderWithOneEspresso()
    {
        var order = new Order(5);
        order.AddItem(new Espresso());
        return order;
    }

    [Fact]
    public void AllSubscribedObservers_AreNotified_WithTheTransitionDetails()
    {
        var order = OrderWithOneEspresso();
        var first = new RecordingObserver();
        var second = new RecordingObserver();
        order.Attach(first);
        order.Attach(second);

        order.Cancel();

        foreach (var observer in new[] { first, second })
        {
            var change = Assert.Single(observer.Received);
            Assert.Equal(5, change.OrderId);
            Assert.Equal("Draft", change.From);
            Assert.Equal("Cancelled", change.To);
            Assert.Equal(3.00m, change.Total);
            Assert.Equal(new[] { "Espresso" }, change.ItemNames);
        }
    }

    [Fact]
    public void UnsubscribedObserver_IsNoLongerNotified()
    {
        var order = OrderWithOneEspresso();
        var stays = new RecordingObserver();
        var leaves = new RecordingObserver();
        order.Attach(stays);
        order.Attach(leaves);

        Assert.True(order.Detach(leaves));
        order.Cancel();

        Assert.Single(stays.Received);
        Assert.Empty(leaves.Received);
        Assert.False(order.Detach(leaves)); // already gone
    }

    [Fact]
    public void AttachingTheSameObserverTwice_NotifiesItOnlyOnce()
    {
        var order = OrderWithOneEspresso();
        var observer = new RecordingObserver();

        order.Attach(observer);
        order.Attach(observer);
        order.Cancel();

        Assert.Single(observer.Received);
    }

    [Fact]
    public void ObserverCanUnsubscribeItself_WhileBeingNotified_WithoutSkippingOthers()
    {
        var order = OrderWithOneEspresso();
        var selfRemoving = new SelfRemovingObserver(order);
        var other = new RecordingObserver();
        order.Attach(selfRemoving);
        order.Attach(other);

        order.Cancel();

        Assert.Equal(1, selfRemoving.Calls);
        Assert.Single(other.Received);
        Assert.False(order.Detach(selfRemoving)); // it removed itself during the notification
    }

    [Fact]
    public async Task SalesLedger_CountsRevenueOnlyForOrdersThatBecomePaid()
    {
        var ledger = new SalesLedgerObserver();

        var paid = OrderWithOneEspresso();
        paid.Attach(ledger);
        await paid.PayAsync(new FakePaymentProcessor(), "USD");
        paid.Advance(); // later transitions must not be counted again

        var cancelled = OrderWithOneEspresso();
        cancelled.Attach(ledger);
        cancelled.Cancel();

        Assert.Equal(1, ledger.PaidOrders);
        Assert.Equal(3.00m, ledger.TotalRevenue);
    }

    private sealed class SelfRemovingObserver(Order order) : IOrderObserver
    {
        public int Calls { get; private set; }

        public void OnOrderStateChanged(OrderStateChanged change)
        {
            Calls++;
            order.Detach(this);
        }
    }
}
