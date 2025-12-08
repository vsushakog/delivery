using CSharpFunctionalExtensions;

namespace SharedLibrary;

public class Aggregate<TId> : Entity<TId> where TId : IComparable<TId>
{
    protected Aggregate()
    {
    }

    protected Aggregate(TId id) : base(id)
    {
    }
}