using CoffeeShop.Behavioral.State;
using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Observer;

/// <summary>Kitchen screen: shows a ticket when an order is paid and when work starts.</summary>
public sealed class BaristaDisplayObserver(TextWriter output) : IOrderObserver
{
    public void OnOrderStateChanged(OrderStateChanged change)
    {
        switch (change.To)
        {
            case OrderStatus.Paid:
                output.WriteLine($"    [Barista display] NEW TICKET #{change.OrderId}: {string.Join(" | ", change.ItemNames)}");
                break;
            case OrderStatus.Preparing:
                output.WriteLine($"    [Barista display] #{change.OrderId} is being prepared");
                break;
        }
    }
}
