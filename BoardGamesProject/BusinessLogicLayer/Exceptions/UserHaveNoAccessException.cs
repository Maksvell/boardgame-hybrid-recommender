namespace BusinessLogicLayer.Exceptions;

public class UserHaveNoAccessException(int userId, string action) : Exception($"User #{userId} cant {action}")
{
    public int UserId { get; } = userId;
    public string Action { get; } = action;
}