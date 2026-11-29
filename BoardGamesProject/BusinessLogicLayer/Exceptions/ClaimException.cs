namespace BusinessLogicLayer.Exceptions;

public class ClaimException : Exception
{
    public string ClaimName { get; }
    public ClaimException(string claimName) : base($"Cannot get '{claimName}' from token")
    {
        ClaimName = claimName;
    }
    public ClaimException(string claimName, string? message) : base(message)
    {
        ClaimName = claimName;
    } 
}