using CoffeeShop.Domain;

namespace CoffeeShop.Structural.Facade;

public interface ICoffeeShop
{
    Task<OrderResult> PlaceOrderAsync(
        CoffeeOrderRequest request,
        CancellationToken cancellationToken = default);
}
