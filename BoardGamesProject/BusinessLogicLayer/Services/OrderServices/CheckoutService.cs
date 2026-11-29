using AutoMapper;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.Enums;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IOrderServices;
using DataAccessLayer.Data;
// псевдонім: у Stripe.net є власні типи з подібними назвами
using OrderEntity = DataAccessLayer.Entities.Order;
using DataAccessLayer.Interfaces;
using Stripe;
using Stripe.Checkout;

namespace BusinessLogicLayer.Services.OrderServices;

public class CheckoutService(IMapper mapper, StripeClient stripeClient, IUnitOfWork<DataContext> unitOfWork) : ICheckoutService
{
    private const string ORDER_ID_KEY = "orderId";
    private const string PAYMENT_STATUS_PAID = "paid";

    private readonly IRepository<OrderEntity> orderRepo = unitOfWork.GetRepository<OrderEntity>(false);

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
                // Stripe підставляє ідентифікатор сесії, за яким клієнт потім підтверджує оплату
                SuccessUrl = Constants.SUCCESS_URL + "?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = Constants.CANCEL_URL,
                Metadata = new Dictionary<string, string> { [ORDER_ID_KEY] = orderDto.Id.ToString() }
            };

            return await service.CreateAsync(options);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"An error occurred while creating checkout: {ex.Message}", ex);
        }
    }

    public async Task<int> ConfirmPaymentAsync(string sessionId, int userId)
    {
        Session session;

        try
        {
            session = await new SessionService(stripeClient).GetAsync(sessionId);
        }
        catch (StripeException)
        {
            throw new PaymentNotConfirmedException(sessionId);
        }

        if (session.PaymentStatus != PAYMENT_STATUS_PAID ||
            session.Metadata == null ||
            !session.Metadata.TryGetValue(ORDER_ID_KEY, out var orderIdValue) ||
            !int.TryParse(orderIdValue, out var orderId))
        {
            throw new PaymentNotConfirmedException(sessionId);
        }

        var order = await orderRepo.GetByIdAsync(orderId) ?? throw new ObjectNotFoundException(typeof(OrderEntity));

        // сесію може підтвердити лише власник замовлення, а сума оплати має збігатися з вартістю замовлення
        if (order.UserId != userId ||
            session.AmountTotal != (long)Math.Round(order.Price * Constants.AMOUNT_OF_CENTS_IN_DOLLAR))
        {
            throw new PaymentNotConfirmedException(sessionId);
        }

        if (order.Status == (int)OrderStatusEnum.OrderPlaced)
        {
            order.Status = (int)OrderStatusEnum.OrderConfirmed;
            await orderRepo.UpdateAsync(order);
        }

        return order.Id;
    }
}
