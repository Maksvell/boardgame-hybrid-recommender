namespace BusinessLogicLayer.Exceptions;

public class ObjectDeletedException(int id) : Exception($"Product #{id} is deleted")
{
    public int ObjectId { get; } = id;
}