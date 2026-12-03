using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Observer;

/// <summary>Observer interface: anything that wants to hear about order state changes implements this.</summary>
public interface IOrderObserver
{
    void OnOrderStateChanged(OrderStateChanged change);
}
