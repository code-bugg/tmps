using CoffeeShop.Client;
using CoffeeShop.Creational;
using CoffeeShop.Infrastructure;
using CoffeeShop.Structural.Adapter;
using CoffeeShop.Structural.Decorator;

// Usage:  dotnet run --project src/CoffeeShop [-- --interactive | --lab2]
//   (no argument)   narrated demo of State + Command + Observer working together
//   --interactive   menu-driven session where YOU choose commands and toggle observers
//   --lab2          the original structural-patterns checkout from Lab 2

// Composition root: the only place where concrete implementations are chosen.
using var httpClient = new HttpClient(new DemoPaymentGatewayHandler());
IPaymentProcessor payments = new HttpPaymentAdapter(
    httpClient,
    new Uri("https://demo-payment.local/charges"));

var coffees = new CoffeeBuilder(
    new CoffeeFactory(),
    [new MilkAddon(), new VanillaSyrupAddon()]);

Console.WriteLine("=== Coffee Shop: Behavioral Design Patterns (State + Command + Observer) ===");
Console.WriteLine("Demo mode: payments are simulated; no real payment is made.");

if (args.Contains("--lab2"))
{
    await Lab2Demo.RunAsync(Console.Out, payments);
}
else if (args.Contains("--interactive"))
{
    await new InteractiveConsole(Console.In, Console.Out, coffees, payments).RunAsync();
}
else
{
    await new ScriptedDemo(Console.Out, coffees, payments).RunAsync();
}
