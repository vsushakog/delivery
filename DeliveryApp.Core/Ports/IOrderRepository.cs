using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.OrderAggregate;

namespace DeliveryApp.Core.Ports;

public interface IOrderRepository
{
    /// <summary>
    /// Добавить заказ
    /// </summary>
    /// <param name="order"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Order order, CancellationToken cancellationToken);

    /// <summary>
    /// Обновить заказ
    /// </summary>
    /// <param name="order"></param>
    /// <returns></returns>
    void Update(Order order);

    /// <summary>
    /// Получить заказ по идентификатору
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Maybe<Order>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Получить 1 любой заказ со статусом "Created"
    /// </summary>
    /// <param name="cancellationToken"></param>
    Task<Maybe<Order>> GetRandomCreatedAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Получить все назначенные заказы (заказы со статусом "Assigned")
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IEnumerable<Order>> GetAssignedAsync(CancellationToken cancellationToken);
}