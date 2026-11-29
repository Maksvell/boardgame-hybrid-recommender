namespace BusinessLogicLayer.Exceptions;

public class MainPhotoException(int id, Type entityType) : Exception($"{entityType.Name} #{id} is main photo")
{
    public int ObjectId { get; } = id;
    public Type EntityType { get; } = entityType;
}