using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.State;

/// <summary>The barista is making the drinks. Next: Ready.</summary>
public sealed class PreparingState : OrderState
{
    public override string Name => OrderStatus.Preparing;

    public override void Advance(Order order) => order.TransitionTo(new ReadyState());
}
