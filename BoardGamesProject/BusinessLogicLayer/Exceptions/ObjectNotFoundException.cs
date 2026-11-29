namespace BusinessLogicLayer.Exceptions;

public class ObjectNotFoundException : Exception
{
    public Type EntityType { get; }
    public ObjectNotFoundException(Type entityType) : base($"{entityType.Name} not found")
    {
        EntityType = entityType;
    }
    public ObjectNotFoundException(Type entityType, string? message) : base(message)
    {
        EntityType = entityType;
    }
    public ObjectNotFoundException(Type entityType, Exception? innerException) : base(entityType.ToString(), innerException)
    {
        EntityType = entityType;
    }
    public ObjectNotFoundException(Type entityType, string? message, Exception? innerException) : base(message, innerException)
    {
        EntityType = entityType;
    }
}