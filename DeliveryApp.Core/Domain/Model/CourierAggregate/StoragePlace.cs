using CSharpFunctionalExtensions;
using SharedLibrary;

namespace DeliveryApp.Core.Domain.Model.CourierAggregate;

public class StoragePlace : Entity<Guid>
{
    /// <summary>
    /// Название места хранения
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    /// Допустимый объем
    /// </summary>
    public int TotalVolume { get; init; }

    /// <summary>
    /// Идентификатор заказа, который храниться в месте хранения
    /// </summary>
    public Guid? OrderId { get; private set; }
    
    /// <summary>
    /// Ctr
    /// </summary>
    private StoragePlace() { }

    /// <summary>
    /// Ctr
    /// </summary>
    /// <param name="id">Идентификатор</param>
    /// <param name="name">Название места хранения</param>
    /// <param name="totalVolume"> Допустимый объем</param>
    /// <param name="orderId">Идентификатор заказа, который храниться в месте хранения</param>
    private StoragePlace(Guid id, string name, int totalVolume, Guid? orderId) : base(id)
    {
        Name = name;
        TotalVolume = totalVolume;
        OrderId = orderId;
    }

    /// <summary>
    /// Метод создания нового места для хранения
    /// </summary>
    /// <param name="name">Название места хранения</param>
    /// <param name="totalVolume"> Допустимый объем</param>
    /// <param name="orderId">Идентификатор заказа, который храниться в месте хранения</param>
    /// <returns></returns>
    public static Result<StoragePlace, Error> Create(string name, int totalVolume, Guid? orderId)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Error.EmptyStringValue(nameof(name));

        if (totalVolume <= 0)
            return Error.NumberCannotBeNegative(nameof(totalVolume));

        return new StoragePlace(Guid.NewGuid(), name, totalVolume, orderId);
    }

    /// <summary>
    /// Проверяет можно ли в место для хранения поместить заказ 
    /// </summary>
    /// <param name="volume">Размер заказа</param>
    /// <returns><see langword="true"/> если заказ помещается, иначе <see langword="false"/></returns>
    public bool CanStore(int volume)
    {
        return !OrderId.HasValue && TotalVolume >= volume;
    }

    /// <summary>
    /// Поместить заказ в место для хранения
    /// </summary>
    /// <param name="orderId">Id заказа</param>
    /// <param name="volume">Размер заказа</param>
    /// <returns><see cref="Error"/> в случае ошибки</returns>
    public UnitResult<Error> Store(Guid orderId, int volume)
    {
        if (!CanStore(volume))
            return Errors.NotEnoughStorageCapacity();
        
        OrderId = orderId;
        return UnitResult.Success<Error>();
    }

    /// <summary>
    /// Очистить место для хранения
    /// </summary>
    /// <returns><see cref="Error"/> в случае ошибки</returns>
    public UnitResult<Error> Clear()
    {
        if (!OrderId.HasValue)
            return Errors.StoragePlaceIsEmpty();
        
        OrderId = null;
        return UnitResult.Success<Error>();
    }

    /// <summary>
    /// Проверяет есть ли заказ в месте хранения
    /// </summary>
    /// <returns><see langword="true"/> если заказ есть, иначе <see langword="false"/></returns>
    public bool IsOccupied()
    {
        return OrderId.HasValue;
    }
    
    /// <summary>
    /// Ошибки, которые может возвращать сущность
    /// </summary>
    public static class Errors
    {
        public static Error StoragePlaceIsEmpty()
        {
            return new Error($"storage.place.is.empty",
                $"Место хранения не содержит никаких товаров.");
        }
        
        public static Error NotEnoughStorageCapacity()
        {
            return new Error($"not.enough.storage.capacity",
                $"Недостаточно места что бы поместить заказ, либо заказ уже существует");
        }
    }
}