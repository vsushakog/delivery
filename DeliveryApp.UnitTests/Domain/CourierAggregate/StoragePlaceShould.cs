using DeliveryApp.Core.Domain.Model.CourierAggregate;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.CourierAggregate;

public class StoragePlaceShould
{
    public static IEnumerable<object[]> GetStoragePlaces()
    {
        yield return ["рюкзак", 1, null];
        yield return ["багажник", 1, Guid.NewGuid()];
    }

    public static IEnumerable<object[]> GetStoreErrors()
    {
        yield return [1, null, 2];
        yield return [2, Guid.NewGuid(), 1];
    }

    [Theory]
    [MemberData(nameof(GetStoragePlaces))]
    public void BeCreated(string name, int totalVolume, Guid? orderId)
    {
        // Act
        var storagePlace = StoragePlace.Create(name, totalVolume, orderId);

        // Assert 
        storagePlace.IsFailure.Should().BeFalse();
        storagePlace.Value.Name.Should().Be(name);
        storagePlace.Value.TotalVolume.Should().Be(totalVolume);
        storagePlace.Value.OrderId.Should().Be(orderId);
    }
    
    [Theory]
    [InlineData("", 11, "empty.string.value")]
    [InlineData("test", 0, "number.cannot.be.negative")]
    [InlineData("test", -1, "number.cannot.be.negative")]
    public void ReturnError(string name, int totalVolume, string errorCode)
    {
        // Act
        var storagePlace = StoragePlace.Create(name, totalVolume, null);

        // Assert 
        storagePlace.IsFailure.Should().BeTrue();
        storagePlace.Error.Code.Should().Be(errorCode);
    }

    [Fact]
    public void ReturnTrueToCanStoreIfEmpty()
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", 1, null);
        
        // Act
        var canStore = storagePlace.Value.CanStore(1);
        
        // Assert 
        canStore.Should().BeTrue();
    }
    
    [Fact]
    public void ReturnFalseToCanStoreIfNotEmpty()
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", 10, Guid.NewGuid());
        
        // Act
        var canStore = storagePlace.Value.CanStore(1);
        
        // Assert 
        canStore.Should().BeFalse();
    }
    
    [Fact]
    public void CanStore()
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", 10, null);
        var orderId = Guid.NewGuid();
        
        // Act
        var storeResult = storagePlace.Value.Store(orderId, 2);
        
        // Assert 
        storeResult.IsSuccess.Should().BeTrue();
        storagePlace.Value.OrderId.Should().Be(orderId);

    }
    
    [Theory]
    [MemberData(nameof(GetStoreErrors))]
    public void ReturnErrorOnStore(int totalVolume, Guid? orderId, int orderVolume)
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", totalVolume, orderId);
        
        // Act
        var storeResult = storagePlace.Value.Store(Guid.NewGuid(), orderVolume);
        
        // Assert 
        storeResult.IsSuccess.Should().BeFalse();
        storeResult.Error.Code.Should().Be("not.enough.storage.capacity");
    }

    [Fact]
    public void CanClear()
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", 10, Guid.NewGuid());
        
        // Act
        var clearResult = storagePlace.Value.Clear();
        
        // Assert 
        clearResult.IsSuccess.Should().BeTrue();
        storagePlace.Value.OrderId.Should().Be(null);
    }
    
    [Fact]
    public void ReturnErrorWhenClearEmptyStorage()
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", 10, null);
        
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
        var storagePlace = StoragePlace.Create("test", 10, Guid.NewGuid());
        
        // Act
        var isOccupied = storagePlace.Value.IsOccupied();
        
        // Assert 
        isOccupied.Should().BeTrue();
    }
    
    [Fact]
    public void ReturnFalseIfEmpty()
    {
        // Arrange
        var storagePlace = StoragePlace.Create("test", 10, null);
        
        // Act
        var isOccupied = storagePlace.Value.IsOccupied();
        
        // Assert 
        isOccupied.Should().BeFalse();
    }
}