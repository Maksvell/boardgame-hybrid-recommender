using AutoMapper;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IOrderServices;
using Stripe;
using Stripe.Checkout;

namespace BusinessLogicLayer.Services.OrderServices;

public class CheckoutService(IMapper mapper, StripeClient stripeClient) : ICheckoutService
{
    public async Task<Session> CreateCheckoutSessionAsync(GetOrderDto orderDto)
    {
        try
        {
            var service = new SessionService(stripeClient);

            var checkoutSessionDto = mapper.Map<CheckoutSessionDto>(orderDto);

            var lineItems = checkoutSessionDto.Items.Select(item => new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(item.Price * Constants.AMOUNT_OF_CENTS_IN_DOLLAR),
                    Currency = checkoutSessionDto.Currency,
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = item.Name
                    }
                },
                Quantity = item.Quantity
            }).ToList();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = [Constants.PAYMENT_METHOD_CARD],
                LineItems = lineItems,
                Mode = Constants.MODE_PAYMENT,
                SuccessUrl = Constants.SUCCESS_URL,
                CancelUrl = Constants.CANCEL_URL,
            };

            return await service.CreateAsync(options);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"An error occurred while creating checkout: {ex.Message}", ex);
        }
    }
}