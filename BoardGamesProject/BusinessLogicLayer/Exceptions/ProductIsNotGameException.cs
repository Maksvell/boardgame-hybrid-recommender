namespace BusinessLogicLayer.Exceptions;

public class ProductIsNotGameException : Exception
{
    public int ObjectId { get; }
    public ProductIsNotGameException(int id) : base($"Product #{id} is not a game")
    {
        ObjectId = id;
    }
}
