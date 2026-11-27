namespace CoffeeShop.Domain;

public sealed record OrderResult(
    string CoffeeName,
    decimal Total,
    string Currency,
    PaymentResult Payment)
{
    public bool IsSuccessful => Payment.IsSuccessful;
}
