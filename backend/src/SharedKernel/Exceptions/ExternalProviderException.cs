namespace iDez.SharedKernel.Exceptions;

public class ExternalProviderException : Exception
{
    public ExternalProviderException(string message) : base(message) { }
    public ExternalProviderException(string message, Exception innerException) : base(message, innerException) { }
}
