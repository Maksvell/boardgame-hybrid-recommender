namespace BusinessLogicLayer.Exceptions;

public class NotEnoughInStockException(string productName) : Exception($"Not enough product #{productName} in stock")
{
    public string ProductName { get; } = productName;
}