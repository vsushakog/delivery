using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Domain.SharedKernel;
using FluentAssertions;
using SharedLibrary;
using Xunit;

namespace Tests.Domain.CourierAggregate;

public class StoragePlaceShould
{
    public static IEnumerable<object[]> GetStoreErrors()
    {
        yield return [Volume.Create(1).Value, null, Volume.Create(2).Value];
        yield return [Volume.Create(2).Value, Guid.NewGuid(), Volume.Create(1).Value];
    }

    [Fact]
    public void BeCreated()
    {
        var name = "рюкзак";
        var totalVolume = Volume.Create(1).Value;
        
        // Act
        var storagePlace = StoragePlace.Create(name, totalVolume);

        // Assert 
        storagePlace.IsFailure.Should().BeFalse();
        storagePlace.Value.Name.Should().Be(name);
        storagePlace.Value.TotalVolume.Should().Be(totalVolume);
        storagePlace.Value.OrderId.Should().BeNull();
    }
    
    [Fact]
    public void ReturnErrorOnCreate()
    {
        // Arrange
        var totalVolume = Volume.Create(11).Value;
        
        // Act
        var storagePlace = StoragePlace.Create(String.Empty, totalVolume);

        // Assert 
        storagePlace.IsFailure.Should().BeTrue();
        storagePlace.Error.Should().Be(Error.EmptyStringValue("name"));
    }

    [Fact]
    public void ReturnTrueToCanStoreIfEmpty()
    {
        // Arrange
        var volume = Volume.Create(1).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        
        // Act
        var canStore = storagePlace.Value.CanStore(volume);
        
        // Assert 
        canStore.IsFailure.Should().BeFalse();
        canStore.Value.Should().BeTrue();
    }
    
    [Fact]
    public void ReturnFalseToCanStoreIfNotEmpty()
    {
        // Arrange
        var volume = Volume.Create(10).Value;
        var orderVolume = Volume.Create(1).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        
        // Act
        storagePlace.Value.Store(Guid.NewGuid(), Volume.Create(1).Value);
        var canStore = storagePlace.Value.CanStore(orderVolume);
        
        // Assert 
        canStore.IsFailure.Should().BeFalse();
        canStore.Value.Should().BeFalse();
    }
    
    [Fact]
    public void CanStore()
    {
        // Arrange
        var volume = Volume.Create(10).Value;
        var orderVolume = Volume.Create(1).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        var orderId = Guid.NewGuid();
        
        // Act
        var storeResult = storagePlace.Value.Store(orderId, orderVolume);
        
        // Assert 
        storeResult.IsSuccess.Should().BeTrue();
        storagePlace.Value.OrderId.Should().Be(orderId);

    }
    
    [Theory]
    [MemberData(nameof(GetStoreErrors))]
    public void ReturnErrorOnStore(Volume totalVolume, Guid? orderId, Volume orderVolume)
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", totalVolume);
        
        // Act
        if (orderId.HasValue)
            storagePlace.Value.Store(Guid.NewGuid(), orderVolume);
                
        var storeResult = storagePlace.Value.Store(Guid.NewGuid(), orderVolume);
        
        // Assert 
        storeResult.IsSuccess.Should().BeFalse();
        storeResult.Error.Should().Be(StoragePlace.Errors.NotEnoughStorageCapacity());
    }

    [Fact]
    public void CanClear()
    {
        // Arrange
        var volume = Volume.Create(10).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        
        // Act
        storagePlace.Value.Store(Guid.NewGuid(), volume);
        var clearResult = storagePlace.Value.Clear();
        
        // Assert 
        clearResult.IsSuccess.Should().BeTrue();
        storagePlace.Value.OrderId.Should().Be(null);
    }
    
    [Fact]
    public void ReturnErrorWhenClearEmptyStorage()
    {
        // Arrange
        var volume = Volume.Create(10).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        
        // Act
        var clearResult = storagePlace.Value.Clear();
        
        // Assert 
        clearResult.IsSuccess.Should().BeFalse();
        clearResult.Error.Code.Should().Be("storage.place.is.empty");
    }
    
    [Fact]
    public void ReturnTrueIfNotEmpty()
    {
        // Arrange
        var volume = Volume.Create(10).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        
        // Act
        storagePlace.Value.Store(Guid.NewGuid(), volume);
        var isOccupied = storagePlace.Value.IsOccupied();
        
        // Assert 
        isOccupied.Should().BeTrue();
    }
    
    [Fact]
    public void ReturnFalseIfEmpty()
    {
        // Arrange
        var volume = Volume.Create(10).Value;
        var storagePlace = StoragePlace.Create("test", volume);
        
        // Act
        var isOccupied = storagePlace.Value.IsOccupied();
        
        // Assert 
        isOccupied.Should().BeFalse();
    }
}