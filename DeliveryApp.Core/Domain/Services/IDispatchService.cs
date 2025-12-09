using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.Services;

public interface IDispatchService
{
    /// <summary>
    /// Скоринг курьеров
    /// </summary>
    /// <param name="order">Заказ, который надо распределить</param>
    /// <param name="couriers">Список курьеров</param>
    /// <returns>Победитель или ошибка</returns>
    Result<Courier, Error> Dispatch(Order order, IReadOnlyCollection<Courier>  couriers);
}