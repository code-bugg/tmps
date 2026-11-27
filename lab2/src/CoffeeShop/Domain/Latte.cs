namespace CoffeeShop.Domain;

public sealed class Latte : ICoffee
{
    public string Name => "Latte";
    public decimal Cost => 4.00m;
}
