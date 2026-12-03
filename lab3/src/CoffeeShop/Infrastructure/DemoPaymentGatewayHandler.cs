using System.Net;
using System.Text;

namespace CoffeeShop.Infrastructure;

/// <summary>
/// Offline demo endpoint. It simulates a payment provider and never charges real money.
/// </summary>
public sealed class DemoPaymentGatewayHandler : HttpMessageHandler
{
    private int _transactionNumber;

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Post)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.MethodNotAllowed));
        }

        var transactionId = $"DEMO-{Interlocked.Increment(ref _transactionNumber):D4}";
        const string responseJson = """
            {
              "approved": true,
              "transactionId": "PLACEHOLDER",
              "message": "Approved by the simulated payment gateway."
            }
            """;
        var json = responseJson.Replace("PLACEHOLDER", transactionId, StringComparison.Ordinal);

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }
}
