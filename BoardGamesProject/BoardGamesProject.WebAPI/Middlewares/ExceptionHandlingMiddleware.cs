using BoardGamesProject.WebAPI.Helpers;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace BoardGamesProject.WebAPI.Middlewares;

public class ExceptionHandlingMiddleware : IMiddleware
{
    private readonly Serilog.ILogger _logger;

    public ExceptionHandlingMiddleware()
    {
        _logger = Log.ForContext<ExceptionHandlingMiddleware>();
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.Error("Exception occurred on endpoint {Endpoint}: {ExceptionType} - {Message}",
                  context.Request.Path, exception.GetType().Name, exception.Message);

        ProblemDetails response = ExceptionDefinition.Invoke(exception);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)response.Status!;
        await context.Response.WriteAsJsonAsync(response);
    }
}