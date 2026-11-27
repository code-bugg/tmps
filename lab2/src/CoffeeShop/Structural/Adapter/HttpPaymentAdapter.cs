using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Adapter;

/// <summary>
/// Adapts the .NET HttpClient API to the application's IPaymentProcessor contract.
/// HttpClient is a public .NET API and is used without modification.
/// </summary>
public sealed class HttpPaymentAdapter : IPaymentProcessor
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly Uri _endpoint;

    public HttpPaymentAdapter(HttpClient httpClient, Uri endpoint)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _endpoint = endpoint ?? throw new ArgumentNullException(nameof(endpoint));

        if (!_endpoint.IsAbsoluteUri)
        {
            throw new ArgumentException("The payment endpoint must be an absolute URI.", nameof(endpoint));
        }
    }

    public async Task<PaymentResult> ChargeAsync(
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be greater than zero.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        var payload = new GatewayChargeRequest(amount, currency.ToUpperInvariant());
        var json = JsonSerializer.Serialize(payload, JsonOptions);

        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return PaymentResult.Declined(
                $"Payment gateway returned HTTP {(int)response.StatusCode} ({response.StatusCode}).");
        }

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var gatewayResponse = await JsonSerializer.DeserializeAsync<GatewayChargeResponse>(
            responseStream,
            JsonOptions,
            cancellationToken);

        if (gatewayResponse is null)
        {
            return PaymentResult.Declined("Payment gateway returned an empty response.");
        }

        if (!gatewayResponse.Approved)
        {
            return PaymentResult.Declined(gatewayResponse.Message ?? "Payment was declined.");
        }

        if (string.IsNullOrWhiteSpace(gatewayResponse.TransactionId))
        {
            return PaymentResult.Declined("Gateway approved the payment but did not return a transaction ID.");
        }

        return PaymentResult.Approved(
            gatewayResponse.TransactionId,
            gatewayResponse.Message ?? "Payment approved.");
    }

    private sealed record GatewayChargeRequest(
        [property: JsonPropertyName("amount")] decimal Amount,
        [property: JsonPropertyName("currency")] string Currency);

    private sealed record GatewayChargeResponse(
        [property: JsonPropertyName("approved")] bool Approved,
        [property: JsonPropertyName("transactionId")] string? TransactionId,
        [property: JsonPropertyName("message")] string? Message);
}
