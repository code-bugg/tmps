using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Decorator;

public sealed class VanillaSyrupDecorator(ICoffee innerCoffee) : CoffeeDecorator(innerCoffee)
{
    public override string Name => $"{base.Name} + vanilla syrup";
    public override decimal Cost => base.Cost + 0.75m;
}
