using CoffeeShop.Domain;
using CoffeeShop.Structural.Adapter;

namespace CoffeeShop.Tests.TestDoubles;

internal sealed class FakePaymentProcessor : IPaymentProcessor
{
    public int CallCount { get; private set; }
    public decimal? LastAmount { get; private set; }
    public string? LastCurrency { get; private set; }
    public PaymentResult Result { get; set; } = PaymentResult.Approved("TEST-0001");

    public Task<PaymentResult> ChargeAsync(
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default)
    {
        CallCount++;
        LastAmount = amount;
        LastCurrency = currency;
        return Task.FromResult(Result);
    }
}
