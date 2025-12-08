namespace FiapCloud.Payments.App.Common.Exceptions;

public class ValidationException : AppException
{
    public ValidationException(string message)
        : base(message)
    {
    }
}
