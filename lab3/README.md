# Coffee Shop: Behavioral Design Patterns (Lab 3)

Console application in **C# / .NET 10**. It extends the Lab 2 project (structural patterns) with three
behavioral patterns that work together: **State**, **Command** and **Observer**.
Lab 2 patterns (Factory, Decorator, Adapter, Facade) are reused for the objects the new patterns operate on.

## Requirements

- .NET 10 SDK (same as Lab 2)

## Run

```bash
# narrated demo: every pattern in action with readable output
dotnet run --project src/CoffeeShop

# interactive menu: YOU choose the commands and subscribe/unsubscribe observers while it runs
dotnet run --project src/CoffeeShop -- --interactive

# the original Lab 2 checkout (Facade + Factory + Decorator + Adapter)
dotnet run --project src/CoffeeShop -- --lab2
```

Payments are simulated by an offline handler (`DemoPaymentGatewayHandler`); no real money moves.

## Test (one command)

```bash
dotnet test
```

## Project structure

```
src/CoffeeShop/
  Domain/                  Order (State context + Observer subject), ICoffee, results, events
  Creational/              Lab 2: ICoffeeFactory / CoffeeFactory
  Structural/              Lab 2: Decorator, Facade, Adapter
  Behavioral/
    State/                 IOrderState, OrderState (base), Draft/Paid/Preparing/Ready/Collected/Cancelled
    Command/               IOrderCommand, Add/Pay/Advance/Cancel commands, CommandHistory (invoker)
    Observer/              IOrderSubject, IOrderObserver, Barista/Customer/SalesLedger observers
  Client/                  composition helpers, ScriptedDemo, InteractiveConsole
  Infrastructure/          offline payment gateway used by the demo
tests/CoffeeShop.Tests/    xUnit tests (Behavioral/ = Lab 3, Structural/ = Lab 2)
REPORT.md                  report with diagrams, snippets and test descriptions
```
