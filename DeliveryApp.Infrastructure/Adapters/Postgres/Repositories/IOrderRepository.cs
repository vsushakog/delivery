using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Ports;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Infrastructure.Adapters.Postgres.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _dbContext;

    public OrderRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <inheritdoc />
    public async Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        await _dbContext.Orders.AddAsync(order, cancellationToken);
    }

    /// <inheritdoc />
    public void Update(Order order)
    {
        _dbContext.Orders.Update(order);
    }

    /// <inheritdoc />
    public async Task<Maybe<Order>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await _dbContext
            .Orders
            .Include(x => x.Volume)
            .Include(x => x.Location)
            .Include(x => x.Status)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        return order;
    }

    /// <inheritdoc />
    public async Task<Maybe<Order>> GetRandomCreatedAsync(CancellationToken cancellationToken)
    {
        var order = await _dbContext
            .Orders
            .Include(x => x.Volume)
            .Include(x => x.Location)
            .Include(x => x.Status)
            .FirstOrDefaultAsync(x => x.Status.Name == "created", cancellationToken);

        return order;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Order>> GetAssignedAsync(CancellationToken cancellationToken)
    {
        var orders = await _dbContext
            .Orders
            .Include(x => x.Volume)
            .Include(x => x.Location)
            .Include(x => x.Status)
            .Where(x => x.Status.Name == "assigned")
            .ToListAsync(cancellationToken);

        return orders;
    }
}