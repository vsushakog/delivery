using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.SharedKernel;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.Model.OrderAggregate;

public class Order : Aggregate<Guid>
{
    /// <summary>
    /// Местоположение, куда нужно доставить заказ
    /// </summary>
    public Location Location { get; init; }

    /// <summary>
    /// Объем заказа
    /// </summary>
    public Volume Volume { get; init; }

    /// <summary>
    /// Статус заказа
    /// </summary>
    public Status Status { get; private set; }

    /// <summary>
    /// Id назначенного курьера
    /// </summary>
    public Guid? CourierId { get; private set; }

    /// <summary>
    /// Ctr
    /// </summary>
    private Order()
    {
    }

    /// <summary>
    /// Ctr
    /// </summary>
    private Order(Guid id, Location location, Volume volume, Status status) : base(id)
    {
        Location = location;
        Volume = volume;
        Status = status;
    }

    /// <summary>
    /// Создание заказа
    /// </summary>
    /// <param name="orderId">id заказа</param>
    /// <param name="location">Местоположение куда доставить</param>
    /// <param name="volume">Объем заказа</param>
    /// <returns></returns>
    public static Result<Order, Error> Create(Guid orderId, Location location, Volume volume)
    {
        return new Order(orderId, location, volume, Status.Created);
    }
    
    /// <summary>
    /// Назначение заказа курьеру
    /// </summary>
    /// <param name="courier">Назначенный курьер</param>
    /// <returns>Результат</returns>
    /// <exception cref="ArgumentOutOfRangeException">Если заказ находится в неизвестном статусе</exception>
    public UnitResult<Error> Assign(Courier courier)
    {
        if (Status == Status.Created)
        {
            Status = Status.Assigned;
            CourierId = courier.Id;
            return UnitResult.Success<Error>();
        }

        if (Status == Status.Assigned)
            return Errors.OrderAlreadyAssigned();

        if (Status == Status.Completed)
            return Errors.OrderAlreadyCompleted();

        throw new ArgumentOutOfRangeException();
    }

    /// <summary>
    /// Завершить заказ
    /// </summary>
    /// <returns>Результат работы</returns>
    public UnitResult<Error> Complete()
    {
        if (Status == Status.Completed)
            return Errors.OrderAlreadyCompleted();
        
        if (!CourierId.HasValue)
            return Errors.OrderNotAssigned();

        Status = Status.Completed;
        return UnitResult.Success<Error>();
    }

    /// <summary>
    /// Возможные ошибки работы
    /// </summary>
    public class Errors
    {
        public static Error OrderAlreadyCompleted()
        {
            return new Error($"order.already.completed",
                $"Заказ уже завершен");
        }
        
        public static Error  OrderAlreadyAssigned()
        {
            return new Error($"order.already.assigned",
                $"Заказ уже назначен");
        }

        public static Error OrderNotAssigned()
        {
            return new Error($"order.not.assigned",
                $"Заказ не назначен курьеру");
        }
    }
}