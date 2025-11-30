using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Domain.SharedKernel;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.Model.CourierAggregate;

public class Courier : Aggregate<Guid>
{
    /// <summary>
    /// Имя курьера
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Скорость курьера
    /// </summary>
    public Speed Speed { get; init; }

    /// <summary>
    /// Местоположение курьера
    /// </summary>
    public Location Location { get; private set; }

    /// <summary>
    /// Места хранения курьера
    /// </summary>
    public IList<StoragePlace> StoragePlaces { get; init; }

    /// <summary>
    /// Ctr
    /// </summary>
    private Courier() { }

    /// <summary>
    /// Ctr
    /// </summary>
    private Courier(Guid id, string name, Speed speed, Location location, StoragePlace storagePlace) : base(id)
    {
        Name = name;
        Location = location;
        Speed = speed;
        StoragePlaces = [storagePlace];
    }

    /// <summary>
    /// Метод создания курьера
    /// </summary>
    /// <param name="name">Имя</param>
    /// <param name="speed">Скорость</param>
    /// <param name="location">Местоположение</param>
    /// <returns>Результат</returns>
    public static Result<Courier, Error> Create(string name, Speed speed, Location location)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Error.EmptyStringValue(nameof(name));

        var volume = Volume.Create(10);
        if (volume.IsFailure)
            return volume.Error;
        
        var storagePlace = 
            StoragePlace.Create("Сумка", volume.Value, null);
        
        if (storagePlace.IsFailure)
            return storagePlace.Error;
        
        return new Courier(Guid.NewGuid(), name, speed, location, storagePlace.Value);
    }

    /// <summary>
    /// Добавить место хранения
    /// </summary>
    /// <param name="name">Имя</param>
    /// <param name="volume">Размер</param>
    /// <returns></returns>
    public UnitResult<Error> AddStoragePlace(string name, Volume volume)
    {
        var storagePlace = StoragePlace.Create(name, volume, null);
        if (storagePlace.IsFailure)
            return storagePlace.Error;
        
        StoragePlaces.Add(storagePlace.Value);
        return UnitResult.Success<Error>();
    }

    /// <summary>
    /// Проверка может ли курьер взять заказ
    /// </summary>
    /// <param name="order">Заказ</param>
    /// <returns>Результат</returns>
    public Result<bool, Error> CanTakeOrder(Order order)
    {
        foreach (var storagePlace in StoragePlaces)
        {
            var canStore = storagePlace.CanStore(order.Volume);
            
            if (canStore is { IsFailure: false, Value: true })
                return true;
        }

        return false;
    }

    /// <summary>
    /// Получение заказа
    /// </summary>
    /// <param name="order">Заказ</param>
    /// <returns>Результат</returns>
    public UnitResult<Error> TakeOrder(Order order)
    {
        foreach (var storagePlace in StoragePlaces)
        {
            var canStore = storagePlace.CanStore(order.Volume);
            if (canStore is not { IsFailure: false, Value: true })
                continue;

            var isStored = storagePlace.Store(order.Id, order.Volume);
            if (!isStored.IsFailure)
                return UnitResult.Success<Error>();
        }

        return Errors.NotEnoughStorageCapacity();
    }

    /// <summary>
    /// Завершение заказа
    /// </summary>
    /// <param name="order">Заказ</param>
    /// <returns>Результат</returns>
    public UnitResult<Error> CompleteOrder(Order order)
    {
        var storagePlace = StoragePlaces.FirstOrDefault(s => s.OrderId ==  order.Id);
        return storagePlace == null ? Errors.StoragePlaceNotFound() : storagePlace.Clear();
    }

    /// <summary>
    /// Необходимое время для выполнения заказа
    /// </summary>
    /// <param name="location">Местоположение заказа</param>
    /// <returns>Результат</returns>
    public Result<int, Error> CalculateTimeToLocation(Location location)
    {
        var distance = Location.CalculateDistanceTo(location);
        if (distance.IsFailure)
            return distance.Error;
        
        return (int)Math.Ceiling((decimal)distance.Value / Speed.Value);
    }

    /// <summary>
    /// Двигает курьера к месту заказа
    /// </summary>
    /// <param name="location"></param>
    /// <returns></returns>
    public UnitResult<Error> Move(Location location)
    {
        Result<Location, Error> newLocation = Location;
        for (var i = 0; i < Speed.Value; i++)
        {
            if (newLocation.Value.X != location.X)
            {
                var sign = Math.Sign(location.X - newLocation.Value.X);
                newLocation = Location.Create(newLocation.Value.X + sign, newLocation.Value.Y);
            }
            else if (newLocation.Value.Y != location.Y)
            {
                var sign = Math.Sign(location.Y - newLocation.Value.Y);
                newLocation = Location.Create(newLocation.Value.X, newLocation.Value.Y + sign);
            }

            if (newLocation.IsFailure)
                return newLocation.Error;
        }

        Location = newLocation.Value;
        return UnitResult.Success<Error>();
    }

    /// <summary>
    /// Возможные ошибки
    /// </summary>
    public static class Errors
    {
        public static Error NotEnoughStorageCapacity()
        {
            return new Error($"not.enough.storage.capacity",
                $"Недостаточно места что бы поместить заказ");
        }

        public static Error StoragePlaceNotFound()
        {
            return new Error($"storage.place.not.found",
                $"Место хранения данного заказа не найдено");
        }
    }
}