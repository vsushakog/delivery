using DeliveryApp.Core.Domain.Model.CourierAggregate;
using DeliveryApp.Core.Domain.Model.OrderAggregate;
using DeliveryApp.Core.Domain.SharedKernel;
using DeliveryApp.Infrastructure.Adapters.Postgres;
using DeliveryApp.Infrastructure.Adapters.Postgres.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace DeliveryApp.IntegrationTests.Repositories;

public class OrderRepositoryShould : IAsyncLifetime
{
    /// <summary>
    ///     Настройка Postgres из библиотеки TestContainers
    /// </summary>
    /// <remarks>По сути это Docker контейнер с Postgres</remarks>
    private readonly PostgreSqlContainer _postgreSqlContainer = new PostgreSqlBuilder()
        .WithImage("postgres:14.7")
        .WithDatabase("delivery")
        .WithUsername("username")
        .WithPassword("secret")
        .WithCleanUp(true)
        .Build();

    private ApplicationDbContext _context;

    /// <summary>
    ///     Инициализируем окружение
    /// </summary>
    /// <remarks>Вызывается перед каждым тестом</remarks>
    public async Task InitializeAsync()
    {
        //Стартуем БД (библиотека TestContainers запускает Docker контейнер с Postgres)
        await _postgreSqlContainer.StartAsync();

        //Накатываем миграции и справочники
        var contextOptions = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(
            _postgreSqlContainer.GetConnectionString(),
            sqlOptions => { sqlOptions.MigrationsAssembly("DeliveryApp.Infrastructure"); }).Options;

        _context = new ApplicationDbContext(contextOptions);
        await _context.Database.MigrateAsync();
    }

    /// <summary>
    ///     Уничтожаем окружение
    /// </summary>
    /// <remarks>Вызывается после каждого теста</remarks>
    public async Task DisposeAsync()
    {
        await _postgreSqlContainer.DisposeAsync().AsTask();
    }

    [Fact]
    public async Task CanAddOrder()
    {
        //Arrange
        var orderId = Guid.NewGuid();
        var location = Location.Create(1, 1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, location, volume).Value;

        //Act
        var orderRepository = new OrderRepository(_context);
        await orderRepository.AddAsync(order, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getOrderResult = await orderRepository
            .GetByIdAsync(order.Id, CancellationToken.None);

        getOrderResult.HasValue.Should().BeTrue();
        var orderFromDb = getOrderResult.Value;
        order.Should().BeEquivalentTo(orderFromDb);
    }
    
    [Fact]
    public async Task CanGetById()
    {
        //Arrange
        var orderId = Guid.NewGuid();
        var location = Location.Create(1, 1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, location, volume).Value;

        //Act
        var orderRepository = new OrderRepository(_context);
        await orderRepository.AddAsync(order, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getOrderResult = await orderRepository
            .GetByIdAsync(order.Id, CancellationToken.None);

        getOrderResult.HasValue.Should().BeTrue();
        var orderFromDb = getOrderResult.Value;
        order.Should().BeEquivalentTo(orderFromDb);
    }
    
    [Fact]
    public async Task CanGetAssignedIfEmpty()
    {
        //Arrange
        var orderId = Guid.NewGuid();
        var location = Location.Create(1, 1).Value;
        var volume = Volume.Create(1).Value;
        var order = Order.Create(orderId, location, volume).Value;

        //Act
        var orderRepository = new OrderRepository(_context);
        await orderRepository.AddAsync(order, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getOrderResult = await orderRepository
            .GetAssignedAsync(CancellationToken.None);

        getOrderResult.Should().BeEmpty();
    }
    
    [Fact]
    public async Task CanGetAssignedIfOne()
    {
        //Arrange
        var volume1 = Volume.Create(1).Value;
        var orderId1 = Guid.NewGuid();
        var location1 = Location.Create(1, 1).Value;
        var order1 = Order.Create(orderId1, location1, volume1).Value;
        
        var volume2 = Volume.Create(1).Value;
        var orderId2 = Guid.NewGuid();
        var location2 = Location.Create(1, 1).Value;
        var order2 = Order.Create(orderId2, location2, volume2).Value;

        var speed = Speed.Create(1).Value;
        var courier = Courier.Create("test", speed, location1).Value;
        order1.Assign(courier);
        
        //Act
        var orderRepository = new OrderRepository(_context);
        await orderRepository.AddAsync(order1, CancellationToken.None);
        await orderRepository.AddAsync(order2, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getOrderResult = await orderRepository
            .GetAssignedAsync(CancellationToken.None);

        getOrderResult.Should().ContainSingle().Which.Should().BeEquivalentTo(order1);
    }
    
    
    [Fact]
    public async Task CanGetAssignedIfMultiple()
    {
        //Arrange
        var volume1 = Volume.Create(1).Value;
        var orderId1 = Guid.NewGuid();
        var location1 = Location.Create(1, 1).Value;
        var order1 = Order.Create(orderId1, location1, volume1).Value;
        
        var volume2 = Volume.Create(1).Value;
        var orderId2 = Guid.NewGuid();
        var location2 = Location.Create(1, 1).Value;
        var order2 = Order.Create(orderId2, location2, volume2).Value;

        var speed = Speed.Create(1).Value;
        var courier1 = Courier.Create("test", speed, location1).Value;
        var courier2 = Courier.Create("test", speed, location2).Value;
        order1.Assign(courier1);
        order2.Assign(courier2);
        
        //Act
        var orderRepository = new OrderRepository(_context);
        
        await orderRepository.AddAsync(order1, CancellationToken.None);
        await orderRepository.AddAsync(order2, CancellationToken.None);
        
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getOrderResult = await orderRepository
            .GetAssignedAsync(CancellationToken.None);

        getOrderResult.Should().HaveCount(2);
    }
}