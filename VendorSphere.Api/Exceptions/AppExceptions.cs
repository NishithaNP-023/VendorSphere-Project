namespace VendorSphere.Api.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode) : base(message) => StatusCode = statusCode;
    public int StatusCode { get; }
}

public class NotFoundException(string message) : AppException(message, StatusCodes.Status404NotFound);
public class ConflictException(string message) : AppException(message, StatusCodes.Status409Conflict);
public class BusinessRuleException(string message) : AppException(message, StatusCodes.Status422UnprocessableEntity);

public class UnauthorizedException(string message) : AppException(message, StatusCodes.Status401Unauthorized);