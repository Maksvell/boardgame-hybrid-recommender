using BoardGamesProject.WebAPI.Helpers;

namespace BoardGamesProject.Tests.Api;

/// <summary>
/// Перетворення доменних винятків на коди стану HTTP у форматі ProblemDetails (підрозділ 3.4.2).
/// </summary>
public class ExceptionDefinitionTests
{
    public static TheoryData<Exception, int> Cases => new()
    {
        { new ObjectNotFoundException(typeof(Product)), 404 },
        { new NotEnoughInStockException("Catan"), 409 },
        { new OnlyOneReviewException(7, 3), 400 },
        { new UserHaveNoAccessException(7, "delete others review"), 403 },
        { new PaymentNotConfirmedException("cs_test_1"), 400 },
        { new InvalidOperationException("unexpected"), 500 }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void DomainException_MapsToStatusCode(Exception exception, int expectedStatus)
    {
        var problem = ExceptionDefinition.Invoke(exception);

        Assert.Equal(expectedStatus, problem.Status);
        Assert.Equal(exception.Message, problem.Detail);
    }
}
