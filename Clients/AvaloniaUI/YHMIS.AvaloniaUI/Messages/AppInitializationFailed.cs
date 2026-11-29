using System;

namespace YHMIS.AvaloniaUI.Messages;

public readonly record struct AppInitializationFailed(string Source, Exception Exception)
{
    public static event Action<AppInitializationFailed>? OnFailure;

    internal static void RaiseFailure(AppInitializationFailed message)
    => OnFailure?.Invoke(message);

    public string GetMessage => $"Source : {Source}\nException: {Exception.GetType()}\nMessage:{Exception.Message}"+
    $"\n\nTrace: \n{Exception.StackTrace}";

    internal static void ExecuteOperation(string source, Action operation)
    {
        try
        {
            operation();
        }
        catch(Exception e)
        {
            RaiseFailure(new(source, e));
            throw;
        }
    }
    
    internal static T ExcecuteOperation<T>(string source, Func<T> operation)
    {
        try
        {
            return operation();
        }
        catch (Exception e)
        {
            RaiseFailure(new(source, e));
            throw;
        }
    }
}