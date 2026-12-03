using System;



namespace YHMIS.AvaloniaUI.API.Results;

public static class ApiResultExtensions
{
    public static ApiResult<T> WhenSuccess<T>(
        this ApiResult<T> result,
        Action<T?> callback)
    {
        if (result is ApiResult<T>.Success success)
        {
            result.WasHandled = true;
            callback(success.Data);
        }
        return result;
    }

    public static ApiResult<T> WhenUnauthorized<T>(
        this ApiResult<T> result,
        Action callback)
    {
        if (result is ApiResult<T>.Unauthorized)
        {
            result.WasHandled = true;
            callback();
        }
        return result;
    }

    public static ApiResult<T> WhenBadRequest<T>(
        this ApiResult<T> result,
        Action<string?> callback)
    {
        if (result is ApiResult<T>.BadRequest badRequest)
        {
            result.WasHandled = true;
            callback(badRequest.Message);
        }
        return result;
    }

    public static ApiResult<T> WhenServerError<T>(
        this ApiResult<T> result,
        Action callback)
    {
        if (result is ApiResult<T>.ServerError)
        {
            result.WasHandled = true;
            callback();
        }
        return result;
    }

    public static ApiResult<T> WhenNotFound<T>(
    this ApiResult<T> result,
    Action callback)
    {
        if(result is ApiResult<T>.NotFound notFound)
        {
            result.WasHandled = true;
            callback();
        }

        return result;
    }

    public static ApiResult<T> WhenFailure<T>(
        this ApiResult<T> result,
        Action<string> callback)
    {
        if (result is ApiResult<T>.Failure failure)
        {
            result.WasHandled = true;
            callback(failure.Message);
        }
        return result;
    }
    


    //LikeDefault case.
    public static ApiResult<T> WhenNotSuccess<T>(
        this ApiResult<T> result,
        Action<ApiResult<T>> callback)
    {
        if (!result.WasHandled && result is not ApiResult<T>.Success)
            callback(result);

        return result;
    }
}
