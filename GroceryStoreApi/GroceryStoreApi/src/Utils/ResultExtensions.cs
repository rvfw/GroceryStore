using Ardalis.Result;

namespace GroceryStoreApi.Utils;

public static class ResultExtensions
{
    public static object ToErrorResponse(this Result result)
    {
        if (result.ValidationErrors != null && result.ValidationErrors.Any())
        {
            return new
            {
                errors = result.ValidationErrors.Select(e => new
                {
                    identifier = e.Identifier,
                    errorMessage = e.ErrorMessage
                })
            };
        }

        return new { errors = result.Errors };
    }

    public static object ToErrorResponse<T>(this Result<T> result)
    {
        if (result.ValidationErrors != null && result.ValidationErrors.Any())
        {
            return new
            {
                errors = result.ValidationErrors.Select(e => new
                {
                    identifier = e.Identifier,
                    errorMessage = e.ErrorMessage
                })
            };
        }

        return new { errors = result.Errors };
    }

    public static Result<TDestination> MapFailure<TDestination>(this Result result)
    {
        return result.Status switch
        {
            ResultStatus.Invalid => Result<TDestination>.Invalid(result.ValidationErrors),
            ResultStatus.NotFound => Result<TDestination>.NotFound(result.Errors.ToArray()),
            ResultStatus.Conflict => Result<TDestination>.Conflict(result.Errors.ToArray()),
            ResultStatus.Forbidden => Result<TDestination>.Forbidden(result.Errors.ToArray()),
            ResultStatus.Unauthorized => Result<TDestination>.Unauthorized(result.Errors.ToArray()),
            ResultStatus.NoContent => Result<TDestination>.NoContent(),
            ResultStatus.Unavailable => Result<TDestination>.Unavailable(result.Errors.ToArray()),
            ResultStatus.Error => Result<TDestination>.Error(string.Join("; ", result.Errors)),
            ResultStatus.CriticalError => Result<TDestination>.CriticalError(result.Errors.ToArray()),
            _ => Result<TDestination>.Error("Unexpected result status.")
        };
    }

    public static Result<TDestination> MapFailure<TSource, TDestination>(this Result<TSource> result)
    {
        return result.Status switch
        {
            ResultStatus.Invalid => Result<TDestination>.Invalid(result.ValidationErrors),
            ResultStatus.NotFound => Result<TDestination>.NotFound(result.Errors.ToArray()),
            ResultStatus.Conflict => Result<TDestination>.Conflict(result.Errors.ToArray()),
            ResultStatus.Forbidden => Result<TDestination>.Forbidden(result.Errors.ToArray()),
            ResultStatus.Unauthorized => Result<TDestination>.Unauthorized(result.Errors.ToArray()),
            ResultStatus.NoContent => Result<TDestination>.NoContent(),
            ResultStatus.Unavailable => Result<TDestination>.Unavailable(result.Errors.ToArray()),
            ResultStatus.Error => Result<TDestination>.Error(string.Join("; ", result.Errors)),
            ResultStatus.CriticalError => Result<TDestination>.CriticalError(result.Errors.ToArray()),
            _ => Result<TDestination>.Error("Unexpected result status.")
        };
    }
    
    public static int ToHttpStatusCode(this ResultStatus status)
    {
        return status switch
        {
            ResultStatus.Ok => StatusCodes.Status200OK,
            ResultStatus.Created => StatusCodes.Status201Created,
            ResultStatus.NoContent => StatusCodes.Status204NoContent,

            ResultStatus.Invalid => StatusCodes.Status400BadRequest,
            ResultStatus.Unauthorized => StatusCodes.Status401Unauthorized,
            ResultStatus.Forbidden => StatusCodes.Status403Forbidden,
            ResultStatus.NotFound => StatusCodes.Status404NotFound,
            ResultStatus.Conflict => StatusCodes.Status409Conflict,

            ResultStatus.Unavailable => StatusCodes.Status503ServiceUnavailable,

            _ => StatusCodes.Status500InternalServerError
        };
    }
}
