using CoffeeShop.Domain;

namespace CoffeeShop.Creational;

public sealed class CoffeeFactory : ICoffeeFactory
{
    public ICoffee Create(CoffeeKind kind) => kind switch
    {
        CoffeeKind.Espresso => new Espresso(),
        CoffeeKind.Latte => new Latte(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown coffee type.")
    };
}
