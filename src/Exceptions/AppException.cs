using System;
using Microsoft.AspNetCore.Http;

namespace MagazynProjekt.Exceptions;

/// Bazowy wyjątek domenowy – niesie kod HTTP do zwrócenia przez middleware.
public abstract class AppException : Exception
{
    public int StatusCode { get; }
    protected AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, StatusCodes.Status404NotFound) { }
}

public class ValidationException : AppException
{
    public ValidationException(string message) : base(message, StatusCodes.Status400BadRequest) { }
}

public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, StatusCodes.Status409Conflict) { }
}

public class AccountLockedException : AppException
{
    public DateTimeOffset ZablokowaneDo { get; }
    public AccountLockedException(DateTimeOffset zablokowaneDo)
        : base($"Konto zablokowane do {zablokowaneDo:HH:mm:ss}.", StatusCodes.Status423Locked)
    {
        ZablokowaneDo = zablokowaneDo;
    }
}

public class InvalidCredentialsException : AppException
{
    public InvalidCredentialsException() : base("Nieprawidłowy login lub hasło.", StatusCodes.Status401Unauthorized) { }
}