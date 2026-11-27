using System.Net;
using System.Text;
using System.Text.Json;
using CoffeeShop.Structural.Adapter;
using CoffeeShop.Tests.TestDoubles;

namespace CoffeeShop.Tests.Structural;

public sealed class AdapterTests
{
    [Fact]
    public async Task ChargeAsync_TranslatesDomainCallToHttpRequest_AndMapsApproval()
    {
        HttpMethod? capturedMethod = null;
        Uri? capturedUri = null;
        string? capturedBody = null;

        var handler = new StubHttpMessageHandler(async (request, cancellationToken) =>
        {
            capturedMethod = request.Method;
            capturedUri = request.RequestUri;
            capturedBody = await request.Content!.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"approved\":true,\"transactionId\":\"TX-123\",\"message\":\"Approved\"}",
                    Encoding.UTF8,
                    "application/json")
            };
        });

        using var client = new HttpClient(handler);
        var adapter = new HttpPaymentAdapter(client, new Uri("https://gateway.test/charges"));

        var result = await adapter.ChargeAsync(5.25m, "usd");

        Assert.Equal(HttpMethod.Post, capturedMethod);
        Assert.Equal(new Uri("https://gateway.test/charges"), capturedUri);
        Assert.True(result.IsSuccessful);
        Assert.Equal("TX-123", result.TransactionId);
        Assert.Equal("Approved", result.Message);

        using var json = JsonDocument.Parse(capturedBody!);
        Assert.Equal(5.25m, json.RootElement.GetProperty("amount").GetDecimal());
        Assert.Equal("USD", json.RootElement.GetProperty("currency").GetString());
    }

    [Fact]
    public async Task ChargeAsync_MapsGatewayDeclineToPaymentResult()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"approved\":false,\"transactionId\":null,\"message\":\"Insufficient funds\"}",
                    Encoding.UTF8,
                    "application/json")
            }));

        using var client = new HttpClient(handler);
        var adapter = new HttpPaymentAdapter(client, new Uri("https://gateway.test/charges"));

        var result = await adapter.ChargeAsync(10.00m, "EUR");

        Assert.False(result.IsSuccessful);
        Assert.Null(result.TransactionId);
        Assert.Equal("Insufficient funds", result.Message);
    }
}
