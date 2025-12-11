using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Domain.Services;
using DeliveryApp.Core.Domain.SharedKernel;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.Services;

public class DispatchServiceTest
{
    [Fact]
    public void CanAssignOrder()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var orderLocation = Location.Create(1, 1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, orderLocation, volume).Value;
        
        var speed = Speed.Create(1).Value;
        var courierLocation = Location.Create(1, 1).Value;
        var courier = Courier.Create("test", speed, courierLocation).Value;

        var dispatcher = new DispatchService();

        // Act
        var winnerResult = dispatcher.Dispatch(order, [courier]);

        // Assert 
        winnerResult.IsSuccess.Should().BeTrue();
        winnerResult.Value.Id.Should().Be(courier.Id);
        courier.StoragePlaces.Should().ContainSingle().Which.OrderId.Should().Be(orderId);
        order.CourierId.Should().Be(courier.Id);
    }
    
    [Fact]
    public void CanAssignOrderWhenMultipleCouriers()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var orderLocation = Location.Create(1, 1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, orderLocation, volume).Value;
        
        var speedLooser = Speed.Create(1).Value;
        var courierLocationLooser = Location.Create(7, 7).Value;
        var courierLooser = Courier.Create("test", speedLooser, courierLocationLooser).Value;

        var speedWinner = Speed.Create(1).Value;
        var courierLocationWinner = Location.Create(2, 2).Value;
        var courierWinner = Courier.Create("test", speedWinner, courierLocationWinner).Value;
        
        var dispatcher = new DispatchService();

        // Act
        var winnerResult = dispatcher.Dispatch(order, [courierLooser, courierWinner]);

        // Assert 
        winnerResult.IsSuccess.Should().BeTrue();
        winnerResult.Value.Id.Should().Be(courierWinner.Id);
        courierWinner.StoragePlaces.Should().ContainSingle().Which.OrderId.Should().Be(orderId);
        courierLooser.StoragePlaces.Should().ContainSingle().Which.OrderId.Should().BeNull();
        order.CourierId.Should().Be(courierWinner.Id);
    }
    
    [Fact]
    public void CantAssignOrderAgain()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var orderLocation = Location.Create(1, 1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, orderLocation, volume).Value;
        
        var speed = Speed.Create(1).Value;
        var courierLocation = Location.Create(1, 1).Value;
        var courier = Courier.Create("test", speed, courierLocation).Value;
        courier.TakeOrder(order);
        
        var dispatcher = new DispatchService();

        // Act
        var winnerResult = dispatcher.Dispatch(order, [courier]);

        // Assert 
        winnerResult.IsSuccess.Should().BeFalse();
        winnerResult.Error.Should().Be(DispatchService.Errors.NoAvailableCouriers());
    }
}