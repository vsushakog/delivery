using DeliveryApp.Core.Domain.SharedKernel;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.SharedKernel;

public class LocationShould
{
    [Fact]
    public void BeCreated()
    {
        // Arrange
        var x = 1;
        var y = 1;
        
        // Act
        var location = Location.Create(x, y);

        // Assert 
        location.Value.X.Should().Be(x);
        location.Value.Y.Should().Be(y);
    }
    
    [Fact]
    public void ReturnErrorWhenXIsAboveMaximum()
    {
        // Arrange
        var x = 11;
        var y = 1;
        
        // Act
        var location = Location.Create(x, y);

        // Assert 
        location.IsSuccess.Should().BeFalse();
        location.Error.Code.Should().Be("value.is.out.of.range");
    }
    
    [Fact]
    public void ReturnErrorWhenXIsBelowMinimum()
    {
        // Arrange
        var x = 0;
        var y = 1;
        
        // Act
        var location = Location.Create(x, y);

        // Assert 
        location.IsSuccess.Should().BeFalse();
        location.Error.Code.Should().Be("value.is.out.of.range");
    }
    
    [Fact]
    public void ReturnErrorWhenYIsAboveMaximum()
    {
        // Arrange
        var x = 1;
        var y = 11;
        
        // Act
        var location = Location.Create(x, y);

        // Assert 
        location.IsSuccess.Should().BeFalse();
        location.Error.Code.Should().Be("value.is.out.of.range");
    }
    
    [Fact]
    public void ReturnErrorWhenYIsBelowMinimum()
    {
        // Arrange
        var x = 1;
        var y = 0;
        
        // Act
        var location = Location.Create(x, y);

        // Assert 
        location.IsSuccess.Should().BeFalse();
        location.Error.Code.Should().Be("value.is.out.of.range");
    }
    
    [Theory]
    [InlineData(1, 1, 10,1,9)]
    [InlineData(1, 1, 1,10,9)]
    [InlineData(10, 1, 1,1,9)]
    [InlineData(1, 10, 1,1,9)]
    [InlineData(4, 9, 2,6,5)]
    [InlineData(4, 9, 6,6,5)]
    public void CalculateDistance(
        int departureX, 
        int departureY,
        int destinationX, 
        int destinationY,
        int expectedDistance)
    {
        // Arrange
        var departure = Location.Create(departureX, departureY);
        var destination = Location.Create(destinationX, destinationY);
        
        // Act
        var distance = departure.Value.CalculateDistanceTo(destination.Value);
        
        // Assert 
        distance.Value.Should().Be(expectedDistance);
    }
}