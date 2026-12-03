using System;

namespace YHMIS.AvaloniaUI.API.Results;

public abstract record ApiResult<T>
{
    /// <summary>
    /// Successful Api request.
    /// </summary>
    /// <param name="Data">Response</param>
    public sealed record Success(T? Data) : ApiResult<T>;
    /// <summary>
    /// Invalid credentials.
    /// </summary>
    public sealed record Unauthorized : ApiResult<T>;
    /// <summary>
    /// Request failed by client.
    /// </summary>
    /// <param name="Message">Error message instead response.</param>
    public sealed record BadRequest(string? Message) : ApiResult<T>;
    public sealed record ServerError : ApiResult<T>;
    /// <summary>
    /// Communication Errors.
    /// </summary>
    /// <param name="Message"></param>
    public sealed record Failure(string Message) : ApiResult<T>;

    /// <summary>
    /// When item haven't been found.
    /// </summary>
    public sealed record NotFound() : ApiResult<T>;

    
    public bool WasHandled{get; set;}


    public void Switch(Action<Success> successAction, Action<Unauthorized> unauthorizedAction, Action<BadRequest> badRequestAction,
    Action<ServerError> serverErrorAction, Action<Failure> failureAction, Action<NotFound> notFoundAction,Action? defaultAction = null)
    {
        switch (this)
        {
            case Success success:
                successAction(success);
            break;
            case Unauthorized unauthorized:
                unauthorizedAction(unauthorized);
            break;
            case BadRequest badRequest:
                badRequestAction(badRequest);
            break;
            case ServerError serverError:
                serverErrorAction(serverError);
            break;
            case Failure failure:
                failureAction(failure);
            break;
            case NotFound notFound:
                notFoundAction(notFound);
            break;
            default:
                defaultAction?.Invoke();
            break;
        }
    }
}