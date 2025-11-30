using CSharpFunctionalExtensions;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.SharedKernel;

public class Volume : ValueObject
{
    /// <summary>
    /// Значение объема
    /// </summary>
    public int Value { get; init; }

    /// <summary>
    /// Ctr
    /// </summary>
    private Volume()
    {
    }

    /// <summary>
    /// Ctr
    /// </summary>
    private Volume(int value)
    {
        Value = value;
    }

    public static Result<Volume, Error> Create(int value)
    {
        if (value <= 0)
            return Error.NumberCannotBeNegative(nameof(Value));
        
        return new Volume(value);
    }
    
    public static bool operator >=(Volume first, Volume second)
    {
        var result = first.Value >= second.Value;
        return result;
    }
    
    public static bool operator <=(Volume first, Volume second)
    {
        var result = first.Value <= second.Value;
        return result;
    }
  
    public static bool operator >(Volume first, Volume second)
    {
        var result = first.Value > second.Value;
        return result;
    }
    
    public static bool operator <(Volume first, Volume second)
    {
        var result = first.Value < second.Value;
        return result;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}