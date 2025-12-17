using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.CourierAggregate;

namespace DeliveryApp.Core.Ports;

public interface ICourierRepository
{
    /// <summary>
    /// Добавить курьера 
    /// </summary>
    /// <param name="courier"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task AddAsync(Courier courier, CancellationToken cancellationToken);

    /// <summary>
    /// Обновить курьера 
    /// </summary>
    /// <param name="courier"></param>
    void Update(Courier courier);

    /// <summary>
    /// Получить курьера по идентификатору
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Maybe<Courier>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Получить всех свободных курьеров (курьеры, у которых все места хранения свободны)
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Maybe<IEnumerable<Courier>>> GetFreeCouriersAsync(CancellationToken cancellationToken);
}