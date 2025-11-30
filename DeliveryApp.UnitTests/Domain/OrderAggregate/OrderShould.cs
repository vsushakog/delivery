using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Domain.SharedKernel;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.OrderAggregate;

public class OrderShould
{
    [Fact]
    public void BeCreated()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var location = Location.Create(1,1).Value;
        var volume = Volume.Create(1).Value;
        
        // Act
        var order = Order.Create(orderId, location, volume);

        // Assert 
        order.IsFailure.Should().BeFalse();
        order.Value.Id.Should().Be(orderId);
        order.Value.Location.Should().Be(location);
        order.Value.Volume.Should().Be(volume);
        order.Value.Status.Should().Be(Status.Created);
        order.Value.CourierId.Should().BeNull();
    }

    [Fact]
    public void BeAssigned()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var location = Location.Create(1,1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, location, volume);
        var courier = Courier.Create("test", Speed.Create(1).Value, location);
        
        // Act
        var assignResult = order.Value.Assign(courier.Value);
        
        // Assert 
        assignResult.IsSuccess.Should().BeTrue();
        order.Value.Status.Should().Be(Status.Assigned);
        order.Value.CourierId!.Value.Should().Be(courier.Value.Id);
    }
    
    [Fact]
    public void ReturnErrorOnAssigment()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var location = Location.Create(1,1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, location, volume);
        var courier1 = Courier.Create("test", Speed.Create(1).Value, location);
        var courier2 = Courier.Create("test", Speed.Create(1).Value, location);
        
        // Act
        order.Value.Assign(courier1.Value);
        var assignResult = order.Value.Assign(courier2.Value);
        
        // Assert 
        assignResult.IsSuccess.Should().BeFalse();
        order.Value.Status.Should().Be(Status.Assigned);
        order.Value.CourierId!.Value.Should().Be(courier1.Value.Id);
    }
}