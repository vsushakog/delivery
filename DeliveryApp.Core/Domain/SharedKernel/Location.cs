using System.Diagnostics.CodeAnalysis;
using CSharpFunctionalExtensions;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.SharedKernel;

public class Location : ValueObject
{
    /// <summary>
    /// Координата X
    /// </summary>
    public int X { get; init; }
    
    /// <summary>
    /// Координата Y
    /// </summary>
    public int Y { get; init; }
    
    /// <summary>
    /// Ctr
    /// </summary>
    [ExcludeFromCodeCoverage]
    private Location() { }

    /// <summary>
    /// Ctr
    /// </summary>
    /// <param name="x">Координата X</param>
    /// <param name="y">Координата Y</param>
    private Location(int x, int y) : this()
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Метод для создания позиции
    /// </summary>
    /// <param name="x">Координата X</param>
    /// <param name="y">Координата Y</param>
    /// <returns></returns>
    public static Result<Location, Error> Create(int x, int y)
    {
        if (x is < 1 or > 10) 
            return Error.ValueOutOfRange(nameof(x), 1, 10);
        
        if (y is < 1 or > 10)
            return Error.ValueOutOfRange(nameof(y), 1, 10);

        return new Location(x, y);
    }

    /// <summary>
    /// Функция расчета расстояния до заданной точки
    /// </summary>
    /// <param name="destination">Пункт назначения</param>
    /// <returns>Расстояние</returns>
    public Result<int, Error> CalculateDistanceTo(Location destination) 
        => Math.Abs(X - destination.X) + Math.Abs(Y - destination.Y);

    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return X;
        yield return Y;
    }
}