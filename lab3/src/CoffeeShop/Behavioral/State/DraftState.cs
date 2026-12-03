using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Behavioral.State;

/// <summary>The customer is still building the order. Draft -> Paid, or Draft -> Cancelled.</summary>
public sealed class DraftState : OrderState
{
    public override string Name => OrderStatus.Draft;

    public override void AddItem(Order order, ICoffee coffee) => order.AppendItem(coffee);

    public override void RemoveItem(Order order, ICoffee coffee)
    {
        if (!order.DetachItem(coffee))
        {
            throw new OrderOperationException("That item is not part of the order.");
        }
    }

    public override async Task PayAsync(
        Order order,
        IPaymentProcessor processor,
        string currency,
        CancellationToken cancellationToken)
    {
        if (order.Items.Count == 0)
        {
            throw new OrderOperationException("Cannot pay for an empty order.");
        }

        // IPaymentProcessor is the Adapter target from Lab 2: the state does not know about HTTP.
        var payment = await processor.ChargeAsync(order.Total, currency, cancellationToken);

        if (!payment.IsSuccessful)
        {
            // The order stays Draft, so the customer can retry or cancel.
            throw new OrderOperationException($"Payment declined: {payment.Message}");
        }

        order.RecordPayment(payment);
        order.TransitionTo(new PaidState());
    }

    public override void Cancel(Order order) => order.TransitionTo(new CancelledState());
}
