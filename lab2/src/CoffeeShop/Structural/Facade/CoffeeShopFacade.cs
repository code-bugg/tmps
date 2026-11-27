using CoffeeShop.Creational;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;
using CoffeeShop.Structural.Decorator;

namespace CoffeeShop.Structural.Facade;

/// <summary>
/// Provides one simple checkout operation over coffee creation, add-on decoration,
/// and payment processing subsystems.
/// </summary>
public sealed class CoffeeShopFacade : ICoffeeShop
{
    private readonly ICoffeeFactory _coffeeFactory;
    private readonly IReadOnlyDictionary<string, ICoffeeAddon> _addons;
    private readonly IPaymentProcessor _paymentProcessor;

    public CoffeeShopFacade(
        ICoffeeFactory coffeeFactory,
        IEnumerable<ICoffeeAddon> addons,
        IPaymentProcessor paymentProcessor)
    {
        _coffeeFactory = coffeeFactory ?? throw new ArgumentNullException(nameof(coffeeFactory));
        _paymentProcessor = paymentProcessor ?? throw new ArgumentNullException(nameof(paymentProcessor));
        ArgumentNullException.ThrowIfNull(addons);

        var addonMap = new Dictionary<string, ICoffeeAddon>(StringComparer.OrdinalIgnoreCase);
        foreach (var addon in addons)
        {
            ArgumentNullException.ThrowIfNull(addon);
            ArgumentException.ThrowIfNullOrWhiteSpace(addon.Code);

            if (!addonMap.TryAdd(addon.Code, addon))
            {
                throw new ArgumentException($"Duplicate add-on code: '{addon.Code}'.", nameof(addons));
            }
        }

        _addons = addonMap;
    }

    public async Task<OrderResult> PlaceOrderAsync(
        CoffeeOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Addons);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Currency);

        if (request.Currency.Length != 3)
        {
            throw new ArgumentException("Currency must be a three-letter code, such as USD or EUR.", nameof(request));
        }

        // Factory creates the base component. Each selected add-on wraps it with a decorator.
        ICoffee coffee = _coffeeFactory.Create(request.Coffee);

        foreach (var addonCode in request.Addons)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(addonCode);

            if (!_addons.TryGetValue(addonCode, out var addon))
            {
                throw new ArgumentException($"Unknown coffee add-on: '{addonCode}'.", nameof(request));
            }

            coffee = addon.Apply(coffee);
        }

        // The facade talks only to the target abstraction; the adapter handles HTTP details.
        var payment = await _paymentProcessor.ChargeAsync(
            coffee.Cost,
            request.Currency.ToUpperInvariant(),
            cancellationToken);

        return new OrderResult(coffee.Name, coffee.Cost, request.Currency.ToUpperInvariant(), payment);
    }
}
