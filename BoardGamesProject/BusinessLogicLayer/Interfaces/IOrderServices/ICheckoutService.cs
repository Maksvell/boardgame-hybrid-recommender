using BusinessLogicLayer.DTOs.Order;
using Stripe.Checkout;

namespace BusinessLogicLayer.Interfaces.IOrderServices;

public interface ICheckoutService
{
    Task<Session> CreateCheckoutSessionAsync(GetOrderDto orderDto);

    Task<int> ConfirmPaymentAsync(string sessionId, int userId);
}