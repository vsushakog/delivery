using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.Services;

public class DispatchService : IDispatchService
{
    /// <inheritdoc/>
    public Result<Courier, Error> Dispatch(Order order, IReadOnlyCollection<Courier> couriers)
    {
        if (order.Status != Status.Created)
            return Order.Errors.OrderAlreadyAssigned();

        if (couriers.Count == 0)
            return Errors.NoAvailableCouriers();
        
        var courier =  couriers
            .Where(c => c.CanTakeOrder(order) is { IsSuccess: true, Value: true })
            .OrderBy(c => c.CalculateTimeToLocation(order.Location).Value)
            .FirstOrDefault();

        if (courier == null)
            return Errors.NoAvailableCouriers();
        
        var takeOrderResult = courier.TakeOrder(order);
        if (takeOrderResult.IsFailure)
            return takeOrderResult.Error;

        var assignResult = order.Assign(courier);
        if (assignResult.IsFailure)
            return assignResult.Error;
        
        return courier;
    }

    /// <summary>
    /// Возможные ошибки работы
    /// </summary>
    public class Errors
    {
        public static Error NoAvailableCouriers()
        {
            return new Error($"no.available.couriers",
                $"Для данного заказа не найдено ни одного подходящего курьера");
        }
    }
}