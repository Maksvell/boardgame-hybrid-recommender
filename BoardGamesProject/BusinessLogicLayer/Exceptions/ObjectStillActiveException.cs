namespace BusinessLogicLayer.Exceptions;

public class ObjectStillActiveException : Exception
{
    public int ObjectId { get; }
    public ObjectStillActiveException(int id) : base($"Product #{id} is still active")
    {
        ObjectId = id;
    }
}