using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.State;

/// <summary>The payment was approved; the barista has not started yet. Next: Preparing.</summary>
public sealed class PaidState : OrderState
{
    public override string Name => OrderStatus.Paid;

    public override void Advance(Order order) => order.TransitionTo(new PreparingState());
}
