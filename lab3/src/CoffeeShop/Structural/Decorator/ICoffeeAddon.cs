using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Decorator;

// Each add-on is an extension point that applies one concrete CoffeeDecorator.
public interface ICoffeeAddon
{
    string Code { get; }
    ICoffee Apply(ICoffee coffee);
}
