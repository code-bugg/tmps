using CoffeeShop.Creational;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;
using CoffeeShop.Structural.Decorator;
using CoffeeShop.Structural.Facade;

namespace CoffeeShop.Client;

/// <summary>The original Lab 2 one-shot checkout (Facade over Factory + Decorator + Adapter). Run with --lab2.</summary>
public static class Lab2Demo
{
    public static async Task RunAsync(TextWriter output, IPaymentProcessor payments)
    {
        output.WriteLine("=== Lab 2: structural patterns (Facade + Factory + Decorator + Adapter) ===");

        ICoffeeShop coffeeShop = new CoffeeShopFacade(
            new CoffeeFactory(),
            [new MilkAddon(), new VanillaSyrupAddon()],
            payments);

        var result = await coffeeShop.PlaceOrderAsync(
            new CoffeeOrderRequest(CoffeeKind.Latte, ["milk", "vanilla"], "USD"));

        output.WriteLine($"Order: {result.CoffeeName}");
        output.WriteLine($"Total: {result.Total:0.00} {result.Currency}");
        output.WriteLine($"Payment: {(result.IsSuccessful ? "APPROVED" : "DECLINED")} ({result.Payment.Message})");
    }
}
