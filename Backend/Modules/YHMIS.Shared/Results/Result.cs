using System.Diagnostics.CodeAnalysis;

namespace YHMIS.Shared.Results;

public record class Result<T>
{
    internal Result()
    {
        if(IsSuccess && Value is null)
            throw new ArgumentException("Value cannot be null when result is a success. Try using 'Error?' returning null when an operation result is a success with no value");
    }

    public T? Value {get; init;} = default;
    public Error? Error {get; init;} = default;

    [MemberNotNullWhen(true, nameof(Error))]
    public bool HasError => !IsSuccess;
    
    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess {get; private init;} = false;


    /// <summary>
    /// Operation was completed successfully.
    /// </summary>
    /// <returns>Result with an entity.</returns>
    public static Result<T> Success(T entity)
    => new(){Value = entity, IsSuccess = true};

    /// <summary>
    /// Operation fails.
    /// </summary>
    /// <param name="error">Error that raises failure.</param>
    /// <returns>Result with an error.</returns>
    public static Result<T> Failure(Error error)
    => new() {Error = error, IsSuccess = false};
}