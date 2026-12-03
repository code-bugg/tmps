using CoffeeShop.Creational;
using CoffeeShop.Domain;
using CoffeeShop.Structural.Decorator;

namespace CoffeeShop.Client;

/// <summary>
/// Reuses Lab 2 to produce the items an order contains:
/// ICoffeeFactory (Factory) creates the base drink, each ICoffeeAddon wraps it in a Decorator.
/// </summary>
public sealed class CoffeeBuilder
{
    private readonly ICoffeeFactory _factory;
    private readonly IReadOnlyDictionary<string, ICoffeeAddon> _addons;

    public CoffeeBuilder(ICoffeeFactory factory, IEnumerable<ICoffeeAddon> addons)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        ArgumentNullException.ThrowIfNull(addons);
        _addons = addons.ToDictionary(addon => addon.Code, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<string> AddonCodes => _addons.Keys.ToList();

    public ICoffee Build(CoffeeKind kind, IEnumerable<string> addonCodes)
    {
        var coffee = _factory.Create(kind);

        foreach (var code in addonCodes)
        {
            if (!_addons.TryGetValue(code, out var addon))
            {
                throw new ArgumentException($"Unknown add-on '{code}'. Available: {string.Join(", ", AddonCodes)}.");
            }

            coffee = addon.Apply(coffee);
        }

        return coffee;
    }
}
