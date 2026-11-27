using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Decorator;

public sealed class MilkDecorator(ICoffee innerCoffee) : CoffeeDecorator(innerCoffee)
{
    public override string Name => $"{base.Name} + milk";
    public override decimal Cost => base.Cost + 0.50m;
}
