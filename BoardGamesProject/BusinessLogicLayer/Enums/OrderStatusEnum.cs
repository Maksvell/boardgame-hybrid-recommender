namespace BusinessLogicLayer.Enums;

public enum OrderStatusEnum
{
    OrderPlaced = 1,
    OrderConfirmed = 2,
    OrderProcessing = 3,
    Shipped = 4,
    InTransit = 5,
    OutForDelivery = 6,
    Delivered = 7
}