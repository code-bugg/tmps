namespace CoffeeShop.Domain;

public sealed record CoffeeOrderRequest(
    CoffeeKind Coffee,
    IReadOnlyCollection<string> Addons,
    string Currency);
