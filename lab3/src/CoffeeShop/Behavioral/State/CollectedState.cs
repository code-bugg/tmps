namespace CoffeeShop.Behavioral.State;

/// <summary>Terminal state: the customer has the drinks. Nothing is allowed any more.</summary>
public sealed class CollectedState : OrderState
{
    public override string Name => OrderStatus.Collected;
}
