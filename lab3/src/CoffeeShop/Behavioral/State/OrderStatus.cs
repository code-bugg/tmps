namespace CoffeeShop.Behavioral.State;

/// <summary>Display names of the states. Observers use these labels, not the state classes.</summary>
public static class OrderStatus
{
    public const string Draft = "Draft";
    public const string Paid = "Paid";
    public const string Preparing = "Preparing";
    public const string Ready = "Ready";
    public const string Collected = "Collected";
    public const string Cancelled = "Cancelled";
}
