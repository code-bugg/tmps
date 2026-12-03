namespace CoffeeShop.Domain;

/// <summary>
/// Thrown when an operation is not allowed for the order's current state
/// (for example paying an order that is already being prepared) or when it fails
/// for a business reason (for example a declined payment).
/// </summary>
public sealed class OrderOperationException(string message) : Exception(message);
