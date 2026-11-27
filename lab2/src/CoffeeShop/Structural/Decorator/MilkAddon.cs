using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Decorator;

public sealed class MilkAddon : ICoffeeAddon
{
    public string Code => "milk";

    public ICoffee Apply(ICoffee coffee) => new MilkDecorator(coffee);
}
