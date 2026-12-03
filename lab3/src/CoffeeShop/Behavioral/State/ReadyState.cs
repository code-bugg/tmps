using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.State;

/// <summary>The drinks wait at the counter. Next: Collected.</summary>
public sealed class ReadyState : OrderState
{
    public override string Name => OrderStatus.Ready;

    public override void Advance(Order order) => order.TransitionTo(new CollectedState());
}
