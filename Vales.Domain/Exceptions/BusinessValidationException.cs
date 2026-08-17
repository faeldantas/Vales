namespace Vales.Domain.Exceptions;

public class BusinessValidationException : DomainException
{
    public BusinessValidationException(string message) : base(message)
    {
    }
}
