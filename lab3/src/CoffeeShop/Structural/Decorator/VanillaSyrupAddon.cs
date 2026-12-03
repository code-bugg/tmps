using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Decorator;

public sealed class VanillaSyrupAddon : ICoffeeAddon
{
    public string Code => "vanilla";

    public ICoffee Apply(ICoffee coffee) => new VanillaSyrupDecorator(coffee);
}
