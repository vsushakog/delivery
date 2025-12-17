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

public class CourierRepositoryShould : IAsyncLifetime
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
    public async Task CanAddCourier()
    {
        //Arrange
        var speed = Speed.Create(1).Value;
        var location = Location.Create(1, 1).Value;
        var courier = Courier.Create("test", speed, location).Value;

        //Act
        var courierRepository = new CourierRepository(_context);
        await courierRepository.AddAsync(courier, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getCourierResult = await courierRepository
            .GetByIdAsync(courier.Id, CancellationToken.None);

        getCourierResult.HasValue.Should().BeTrue();
        var courierFromDb = getCourierResult.Value;
        courier.Should().BeEquivalentTo(courierFromDb);
    }
    
    [Fact]
    public async Task CanGetById()
    {
        //Arrange
        var speed = Speed.Create(1).Value;
        var location = Location.Create(1, 1).Value;
        var courier = Courier.Create("test", speed, location).Value;

        //Act
        var courierRepository = new CourierRepository(_context);
        await courierRepository.AddAsync(courier, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getCourierResult = await courierRepository
            .GetByIdAsync(courier.Id, CancellationToken.None);

        getCourierResult.HasValue.Should().BeTrue();
        var courierFromDb = getCourierResult.Value;
        courier.Should().BeEquivalentTo(courierFromDb);
    }
    
    [Fact]
    public async Task CanGetFree()
    {
        //Arrange
        var speed = Speed.Create(1).Value;
        var location = Location.Create(1, 1).Value;
        var courier = Courier.Create("test", speed, location).Value;

        //Act
        var courierRepository = new CourierRepository(_context);
        await courierRepository.AddAsync(courier, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getFreeCouriersResult = await courierRepository
            .GetFreeCouriersAsync(CancellationToken.None);

        getFreeCouriersResult.HasValue.Should().BeTrue();
        getFreeCouriersResult.Value.Should().Contain(courier);
    }
    
    [Fact]
    public async Task CannotGetFree()
    {
        //Arrange
        var speed = Speed.Create(1).Value;
        var location = Location.Create(1, 1).Value;
        var courier = Courier.Create("test", speed, location).Value;

        var volume = Volume.Create(1).Value;
        var orderId = Guid.NewGuid();
        var locationOrder = Location.Create(1, 1).Value;
        var order = Order.Create(orderId, locationOrder, volume).Value;
        courier.TakeOrder(order);
        
        //Act
        var courierRepository = new CourierRepository(_context);
        await courierRepository.AddAsync(courier, CancellationToken.None);
        var unitOfWork = new UnitOfWork(_context);
        await unitOfWork.SaveChangesAsync();

        //Assert
        var getFreeCouriersResult = await courierRepository
            .GetFreeCouriersAsync(CancellationToken.None);

        getFreeCouriersResult.HasValue.Should().BeTrue();
        getFreeCouriersResult.Value.Should().BeEmpty();
    }
}