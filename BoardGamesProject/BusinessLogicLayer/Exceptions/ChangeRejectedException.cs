namespace BusinessLogicLayer.Exceptions;

public class ChangeRejectedException : Exception
{
    public string ObjectId { get; }
    public Type ObjectType { get; }
    public string FieldName { get; }
    public ChangeRejectedException(string objectId, Type objectType, string fieldName) : base($"Object (type '{objectType.Name}', id '{objectId}') field '{fieldName}' change rejected")
    {
        ObjectId = objectId;
        ObjectType = objectType;
        FieldName = fieldName;
    }
}