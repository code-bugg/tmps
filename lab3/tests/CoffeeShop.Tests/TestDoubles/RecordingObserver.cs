using CoffeeShop.Behavioral.Observer;
using CoffeeShop.Domain;

namespace CoffeeShop.Tests.TestDoubles;

/// <summary>Observer test double: remembers every notification it receives.</summary>
internal sealed class RecordingObserver : IOrderObserver
{
    public List<OrderStateChanged> Received { get; } = [];

    public void OnOrderStateChanged(OrderStateChanged change) => Received.Add(change);
}
