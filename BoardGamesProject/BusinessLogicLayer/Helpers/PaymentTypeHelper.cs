using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.Helpers;

public static class PaymentTypeHelper
{
    public static string GetPaymentTypeString(int paymentType)
    {
        return paymentType switch
        {
            (int)PaymentTypeEnum.CreditCard => "Credit Card",
            (int)PaymentTypeEnum.PayPal => "PayPal",
            (int)PaymentTypeEnum.BankTransfer => "Bank Transfer",
            (int)PaymentTypeEnum.CashOnDelivery => "Cash on Delivery",
            _ => "Unknown"
        };
    }

    public static int GetPaymentTypeFromString(string paymentTypeString)
    {
        return paymentTypeString.ToLower() switch
        {
            "credit card" => (int)PaymentTypeEnum.CreditCard,
            "paypal" => (int)PaymentTypeEnum.PayPal,
            "bank transfer" => (int)PaymentTypeEnum.BankTransfer,
            "cash on delivery" => (int)PaymentTypeEnum.CashOnDelivery,
            _ => throw new ArgumentException("Invalid payment type")
        };
    }
}