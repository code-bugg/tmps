using CoffeeShop.Domain;

namespace CoffeeShop.Creational;

public interface ICoffeeFactory
{
    ICoffee Create(CoffeeKind kind);
}
