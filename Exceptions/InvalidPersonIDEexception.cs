namespace Exceptions;

public class InvalidPersonIdException : ArgumentException
{
    // Default constructor
    public InvalidPersonIdException() : base("The provided person ID is invalid.")
    {
    }

    // Constructor with a custom message
    public InvalidPersonIdException(string? message) : base(message)
    {
    }

    // Constructor with a custom message and inner exception
    public InvalidPersonIdException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    // Constructor specifying the invalid parameter name and a custom message
    // This is the ideal constructor for ArgumentException derivatives
    public InvalidPersonIdException(string? paramName, string? message) : base(message, paramName)
    {
    }
}