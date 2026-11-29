using Microsoft.AspNetCore.Identity;

namespace BusinessLogicLayer.Exceptions;

public class PasswordNotChangedException : Exception
{
    public PasswordNotChangedException(IEnumerable<IdentityError> errors) : base(errors.ToString())
    {
        Errors = errors;
    }

    public IEnumerable<IdentityError> Errors { get; }
}