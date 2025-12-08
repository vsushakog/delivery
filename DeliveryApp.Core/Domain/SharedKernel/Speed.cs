using CSharpFunctionalExtensions;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.SharedKernel;

public class Speed : ValueObject
{
    /// <summary>
    /// Значение скорости
    /// </summary>
    public int Value { get; init; }

    /// <summary>
    /// Ctr
    /// </summary>
    private Speed()
    {
    }
    
    /// <summary>
    /// Ctr
    /// </summary>
    private Speed(int value)
    {
        Value = value;
    }

    public static Result<Speed, Error> Create(int value)
    {
        if (value <= 0)
            return Error.NumberCannotBeNegative(nameof(Value));
        
        return new Speed(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}