namespace iDez.SharedKernel.Exceptions;

public class InvalidStateCodeException : Exception
{
    public InvalidStateCodeException(string uf)
        : base($"Invalid state code: '{uf}'. Must be exactly 2 characters.") { }
}
