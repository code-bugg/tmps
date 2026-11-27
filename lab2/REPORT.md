# Laboratory Work No. 2 — Structural Design Patterns

## 1. Domain description

The application models a small coffee-shop checkout. A customer selects a base coffee, optionally adds toppings, and pays for the resulting order. The console client uses one checkout operation and receives an order result containing the coffee description, final price, currency, and payment result. The payment endpoint is simulated locally so the demonstration is safe to run and does not require real credentials or charge money.

The project reuses the **Factory** creational pattern from the previous laboratory work: `CoffeeFactory` creates the requested base coffee. The three structural patterns implemented for this laboratory are **Decorator**, **Adapter**, and **Facade**.

## 2. Pattern interaction

A single execution path uses all three structural patterns:

```text
Console client
    -> ICoffeeShop / CoffeeShopFacade                 (Facade)
        -> ICoffeeFactory / CoffeeFactory             (Factory)
        -> ICoffeeAddon implementations
            -> MilkDecorator / VanillaSyrupDecorator  (Decorator)
        -> IPaymentProcessor
            -> HttpPaymentAdapter                     (Adapter)
                -> HttpClient                          (.NET public API)
                -> simulated payment endpoint
```

The client depends on `ICoffeeShop`, while the facade depends on abstractions (`ICoffeeFactory`, `ICoffeeAddon`, and `IPaymentProcessor`) rather than concrete implementation classes. The concrete objects are assembled in `Program.cs`.

## 3. Decorator pattern

### Intent and problem solved

Decorator adds responsibilities to an individual object at runtime by wrapping it. It avoids creating a separate subclass for every possible combination of coffee and toppings. For example, milk and vanilla syrup can be added independently and stacked in either order.

### Class roles

- **Component:** `ICoffee` defines `Name` and `Cost`.
- **Concrete components:** `Espresso` and `Latte`.
- **Base decorator:** `CoffeeDecorator` holds another `ICoffee` and delegates the base properties.
- **Concrete decorators:** `MilkDecorator` and `VanillaSyrupDecorator` add a description and surcharge.
- **Extension registration:** `MilkAddon` and `VanillaSyrupAddon` expose the decorators through `ICoffeeAddon`, allowing the facade to select add-ons by code.

### Class diagram

```mermaid
classDiagram
    class ICoffee {
        <<interface>>
        +Name string
        +Cost decimal
    }
    class Espresso
    class Latte
    class CoffeeDecorator {
        <<abstract>>
        #InnerCoffee ICoffee
        +Name string
        +Cost decimal
    }
    class MilkDecorator {
        +Name string
        +Cost decimal
    }
    class VanillaSyrupDecorator {
        +Name string
        +Cost decimal
    }
    class ICoffeeAddon {
        <<interface>>
        +Code string
        +Apply(coffee) ICoffee
    }
    class MilkAddon
    class VanillaSyrupAddon
    ICoffee <|.. Espresso
    ICoffee <|.. Latte
    ICoffee <|.. CoffeeDecorator
    CoffeeDecorator <|-- MilkDecorator
    CoffeeDecorator <|-- VanillaSyrupDecorator
    CoffeeDecorator o--> ICoffee : wraps
    ICoffeeAddon <|.. MilkAddon
    ICoffeeAddon <|.. VanillaSyrupAddon
    MilkAddon ..> MilkDecorator : creates
    VanillaSyrupAddon ..> VanillaSyrupDecorator : creates
```

### Code snippet

```csharp
public abstract class CoffeeDecorator : ICoffee
{
    protected CoffeeDecorator(ICoffee innerCoffee)
    {
        InnerCoffee = innerCoffee ?? throw new ArgumentNullException(nameof(innerCoffee));
    }

    protected ICoffee InnerCoffee { get; }
    public virtual string Name => InnerCoffee.Name;
    public virtual decimal Cost => InnerCoffee.Cost;
}

public sealed class MilkDecorator(ICoffee innerCoffee) : CoffeeDecorator(innerCoffee)
{
    public override string Name => $"{base.Name} + milk";
    public override decimal Cost => base.Cost + 0.50m;
}
```

The decorator preserves the `ICoffee` interface and delegates to the wrapped object before adding its own behavior. More decorators can be nested without changing `Espresso`, `Latte`, or the existing decorators.

### Unit tests

- `MilkDecorator_AddsMilkAndIncreasesPrice` checks that wrapping an espresso adds the milk description and the expected surcharge.
- `Decorators_CanBeStackedInEitherOrder_WithSameFinalPrice` checks both stacking orders and verifies that the final price is the same and both toppings remain represented.

Run the tests with `dotnet test` from the solution root. The test runner output provides the pass/fail evidence.

## 4. Adapter pattern

### Intent and problem solved

Adapter converts one interface into another interface expected by the client. The coffee-shop application expects a domain-level `IPaymentProcessor`, but the .NET HTTP client exposes request/response operations through `HttpClient`. `HttpPaymentAdapter` translates between these interfaces: it serializes the payment amount and currency into JSON, sends an HTTP POST, and maps the provider response to `PaymentResult`.

The adaptee is the unchanged .NET `System.Net.Http.HttpClient` public API. The adapter does not modify that library; it wraps and uses it.

### Class roles

- **Target:** `IPaymentProcessor`.
- **Adapter:** `HttpPaymentAdapter`.
- **Adaptee:** `System.Net.Http.HttpClient`.
- **Client:** `CoffeeShopFacade`, which calls only `IPaymentProcessor.ChargeAsync`.

### Class diagram

```mermaid
classDiagram
    class IPaymentProcessor {
        <<interface>>
        +ChargeAsync(amount, currency, cancellationToken) Task~PaymentResult~
    }
    class HttpPaymentAdapter {
        -httpClient HttpClient
        -endpoint Uri
        +ChargeAsync(amount, currency, cancellationToken) Task~PaymentResult~
    }
    class HttpClient {
        <<.NET public API>>
        +SendAsync(request, cancellationToken)
    }
    class CoffeeShopFacade
    IPaymentProcessor <|.. HttpPaymentAdapter
    HttpPaymentAdapter --> HttpClient : wraps and translates
    CoffeeShopFacade --> IPaymentProcessor : uses target
```

### Code snippet

```csharp
var payload = new GatewayChargeRequest(amount, currency.ToUpperInvariant());
var json = JsonSerializer.Serialize(payload, JsonOptions);
using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
{
    Content = new StringContent(json, Encoding.UTF8, "application/json")
};
using var response = await _httpClient.SendAsync(request, cancellationToken);

if (!response.IsSuccessStatusCode)
    return PaymentResult.Declined($"Payment gateway returned HTTP {(int)response.StatusCode}.");

await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
var gatewayResponse = await JsonSerializer.DeserializeAsync<GatewayChargeResponse>(
    stream, JsonOptions, cancellationToken);
```

The adapter converts the simple payment method call into the HTTP protocol and translates the response back into a domain result. The rest of the application does not need to know about URLs, HTTP messages, or JSON DTOs.

### Unit tests

- `ChargeAsync_TranslatesDomainCallToHttpRequest_AndMapsApproval` checks the HTTP method, endpoint, serialized amount/currency, and mapping of an approved response.
- `ChargeAsync_MapsGatewayDeclineToPaymentResult` checks that a declined gateway response becomes an unsuccessful `PaymentResult` with the provider's message.

The tests use a stub `HttpMessageHandler`, so they do not require a real payment service or network access.

## 5. Facade pattern

### Intent and problem solved

Facade provides one simple interface to a subsystem that contains several collaborating parts. A client should not have to create coffee, find and apply each add-on decorator, translate payment operations, and interpret the payment result itself. `CoffeeShopFacade.PlaceOrderAsync` coordinates these steps.

### Class roles

- **Facade interface:** `ICoffeeShop`.
- **Facade implementation:** `CoffeeShopFacade`.
- **Subsystems:** `ICoffeeFactory`, `ICoffeeAddon` implementations and `IPaymentProcessor`.
- **Client:** `Program.cs`, which depends on `ICoffeeShop`.

### Class diagram

```mermaid
classDiagram
    class ICoffeeShop {
        <<interface>>
        +PlaceOrderAsync(request, cancellationToken) Task~OrderResult~
    }
    class CoffeeShopFacade {
        -coffeeFactory ICoffeeFactory
        -addons IReadOnlyDictionary
        -paymentProcessor IPaymentProcessor
        +PlaceOrderAsync(request, cancellationToken) Task~OrderResult~
    }
    class ICoffeeFactory {
        <<interface>>
        +Create(kind) ICoffee
    }
    class ICoffeeAddon {
        <<interface>>
        +Code string
        +Apply(coffee) ICoffee
    }
    class IPaymentProcessor {
        <<interface>>
        +ChargeAsync(amount, currency, cancellationToken) Task~PaymentResult~
    }
    ICoffeeShop <|.. CoffeeShopFacade
    CoffeeShopFacade --> ICoffeeFactory
    CoffeeShopFacade --> ICoffeeAddon
    CoffeeShopFacade --> IPaymentProcessor
```

### Code snippet

```csharp
ICoffee coffee = _coffeeFactory.Create(request.Coffee);
foreach (var addonCode in request.Addons)
{
    if (!_addons.TryGetValue(addonCode, out var addon))
        throw new ArgumentException($"Unknown coffee add-on: '{addonCode}'.", nameof(request));

    coffee = addon.Apply(coffee);
}

var payment = await _paymentProcessor.ChargeAsync(
    coffee.Cost, request.Currency.ToUpperInvariant(), cancellationToken);
return new OrderResult(coffee.Name, coffee.Cost,
    request.Currency.ToUpperInvariant(), payment);
```

This method centralizes the checkout sequence while delegating object creation, optional features, and payment processing to separate abstractions. A new add-on can be introduced by adding a decorator and an `ICoffeeAddon` implementation, then registering it in the composition root; `CoffeeShopFacade` does not need to change.

### Unit tests

- `PlaceOrderAsync_ComposesAddons_AndChargesDecoratedPrice` checks that the facade creates a latte, applies the requested decorators, and sends the decorated total to the payment abstraction.
- `PlaceOrderAsync_WhenPaymentIsDeclined_ReturnsUnsuccessfulOrder` checks that payment failure is represented in the result rather than being reported as a successful order.
- `PlaceOrderAsync_RejectsUnknownAddonCode` checks validation of unsupported add-on codes.

## 6. Open for extension

The checkout facade uses interfaces rather than directly constructing add-ons or payment providers. To add another topping, create a decorator and a matching `ICoffeeAddon` implementation, then register it in `Program.cs`. Existing decorator classes and `CoffeeShopFacade` remain unchanged. To integrate another payment API, create a new class implementing `IPaymentProcessor` and pass it to the facade. The client-facing `ICoffeeShop` contract remains unchanged.

The base coffee `CoffeeFactory` currently supports the two types required for the demo. Adding a new base coffee requires extending the factory's creation mapping; this does not affect the structural-pattern extension points described above.

## 7. Conclusions

The most important design decision was keeping the checkout client independent of the concrete coffee, topping, and payment implementations. The Facade makes the checkout operation simple, Decorator allows optional features to be combined dynamically, and Adapter isolates HTTP-specific details from the domain. The patterns are not isolated demonstrations: the facade's order path creates a coffee, decorates it, and sends the final price through the adapter. In a production system, the simulated payment handler would be replaced by an adapter for a real provider, with credentials and error handling supplied through secure configuration.
