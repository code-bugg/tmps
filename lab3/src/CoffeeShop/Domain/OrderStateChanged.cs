namespace CoffeeShop.Domain;

/// <summary>
/// Immutable snapshot published to observers after every state transition.
/// It deliberately carries NO reference to the Order: observers cannot call back
/// into the subject, so a notification can never trigger an endless update loop.
/// </summary>
public sealed record OrderStateChanged(
    int OrderId,
    string From,
    string To,
    decimal Total,
    IReadOnlyList<string> ItemNames);
