namespace Modrsina.Application.Exceptions;

public sealed class BadGatewayException : AppException
{
    public BadGatewayException(string message)
        : base(message, 502)
    {
    }
}
