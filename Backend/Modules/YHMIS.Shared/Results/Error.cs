namespace YHMIS.Shared.Results;

public readonly record struct Error(string Code, string Message, Exception? Exception = null)
{
    public bool HasException => Exception is not null;


















    #region Static methods

    public static Error? FromNameRule(string name, string className)
    => string.IsNullOrWhiteSpace(name) 
    ? new(Code : className+".Invalid.Name", Message : "Name cannot be empty") : 
    null ;

    public static Error? FromNameLengthRule(string name, string className)
    => name.Length > 100
    ? new(Code : className+".Invalid.Name", Message : "Name cannot have more than 100 words") : 
    null ;

    public static Error? FromCodeRule(string code, int lenght, string className, string propertyName = "Code")
    {
        if(string.IsNullOrWhiteSpace(code))
            return new(Code : className+$".Invalid.{propertyName}", Message : $"{propertyName} cannot be empty");
        
        if(code.Length != lenght)
            return new(Code : className+$".Invalid.{propertyName}.Lenght", Message : $"{propertyName} lenght must be {lenght}");
        
        return null;
    } 

    public static Error? FromCodeRule(string code, int minLenght, int maxLenght, string className, string propertyName = "Code")
    {
        if(string.IsNullOrWhiteSpace(code))
            return new(Code : className+$".Invalid.{propertyName}", Message : $"{propertyName} cannot be empty");
        
        if(code.Length < minLenght || code.Length > maxLenght)
            return new(Code : className+$".Invalid.{propertyName}.Lenght", 
            Message : $"{propertyName} lenght must be in the range: {minLenght}-{maxLenght}");
        
        return null;
    }

    public static Error? FromOperation(Action action, string code)
    {
        try
        {
            action();
            return null;
        }catch (Exception e)
        {
            return new Error(code, e.Message, e);
        }
    }

    #endregion
}