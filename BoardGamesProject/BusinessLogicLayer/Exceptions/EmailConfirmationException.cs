using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Exceptions;

public class EmailConfirmationException : Exception
{
    public User User { get; }

    public EmailConfirmationException(User user) : base($"User's ({user.Id}) email not confirmed")
    {
        User = user;
    }
}