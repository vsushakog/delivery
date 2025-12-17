using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Ports;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Infrastructure.Adapters.Postgres.Repositories;

public class CourierRepository : ICourierRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CourierRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <inheritdoc />
    public async Task AddAsync(Courier courier, CancellationToken cancellationToken)
    {
        await _dbContext.Couriers.AddAsync(courier, cancellationToken);
    }

    /// <inheritdoc />
    public void Update(Courier courier)
    {
        _dbContext.Couriers.Update(courier);
    }

    /// <inheritdoc />
    public async Task<Maybe<Courier>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var courier = await _dbContext
            .Couriers
            .Include(x => x.Speed)
            .Include(x => x.Location)
            .Include(x => x.StoragePlaces)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        return courier;
    }

    /// <inheritdoc />
    public async Task<Maybe<IEnumerable<Courier>>> GetFreeCouriersAsync(
        CancellationToken cancellationToken)
    {
        var couriers = await _dbContext
            .Couriers
            .Include(x => x.Speed)
            .Include(x => x.Location)
            .Include(x => x.StoragePlaces)
            .Where(x => x.StoragePlaces.All(y => y.OrderId == null))
            .ToListAsync(cancellationToken);
        
        return couriers;
    }
}