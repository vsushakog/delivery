using CSharpFunctionalExtensions;

namespace DeliveryApp.Core.Domain.Model.OrderAggregate;

public class Status : ValueObject
{
    public static Status Created => new(nameof(Created).ToLowerInvariant());
    public static Status Assigned => new(nameof(Assigned).ToLowerInvariant());
    public static Status Completed => new(nameof(Completed).ToLowerInvariant());

    /// <summary>
    ///     Ctr
    /// </summary>
    private Status()
    {
    }

    /// <summary>
    ///     Ctr
    /// </summary>
    /// <param name="name">Название</param>
    private Status(string name) : this()
    {
        Name = name;
    }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
    }

}