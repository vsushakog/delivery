using CSharpFunctionalExtensions;

namespace SharedLibrary;

public class Error : ValueObject
{
    public static Error ValueOutOfRange(string name, int minValue, int maxValue)
    {
        if (string.IsNullOrEmpty(name)) 
            throw new ArgumentException(name);
        
        if (minValue >= maxValue) 
            throw new ArgumentException(minValue.ToString());
        
        return new Error("value.is.out.of.range", $"{name} must be between {minValue} and {maxValue}");
    }

    public static Error NumberCannotBeNegative(string number)
    {
        if (string.IsNullOrEmpty(number))
            throw new ArgumentException(number);
        
        return new Error("number.cannot.be.negative", $"{number} cannot be negative");
    }

    public static Error EmptyStringValue(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException(name);
        
        return new Error("empty.string.value", $"{name} cannot be empty");
    }

    /// <summary>
    ///  Код ошибки
    /// </summary>
    public string Code { get; init; }
    
    /// <summary>
    /// Сообщение об ошибке
    /// </summary>
    public string Message { get; init; }
    
    private Error()
    {
    }

    /// <summary>
    /// Ctr
    /// </summary>
    /// <param name="code">Код ошибки</param>
    /// <param name="message">Сообщение об ошибке</param>
    public Error(string code, string message) : base()
    {
        Code = code;
        Message = message;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
        yield return Message;
    }
}