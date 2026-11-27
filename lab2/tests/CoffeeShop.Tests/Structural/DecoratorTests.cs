using CoffeeShop.Domain;
using CoffeeShop.Structural.Decorator;

namespace CoffeeShop.Tests.Structural;

public sealed class DecoratorTests
{
    [Fact]
    public void MilkDecorator_AddsMilkAndIncreasesPrice()
    {
        ICoffee coffee = new MilkDecorator(new Espresso());

        Assert.Equal("Espresso + milk", coffee.Name);
        Assert.Equal(3.50m, coffee.Cost);
    }

    [Fact]
    public void Decorators_CanBeStackedInEitherOrder_WithSameFinalPrice()
    {
        ICoffee milkThenVanilla = new VanillaSyrupDecorator(new MilkDecorator(new Espresso()));
        ICoffee vanillaThenMilk = new MilkDecorator(new VanillaSyrupDecorator(new Espresso()));

        Assert.Equal(4.25m, milkThenVanilla.Cost);
        Assert.Equal(milkThenVanilla.Cost, vanillaThenMilk.Cost);
        Assert.Contains("milk", milkThenVanilla.Name);
        Assert.Contains("vanilla syrup", milkThenVanilla.Name);
        Assert.Contains("milk", vanillaThenMilk.Name);
        Assert.Contains("vanilla syrup", vanillaThenMilk.Name);
    }
}
