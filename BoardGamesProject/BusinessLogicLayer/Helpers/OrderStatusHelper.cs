using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.Helpers;

public static class OrderStatusHelper
{
    public static string GetStatusString(int status)
    {
        return status switch
        {
            (int)OrderStatusEnum.OrderPlaced => "Order Placed",
            (int)OrderStatusEnum.OrderConfirmed => "Order Confirmed",
            (int)OrderStatusEnum.OrderProcessing => "Order Processing",
            (int)OrderStatusEnum.Shipped => "Shipped",
            (int)OrderStatusEnum.InTransit => "In Transit",
            (int)OrderStatusEnum.OutForDelivery => "Out for Delivery",
            (int)OrderStatusEnum.Delivered => "Delivered",
            _ => "Unknown Status"
        };
    }

    public static int GetStatusFromString(string statusString)
    {
        return statusString.ToLower() switch
        {
            "order placed" => (int)OrderStatusEnum.OrderPlaced,
            "order confirmed" => (int)OrderStatusEnum.OrderConfirmed,
            "order processing" => (int)OrderStatusEnum.OrderProcessing,
            "shipped" => (int)OrderStatusEnum.Shipped,
            "in transit" => (int)OrderStatusEnum.InTransit,
            "out for delivery" => (int)OrderStatusEnum.OutForDelivery,
            "delivered" => (int)OrderStatusEnum.Delivered,
            _ => throw new ArgumentException("Invalid order status")
        };
    }
}
