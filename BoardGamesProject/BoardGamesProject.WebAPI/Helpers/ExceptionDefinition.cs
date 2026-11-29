using BusinessLogicLayer.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BoardGamesProject.WebAPI.Helpers;

public static class ExceptionDefinition
{
    public static ProblemDetails Invoke(Exception exception)
    {
        return exception switch
        {
            ClaimException ex => new()
            {
                Status = (int)HttpStatusCode.Unauthorized,
                Detail = ex.Message
            },

            ChangeRejectedException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            ObjectNotFoundException ex => new()
            {
                Status = (int)HttpStatusCode.NotFound,
                Detail = ex.Message
            },

            NotEnoughInStockException ex => new()
            {
                Status = (int)HttpStatusCode.Conflict,
                Detail = ex.Message
            },

            ObjectDeletedException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            ObjectStillActiveException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            PaymentNotConfirmedException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            ProductIsNotGameException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            MainPhotoException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            OnlyOneReviewException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            UserHaveNoAccessException ex => new()
            {
                Status = (int)HttpStatusCode.Forbidden,
                Detail = ex.Message
            },

            UsernameIsTakenException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = ex.Message
            },

            EmailNotConfirmedException ex => new()
            {  
                Status = (int)HttpStatusCode.BadRequest,
                Detail = "User didn't confirmed email"
            },

            PasswordNotChangedException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = "Password hasn't changed, try again"
            },

            EmailConfirmationException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = "User email not confirmed"
            },

            EmailAlreadyConfirmedException ex => new()
            {
                Status = (int)HttpStatusCode.BadRequest,
                Detail = "User already confirmed email"
            },

            _ => new()
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = exception.Message
            }
        };
    }
}