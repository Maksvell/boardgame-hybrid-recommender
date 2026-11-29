using BusinessLogicLayer.Enums;

namespace BusinessLogicLayer.Helpers;

public static class DeliveryTypeHelper
{
    public static string GetDeliveryTypeString(int deliveryType)
    {
        return deliveryType switch
        {
            (int)DeliveryTypeEnum.Standard => "Standard",
            (int)DeliveryTypeEnum.Express => "Express",
            (int)DeliveryTypeEnum.Overnight => "Overnight",
            (int)DeliveryTypeEnum.Pickup => "Pickup",
            _ => "Unknown"
        };
    }

    public static int GetDeliveryTypeFromString(string deliveryTypeString)
    {
        return deliveryTypeString.ToLower() switch
        {
            "standard" => (int)DeliveryTypeEnum.Standard,
            "express" => (int)DeliveryTypeEnum.Express,
            "overnight" => (int)DeliveryTypeEnum.Overnight,
            "pickup" => (int)DeliveryTypeEnum.Pickup,
            _ => throw new ArgumentException("Invalid delivery type")
        };
    }
}
