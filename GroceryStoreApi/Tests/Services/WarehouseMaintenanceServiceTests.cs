using Ardalis.Result;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Moq;
using Microsoft.Extensions.Logging;

namespace Tests.Services;

[TestFixture]
public class WarehouseMaintenanceServiceTests
{
    private Mock<IStoresRepository> _storesRepository = null!;
    private Mock<IOperationsRepository> _operationsRepository = null!;
    private WarehouseMaintenanceService _service = null!;

    [SetUp]
    public void Setup()
    {
        _storesRepository = new Mock<IStoresRepository>();
        _operationsRepository = new Mock<IOperationsRepository>();
        var logger = Mock.Of<ILogger<WarehouseMaintenanceService>>();
        _service = new WarehouseMaintenanceService(_storesRepository.Object, _operationsRepository.Object, logger);
    }

    [Test]
    public async Task RunExpiredStockWriteOffAsync_CallsRepositoryForEachStore()
    {
        var asOf = new DateOnly(2026, 6, 21);
        _storesRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(Result<IEnumerable<Store>>.Success(new[]
            {
                new Store { Id = 1, Title = "One", Address = "Addr 1", Inn = "1234567890" },
                new Store { Id = 2, Title = "Two", Address = "Addr 2", Inn = "1234567891" }
            }));

        _operationsRepository.Setup(r => r.WriteOffExpiredStockAsync(1, asOf))
            .ReturnsAsync(Result<IEnumerable<DailyLoss>>.Success(Array.Empty<DailyLoss>()));
        _operationsRepository.Setup(r => r.WriteOffExpiredStockAsync(2, asOf))
            .ReturnsAsync(Result<IEnumerable<DailyLoss>>.Success(Array.Empty<DailyLoss>()));

        await _service.RunExpiredStockWriteOffAsync(asOf);

        _operationsRepository.Verify(r => r.WriteOffExpiredStockAsync(1, asOf), Times.Once);
        _operationsRepository.Verify(r => r.WriteOffExpiredStockAsync(2, asOf), Times.Once);
    }
}
