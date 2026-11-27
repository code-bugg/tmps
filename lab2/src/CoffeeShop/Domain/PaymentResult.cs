namespace CoffeeShop.Domain;

public sealed record PaymentResult(
    bool IsSuccessful,
    string? TransactionId,
    string Message)
{
    public static PaymentResult Approved(string transactionId, string message = "Payment approved.") =>
        new(true, transactionId, message);

    public static PaymentResult Declined(string message) =>
        new(false, null, message);
}
