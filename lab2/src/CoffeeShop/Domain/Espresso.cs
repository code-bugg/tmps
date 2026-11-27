namespace CoffeeShop.Domain;

public sealed class Espresso : ICoffee
{
    public string Name => "Espresso";
    public decimal Cost => 3.00m;
}
