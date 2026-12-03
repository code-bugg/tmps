namespace CoffeeShop.Behavioral.State;

/// <summary>Terminal state: the order was cancelled before payment. Nothing is allowed any more.</summary>
public sealed class CancelledState : OrderState
{
    public override string Name => OrderStatus.Cancelled;
}
