using CoffeeShop.Creational;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Decorator;
using CoffeeShop.Structural.Facade;
using CoffeeShop.Tests.TestDoubles;

namespace CoffeeShop.Tests.Structural;

public sealed class FacadeTests
{
    [Fact]
    public async Task PlaceOrderAsync_ComposesAddons_AndChargesDecoratedPrice()
    {
        var payment = new FakePaymentProcessor();
        ICoffeeShop coffeeShop = new CoffeeShopFacade(
            new CoffeeFactory(),
            [new MilkAddon(), new VanillaSyrupAddon()],
            payment);

        var result = await coffeeShop.PlaceOrderAsync(
            new CoffeeOrderRequest(CoffeeKind.Latte, ["milk", "vanilla"], "usd"));

        Assert.True(result.IsSuccessful);
        Assert.Equal("Latte + milk + vanilla syrup", result.CoffeeName);
        Assert.Equal(5.25m, result.Total);
        Assert.Equal(5.25m, payment.LastAmount);
        Assert.Equal("USD", payment.LastCurrency);
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenPaymentIsDeclined_ReturnsUnsuccessfulOrder()
    {
        var payment = new FakePaymentProcessor
        {
            Result = PaymentResult.Declined("Card declined.")
        };
        ICoffeeShop coffeeShop = new CoffeeShopFacade(
            new CoffeeFactory(),
            [new MilkAddon(), new VanillaSyrupAddon()],
            payment);

        var result = await coffeeShop.PlaceOrderAsync(
            new CoffeeOrderRequest(CoffeeKind.Espresso, ["milk"], "EUR"));

        Assert.False(result.IsSuccessful);
        Assert.Equal(3.50m, result.Total);
        Assert.Equal("Card declined.", result.Payment.Message);
        Assert.Null(result.Payment.TransactionId);
    }

    [Fact]
    public async Task PlaceOrderAsync_RejectsUnknownAddonCode()
    {
        ICoffeeShop coffeeShop = new CoffeeShopFacade(
            new CoffeeFactory(),
            [new MilkAddon()],
            new FakePaymentProcessor());

        await Assert.ThrowsAsync<ArgumentException>(() => coffeeShop.PlaceOrderAsync(
            new CoffeeOrderRequest(CoffeeKind.Espresso, ["caramel"], "USD")));
    }
}
