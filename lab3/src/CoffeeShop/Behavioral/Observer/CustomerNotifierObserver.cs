using CoffeeShop.Behavioral.State;
using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Observer;

/// <summary>Customer-facing messages (think: push notification or pager).</summary>
public sealed class CustomerNotifierObserver(TextWriter output) : IOrderObserver
{
    public void OnOrderStateChanged(OrderStateChanged change)
    {
        switch (change.To)
        {
            case OrderStatus.Ready:
                output.WriteLine($"    [Customer notifier] Order #{change.OrderId} is ready for pickup!");
                break;
            case OrderStatus.Cancelled:
                output.WriteLine($"    [Customer notifier] Order #{change.OrderId} was cancelled.");
                break;
        }
    }
}
