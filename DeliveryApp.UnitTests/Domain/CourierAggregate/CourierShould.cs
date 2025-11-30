using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Domain.SharedKernel;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.CourierAggregate;

public class CourierShould
{
    public static IEnumerable<object[]> GetLocationSources()
    {
        yield return [Location.Create(1,1).Value, Location.Create(1,2).Value, Speed.Create(1).Value, 1];
        yield return [Location.Create(1,1).Value, Location.Create(1,3).Value, Speed.Create(1).Value, 2];
        yield return [Location.Create(1,1).Value, Location.Create(1,3).Value, Speed.Create(2).Value, 1];
        yield return [Location.Create(1,1).Value, Location.Create(2,1).Value, Speed.Create(1).Value, 1];
        yield return [Location.Create(1,1).Value, Location.Create(2,2).Value, Speed.Create(1).Value, 2];
        yield return [Location.Create(1,1).Value, Location.Create(1,4).Value, Speed.Create(2).Value, 2];
        yield return [Location.Create(1,1).Value, Location.Create(5,5).Value, Speed.Create(2).Value, 4];
    }

    public static IEnumerable<object[]> GetMoveSources()
    {
        yield return [Location.Create(1,1).Value, Location.Create(1,2).Value, Speed.Create(1).Value, Location.Create(1,2).Value];
        yield return [Location.Create(1,1).Value, Location.Create(1,3).Value, Speed.Create(1).Value, Location.Create(1,2).Value];
        yield return [Location.Create(1,3).Value, Location.Create(1,1).Value, Speed.Create(1).Value, Location.Create(1,2).Value];
        yield return [Location.Create(1,1).Value, Location.Create(1,2).Value, Speed.Create(4).Value, Location.Create(1,2).Value];
        yield return [Location.Create(1,2).Value, Location.Create(1,1).Value, Speed.Create(4).Value, Location.Create(1,1).Value];
        yield return [Location.Create(1,1).Value, Location.Create(2,1).Value, Speed.Create(4).Value, Location.Create(2,1).Value];
        yield return [Location.Create(1,1).Value, Location.Create(4,1).Value, Speed.Create(1).Value, Location.Create(2,1).Value];
        yield return [Location.Create(4,1).Value, Location.Create(1,1).Value, Speed.Create(1).Value, Location.Create(3,1).Value];
        yield return [Location.Create(1,1).Value, Location.Create(2,2).Value, Speed.Create(2).Value, Location.Create(2,2).Value];
        yield return [Location.Create(1,1).Value, Location.Create(2,3).Value, Speed.Create(2).Value, Location.Create(2,2).Value];
    }

    [Fact]
    public void BeCreated()
    {
        // Arrange
        var name = "test";
        var location = Location.Create(1,1).Value;
        var speed = Speed.Create(1).Value;
        
        // Act
        var courier = Courier.Create(name, speed, location);

        // Assert 
        courier.IsFailure.Should().BeFalse();
        courier.Value.Location.Should().Be(location);
        courier.Value.Speed.Should().Be(speed);
        courier.Value.StoragePlaces.Should().ContainSingle();
    }

    [Fact]
    public void BeAbleToAddStoragePlace()
    {
        // Arrange
        var name = "test";
        var location = Location.Create(1,1).Value;
        var speed = Speed.Create(1).Value;
        var volume = Volume.Create(10).Value;
        var courier = Courier.Create(name, speed, location);
        
        // Act
        var addStoragePlaceResult = courier.Value.AddStoragePlace("test", volume);
        
        // Assert 
        addStoragePlaceResult.IsSuccess.Should().BeTrue();
        courier.Value.StoragePlaces.Should().HaveCount(2);
    }
    
    [Fact]
    public void ReturnTrueOnTakeOrder()
    {
        // Arrange
        var name = "test";
        var location = Location.Create(1,1).Value;
        var speed = Speed.Create(1).Value;
        var courier = Courier.Create(name, speed, location);
        var orderId = Guid.NewGuid();
        var volume = Volume.Create(10).Value;
        var order = Order.Create(orderId, courier.Value.Location, volume);
        
        // Act
        var takeOrderResult = courier.Value.TakeOrder(order.Value);
        
        // Assert 
        takeOrderResult.IsSuccess.Should().BeTrue();
        courier.Value.StoragePlaces.Single().OrderId.Should().Be(orderId);
    }
    
    [Fact]
    public void ReturnFalseOnTakeOrder()
    {
        // Arrange
        var name = "test";
        var location = Location.Create(1,1).Value;
        var speed = Speed.Create(1).Value;
        var courier = Courier.Create(name, speed, location);
        var orderId = Guid.NewGuid();
        var volume = Volume.Create(11).Value;
        var order = Order.Create(orderId, courier.Value.Location, volume);
        
        // Act
        var takeOrderResult = courier.Value.TakeOrder(order.Value);
        
        // Assert 
        takeOrderResult.IsSuccess.Should().BeFalse();
        courier.Value.StoragePlaces.Single().OrderId.Should().BeNull();
    }
    
    [Fact]
    public void BeAbleToCompleteOrder()
    {
        // Arrange
        var name = "test";
        var location = Location.Create(1,1).Value;
        var speed = Speed.Create(1).Value;
        var courier = Courier.Create(name, speed, location);
        var orderId = Guid.NewGuid();
        var volume = Volume.Create(10).Value;
        var order = Order.Create(orderId, courier.Value.Location, volume);
        
        // Act
        courier.Value.TakeOrder(order.Value);
        var completeOrderResult = courier.Value.CompleteOrder(order.Value);
        
        // Assert 
        completeOrderResult.IsSuccess.Should().BeTrue();
        courier.Value.StoragePlaces.Single().OrderId.Should().BeNull();
    }
    
    [Theory]
    [MemberData(nameof(GetLocationSources))]
    public void BeAbleToCalculateTimeToLocation(
        Location courierLocation,
        Location orderLocation,
        Speed courierSpeed,
        int result)
    {
        // Arrange
        var name = "test";
        var courier = Courier.Create(name, courierSpeed, courierLocation);
        
        // Act
        var completeOrderResult = courier.Value.CalculateTimeToLocation(orderLocation);
        
        // Assert 
        completeOrderResult.IsSuccess.Should().BeTrue();
        completeOrderResult.Value.Should().Be(result);
    }
    
    [Theory]
    [MemberData(nameof(GetMoveSources))]
    public void BeAbleToMoveToNewLocation(
        Location courierLocation,
        Location orderLocation,
        Speed courierSpeed,
        Location result)
    {
        // Arrange
        var name = "test";
        var courier = Courier.Create(name, courierSpeed, courierLocation);
        
        // Act
        var completeOrderResult = courier.Value.Move(orderLocation);
        
        // Assert 
        completeOrderResult.IsSuccess.Should().BeTrue();
        courier.Value.Location.Should().Be(result);
    }
}