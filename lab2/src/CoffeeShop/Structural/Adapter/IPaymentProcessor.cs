using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Adapter;

// Target interface expected by the coffee-shop application.
public interface IPaymentProcessor
{
    Task<PaymentResult> ChargeAsync(
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default);
}
