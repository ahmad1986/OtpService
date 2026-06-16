namespace OtpService.Application.Exceptions;

public class ApplicationServiceException : Exception
{
    public ApplicationServiceException(string message)
        : base(message) { }

    public ApplicationServiceException(string message, Exception innerException)
        : base(message, innerException) { }
}

public class NotFoundException : ApplicationServiceException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with key '{key}' was not found.") { }
}

public class ValidationException : ApplicationServiceException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}
