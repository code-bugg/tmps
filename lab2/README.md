# Coffee Shop — Structural Design Patterns (C#)

A .NET 8 console application demonstrating three interacting structural design patterns:

- **Adapter** — `HttpPaymentAdapter` converts the application's `IPaymentProcessor.ChargeAsync` contract into an HTTP request using the unchanged .NET `HttpClient` API.
- **Decorator** — `MilkDecorator` and `VanillaSyrupDecorator` add responsibilities and cost to an `ICoffee` object at runtime. They can be stacked in any order.
- **Facade** — `CoffeeShopFacade` exposes one `PlaceOrderAsync` operation and coordinates coffee creation, add-on decoration, and payment.

The project also reuses the **Factory** creational pattern through `ICoffeeFactory` and `CoffeeFactory`, as required by the lab.

## Requirements

- .NET 10 SDK
- Internet access on the first test run if the xUnit NuGet packages are not already cached

## Run the demo

From the solution directory:

```bash
dotnet run --project src/CoffeeShop/CoffeeShop.csproj
```

The payment gateway is simulated by `DemoPaymentGatewayHandler`. The demo does not contact a real payment service and does not charge money.

## Run unit tests

```bash
dotnet test
```

The tests include at least two tests for each structural pattern:

- Decorator: price/name change and order-independent stacking.
- Adapter: HTTP request translation/approval mapping and decline mapping.
- Facade: end-to-end orchestration/price and declined-payment handling (plus unknown add-on validation).

## Extend the project

To add a new coffee add-on without changing `CoffeeShopFacade`:

1. Add a new class derived from `CoffeeDecorator`.
2. Add an `ICoffeeAddon` implementation that creates the new decorator.
3. Register that add-on in the `addons` collection in `Program.cs`.

To use a different payment provider, implement `IPaymentProcessor` with another adapter and pass it to `CoffeeShopFacade`. The facade and client remain unchanged.

See [`REPORT.md`](REPORT.md) for the domain description, class diagrams, pattern roles, test evidence and conclusions.
