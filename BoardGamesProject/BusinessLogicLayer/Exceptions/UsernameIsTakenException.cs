namespace BusinessLogicLayer.Exceptions;

public class UsernameIsTakenException(string username) : Exception($"Username {username} is taken")
{
    public string Username { get; } = username;
}
