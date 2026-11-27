using CoffeeShop.Creational;
using CoffeeShop.Domain;
using CoffeeShop.Infrastructure;
using CoffeeShop.Structural.Adapter;
using CoffeeShop.Structural.Decorator;
using CoffeeShop.Structural.Facade;

Console.WriteLine("=== Coffee Shop: Structural Design Patterns ===");
Console.WriteLine("Demo mode: payments are simulated; no real payment is made.");
Console.WriteLine();

// Composition root: concrete implementations are assembled here.
using var httpClient = new HttpClient(new DemoPaymentGatewayHandler());
IPaymentProcessor paymentAdapter = new HttpPaymentAdapter(
    httpClient,
    new Uri("https://demo-payment.local/charges"));

ICoffeeFactory coffeeFactory = new CoffeeFactory();
IEnumerable<ICoffeeAddon> addons =
[
    new MilkAddon(),
    new VanillaSyrupAddon()
];

ICoffeeShop coffeeShop = new CoffeeShopFacade(coffeeFactory, addons, paymentAdapter);

var order = new CoffeeOrderRequest(
    CoffeeKind.Latte,
    ["milk", "vanilla"],
    "USD");

var result = await coffeeShop.PlaceOrderAsync(order);

Console.WriteLine($"Order: {result.CoffeeName}");
Console.WriteLine($"Total: {result.Total:0.00} {result.Currency}");
Console.WriteLine($"Payment: {(result.IsSuccessful ? "APPROVED" : "DECLINED")}");
Console.WriteLine($"Message: {result.Payment.Message}");
if (result.Payment.TransactionId is not null)
{
    Console.WriteLine($"Transaction ID: {result.Payment.TransactionId}");
}

Console.WriteLine();
Console.WriteLine("Patterns used in this execution:");
Console.WriteLine("  Facade    - ICoffeeShop / CoffeeShopFacade");
Console.WriteLine("  Factory   - ICoffeeFactory / CoffeeFactory (from the creational-pattern lab)");
Console.WriteLine("  Decorator - MilkDecorator and VanillaSyrupDecorator");
Console.WriteLine("  Adapter   - HttpPaymentAdapter adapts HttpClient to IPaymentProcessor");
