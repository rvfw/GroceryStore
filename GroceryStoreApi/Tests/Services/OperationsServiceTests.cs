using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Moq;

namespace Tests.Services;

[TestFixture]
public class OperationsServiceTests
{
    private Mock<IOperationsRepository> _repository = null!;
    private OperationsService _service = null!;

    [SetUp]
    public void Setup()
    {
        _repository = new Mock<IOperationsRepository>();
        _service = new OperationsService(_repository.Object);
    }

    [Test]
    public async Task CreateSaleAsync_WhenCreated_MapsToDailySaleDto()
    {
        var request = new CreateDailySaleRequest
        {
            ProductId = 1,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 3,
            UnitPrice = 120m
        };
        _repository.Setup(r => r.CreateSaleAsync(It.IsAny<DailySale>()))
            .ReturnsAsync(Result<DailySale>.Created(new DailySale
            {
                Id = 10,
                StoreId = 5,
                ProductId = 1,
                GroupId = 4,
                Product = CreateProduct(1, "Milk"),
                Date = request.Date,
                Quantity = request.Quantity,
                UnitCost = 90m,
                UnitPrice = request.UnitPrice
            }));

        var result = await _service.CreateSaleAsync(5, request);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.EqualTo(10));
        Assert.That(result.Value.StoreId, Is.EqualTo(5));
        Assert.That(result.Value.GroupId, Is.EqualTo(4));
        Assert.That(result.Value.Product.Id, Is.EqualTo(1));
        _repository.Verify(r => r.CreateSaleAsync(It.Is<DailySale>(s =>
            s.StoreId == 5 &&
            s.ProductId == request.ProductId &&
            s.Quantity == request.Quantity &&
            s.UnitPrice == request.UnitPrice
        )), Times.Once);
    }

    [Test]
    public async Task CreateLossAsync_WhenRepositoryNotFound_ReturnsNotFound()
    {
        var request = new CreateDailyLossRequest
        {
            ProductId = 999,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 1
        };
        _repository.Setup(r => r.CreateLossAsync(It.IsAny<DailyLoss>()))
            .ReturnsAsync(Result<DailyLoss>.NotFound("Stock item not found."));

        var result = await _service.CreateLossAsync(5, request);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateReceiptAsync_WhenCreated_MapsToDailyReceiptDto()
    {
        var request = new CreateDailyReceiptRequest
        {
            ProductId = 2,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 10,
            Cost = 500m
        };
        _repository.Setup(r => r.CreateReceiptAsync(It.IsAny<DailyReceipt>()))
            .ReturnsAsync(Result<DailyReceipt>.Created(new DailyReceipt
            {
                Id = 11,
                StoreId = 7,
                ProductId = 2,
                GroupId = 6,
                Product = CreateProduct(2, "Bread"),
                Date = request.Date,
                Quantity = request.Quantity,
                Cost = request.Cost
            }));

        var result = await _service.CreateReceiptAsync(7, request);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.EqualTo(11));
        Assert.That(result.Value.StoreId, Is.EqualTo(7));
        Assert.That(result.Value.GroupId, Is.EqualTo(6));
        Assert.That(result.Value.Cost, Is.EqualTo(500m));
    }

    [Test]
    public async Task GetStatisticsAsync_WhenFromGreaterThanTo_ReturnsInvalidAndDoesNotCallRepository()
    {
        var from = new DateOnly(2026, 4, 25);
        var to = new DateOnly(2026, 4, 24);

        var result = await _service.GetStatisticsAsync(5, from, to);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Invalid));
        _repository.Verify(r => r.GetStatisticsAsync(
            It.IsAny<int>(),
            It.IsAny<DateOnly>(),
            It.IsAny<DateOnly>(),
            It.IsAny<StatisticsFilters>()), Times.Never);
    }

    [Test]
    public async Task GetStatisticsAsync_WhenValid_PassesFiltersToRepository()
    {
        var from = new DateOnly(2026, 4, 1);
        var to = new DateOnly(2026, 4, 24);
        _repository.Setup(r => r.GetStatisticsAsync(
                5,
                from,
                to,
                It.Is<StatisticsFilters>(f =>
                    f.productId == 10 &&
                    f.groupId == 20 &&
                    f.categoryId == 30 &&
                    f.producerId == 40)))
            .ReturnsAsync(Result<StoreReportDto>.Success(new StoreReportDto
            {
                StoreId = 5,
                From = from,
                To = to,
                ProductId = 10,
                GroupId = 20,
                CategoryId = 30,
                ProducerId = 40,
                Statistics = new StoreStatisticsDto()
            }));

        var result = await _service.GetStatisticsAsync(
            5,
            from,
            to,
            productId: 10,
            groupId: 20,
            categoryId: 30,
            producerId: 40);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        Assert.That(result.Value.StoreId, Is.EqualTo(5));
        _repository.Verify(r => r.GetStatisticsAsync(
            5,
            from,
            to,
            It.Is<StatisticsFilters>(f =>
                f.productId == 10 &&
                f.groupId == 20 &&
                f.categoryId == 30 &&
                f.producerId == 40)), Times.Once);
    }

    [Test]
    public async Task GetTopProducts_WhenFromGreaterThanTo_ReturnsInvalidAndDoesNotCallRepository()
    {
        var from = new DateOnly(2026, 4, 25);
        var to = new DateOnly(2026, 4, 24);

        var result = await _service.GetTopProducts(5, false, 10, from, to);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Invalid));
        _repository.Verify(r => r.GetTopProducts(
            It.IsAny<int>(),
            It.IsAny<StatisticsFilters>(),
            It.IsAny<DateOnly>(),
            It.IsAny<DateOnly>(),
            It.IsAny<bool>(),
            It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task GetTopProducts_WhenValid_PassesEffectiveDatesAndFiltersToRepository()
    {
        var from = new DateOnly(2026, 4, 1);
        var to = new DateOnly(2026, 4, 24);
        var payload = new List<StockItemStatisticsDto> { new(1, 5, null, null) { Count = 2, Income = 200m, SumCost = 120m } };

        _repository.Setup(r => r.GetTopProducts(
                5,
                It.Is<StatisticsFilters>(f =>
                    f.productId == null &&
                    f.groupId == 20 &&
                    f.categoryId == 30 &&
                    f.producerId == 40),
                from,
                to,
                true,
                7))
            .ReturnsAsync(Result<IEnumerable<StockItemStatisticsDto>>.Success(payload));

        var result = await _service.GetTopProducts(
            5,
            descending: true,
            count: 7,
            from: from,
            to: to,
            groupId: 20,
            categoryId: 30,
            producerId: 40);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        Assert.That(result.Value.Count(), Is.EqualTo(1));
        _repository.Verify(r => r.GetTopProducts(
            5,
            It.Is<StatisticsFilters>(f =>
                f.productId == null &&
                f.groupId == 20 &&
                f.categoryId == 30 &&
                f.producerId == 40),
            from,
            to,
            true,
            7), Times.Once);
    }

    [Test]
    public async Task GetAutomaticOrdersAsync_WhenValid_PassesArgumentsAndMaps()
    {
        var asOf = new DateOnly(2026, 4, 24);
        var payload = new[]
        {
            new AutomaticOrderDto(5, CreateProduct(1, "Milk"), 20, "Cold") { CurrentQuantity = 3, TargetQuantity = 10, SuggestedQuantity = 7, AverageDailySales = 2.5m, PlannedVolumeMl = 700 }
        };

        _repository.Setup(r => r.GetAutomaticOrdersAsync(5, asOf, 14, 7))
            .ReturnsAsync(Result<IEnumerable<AutomaticOrderDto>>.Success(payload));

        var result = await _service.GetAutomaticOrdersAsync(5, asOf, 14, 7);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        Assert.That(result.Value.First().SuggestedQuantity, Is.EqualTo(7));
        _repository.Verify(r => r.GetAutomaticOrdersAsync(5, asOf, 14, 7), Times.Once);
    }

    [Test]
    public async Task WriteOffExpiredStockAsync_WhenSuccess_MapsToDtos()
    {
        var asOf = new DateOnly(2026, 4, 24);
        var payload = new[]
        {
            new DailyLoss
            {
                Id = 1,
                StoreId = 5,
                ProductId = 1,
                Product = CreateProduct(1, "Milk"),
                Date = asOf,
                Quantity = 4,
                UnitCost = 80m
            }
        };

        _repository.Setup(r => r.WriteOffExpiredStockAsync(5, asOf))
            .ReturnsAsync(Result<IEnumerable<DailyLoss>>.Success(payload));

        var result = await _service.WriteOffExpiredStockAsync(5, asOf);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        Assert.That(result.Value.First().Quantity, Is.EqualTo(4));
        _repository.Verify(r => r.WriteOffExpiredStockAsync(5, asOf), Times.Once);
    }

    private static Product CreateProduct(int id, string title)
    {
        return new Product
        {
            Id = id,
            Title = title,
            CategoryId = 1,
            Category = new Category { Id = 1, Title = "Category" },
            ProducerId = 1,
            Producer = new Producer { Id = 1, Title = "Producer" }
        };
    }
}
