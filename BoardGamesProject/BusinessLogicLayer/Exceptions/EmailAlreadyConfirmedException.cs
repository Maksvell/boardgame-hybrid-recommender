using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Exceptions;

public class EmailAlreadyConfirmedException : Exception
{
    public User User { get; }

    public EmailAlreadyConfirmedException(User user) : base($"User {user.Id} already confirmed email")
    {
        User = user;
    }
}