using CoffeeShop.Behavioral.State;
using CoffeeShop.Domain;

namespace CoffeeShop.Behavioral.Observer;

/// <summary>Accounting: silently counts revenue from every order that becomes Paid.</summary>
public sealed class SalesLedgerObserver : IOrderObserver
{
    public decimal TotalRevenue { get; private set; }
    public int PaidOrders { get; private set; }

    public void OnOrderStateChanged(OrderStateChanged change)
    {
        if (change.To == OrderStatus.Paid)
        {
            TotalRevenue += change.Total;
            PaidOrders++;
        }
    }
}
