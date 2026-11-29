namespace BusinessLogicLayer.Exceptions;

public class PaymentNotConfirmedException : Exception
{
    public string SessionId { get; }
    public PaymentNotConfirmedException(string sessionId) : base($"Payment for checkout session {sessionId} is not confirmed")
    {
        SessionId = sessionId;
    }
}
