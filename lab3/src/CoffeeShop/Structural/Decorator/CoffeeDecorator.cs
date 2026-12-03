using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Decorator;

public abstract class CoffeeDecorator : ICoffee
{
    protected CoffeeDecorator(ICoffee innerCoffee)
    {
        InnerCoffee = innerCoffee ?? throw new ArgumentNullException(nameof(innerCoffee));
    }

    protected ICoffee InnerCoffee { get; }

    public virtual string Name => InnerCoffee.Name;
    public virtual decimal Cost => InnerCoffee.Cost;
}
