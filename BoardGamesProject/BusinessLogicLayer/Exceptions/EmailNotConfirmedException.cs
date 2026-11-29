using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Exceptions;

public class EmailNotConfirmedException : Exception
{
    public User User { get; }

    public EmailNotConfirmedException(User user) : base($"User {user.Id} didn't confirmed email")
    {
        User = user;
    }  
}