using Ardalis.Result;
using GroceryStoreApi.Controllers;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

[TestFixture]
public class OperationsControllerTests
{
    private Mock<IOperationsService> _service = null!;
    private OperationsController _controller = null!;

    [SetUp]
    public void Setup()
    {
        _service = new Mock<IOperationsService>();
        _controller = new OperationsController(_service.Object);
    }

    [Test]
    public async Task CreateSale_WhenCreated_ReturnsCreatedResult()
    {
        var request = new CreateDailySaleRequest
        {
            ProductId = 10,
            Date = new DateOnly(2026, 4, 20),
            Quantity = 5,
            UnitPrice = 120m
        };
        var dto = new DailySaleDto(new DailySale
        {
            Id = 1,
            StoreId = 7,
            ProductId = 10,
            Product = CreateProduct(10, "Milk"),
            Date = request.Date,
            Quantity = request.Quantity,
            UnitCost = 90m,
            UnitPrice = request.UnitPrice
        });
        _service.Setup(s => s.CreateSaleAsync(7, request))
            .ReturnsAsync(Result<DailySaleDto>.Created(dto));

        var result = await _controller.CreateSale(7, request);

        Assert.That(result.Result, Is.InstanceOf<CreatedResult>());
        var created = (CreatedResult)result.Result!;
        Assert.That(created.Value, Is.EqualTo(dto));
    }

    [Test]
    public async Task CreateSale_WhenInvalid_ReturnsBadRequest()
    {
        var request = new CreateDailySaleRequest
        {
            ProductId = 10,
            Date = new DateOnly(2026, 4, 20),
            Quantity = 0,
            UnitPrice = 120m
        };
        _service.Setup(s => s.CreateSaleAsync(7, request))
            .ReturnsAsync(Result<DailySaleDto>.Invalid(new ValidationError
            {
                Identifier = "quantity",
                ErrorMessage = "Quantity must be greater than zero."
            }));

        var result = await _controller.CreateSale(7, request);

        Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
        var badRequest = (ObjectResult)result.Result!;
        Assert.That(badRequest.StatusCode, Is.EqualTo(400));
    }

    [Test]
    public async Task CreateLoss_WhenNotFound_ReturnsNotFound()
    {
        var request = new CreateDailyLossRequest
        {
            ProductId = 99,
            Date = new DateOnly(2026, 4, 20),
            Quantity = 1
        };
        _service.Setup(s => s.CreateLossAsync(7, request))
            .ReturnsAsync(Result<DailyLossDto>.NotFound("Stock item was not found."));

        var result = await _controller.CreateLoss(7, request);

        Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
        var notFound = (ObjectResult)result.Result!;
        Assert.That(notFound.StatusCode, Is.EqualTo(404));
    }

    [Test]
    public async Task CreateReceipt_WhenCreated_ReturnsCreatedResult()
    {
        var request = new CreateDailyReceiptRequest
        {
            ProductId = 11,
            Date = new DateOnly(2026, 4, 20),
            Quantity = 8,
            Cost = 640m
        };
        var dto = new DailyReceiptDto(new DailyReceipt
        {
            Id = 2,
            StoreId = 7,
            ProductId = 11,
            Product = CreateProduct(11, "Bread"),
            Date = request.Date,
            Quantity = request.Quantity,
            Cost = request.Cost
        });
        _service.Setup(s => s.CreateReceiptAsync(7, request))
            .ReturnsAsync(Result<DailyReceiptDto>.Created(dto));

        var result = await _controller.CreateReceipt(7, request);

        Assert.That(result.Result, Is.InstanceOf<CreatedResult>());
        var created = (CreatedResult)result.Result!;
        Assert.That(created.Value, Is.EqualTo(dto));
    }

    [Test]
    public async Task GetStatistics_WhenOk_ReturnsOkWithPayload()
    {
        var statistics = new StoreStatisticsDto()
        {
            SoldQuantity = 100,
            SalesRevenue = 10000m,
            SalesCost = 7000m,
            SalesProfit = 3000m,
            LostQuantity = 4,
            LossCost = 240m,
            ReceiptQuantity = 120,
            ReceiptsCost = 8400m,
        };
            
        var dto = new StoreReportDto
        {
            StoreId = 7,
            From = new DateOnly(2026, 3, 20),
            To = new DateOnly(2026, 4, 20),
            CurrentStockQuantity = 56,
            CurrentStockCost = 4200m,
            Statistics = statistics
        };
        _service.Setup(s => s.GetStatisticsAsync(7, null, null, null, null, null, null))
            .ReturnsAsync(Result<StoreReportDto>.Success(dto));

        var result = await _controller.GetStatistics(7);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var ok = (OkObjectResult)result.Result!;
        Assert.That(ok.Value, Is.EqualTo(dto));
    }

    [Test]
    public async Task GetStatistics_WhenConflict_ReturnsConflict()
    {
        var from = new DateOnly(2026, 4, 21);
        var to = new DateOnly(2026, 4, 20);
        _service.Setup(s => s.GetStatisticsAsync(7, from, to, null, null, null, null))
            .ReturnsAsync(Result<StoreReportDto>.Conflict("Invalid filters."));

        var result = await _controller.GetStatistics(7, from, to);

        Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
        var conflict = (ObjectResult)result.Result!;
        Assert.That(conflict.StatusCode, Is.EqualTo(409));
    }

    [Test]
    public async Task GetTopProducts_WhenOk_ReturnsOkWithPayload()
    {
        var top = new List<StockItemStatisticsDto>
        {
            new(10, 7, 1, "Молочный отдел") { Count = 12, Income = 1200m, SumCost = 840m }
        };
        _service.Setup(s => s.GetTopProducts(7, true, 5, null, null, null, null, null))
            .ReturnsAsync(Result<IEnumerable<StockItemStatisticsDto>>.Success(top));

        var result = await _controller.GetTopProducts(7, descending: true, count: 5);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var ok = (OkObjectResult)result.Result!;
        Assert.That(ok.Value, Is.EqualTo(top));
    }

    [Test]
    public async Task GetTopProducts_WhenInvalid_ReturnsBadRequest()
    {
        var from = new DateOnly(2026, 4, 25);
        var to = new DateOnly(2026, 4, 24);
        _service.Setup(s => s.GetTopProducts(7, false, 10, from, to, null, null, null))
            .ReturnsAsync(Result<IEnumerable<StockItemStatisticsDto>>.Invalid(new ValidationError
            {
                Identifier = "from",
                ErrorMessage = "`from` must be less than or equal to `to`."
            }));

        var result = await _controller.GetTopProducts(7, from, to);

        Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
        var invalid = (ObjectResult)result.Result!;
        Assert.That(invalid.StatusCode, Is.EqualTo(400));
    }

    [Test]
    public async Task GetAutomaticOrders_WhenOk_ReturnsOkWithPayload()
    {
        var payload = new[]
        {
            new AutomaticOrderDto(7, CreateProduct(10, "Milk"), 1, "Cold")
            {
                CurrentQuantity = 3,
                TargetQuantity = 10,
                SuggestedQuantity = 7,
                AverageDailySales = 2.5m,
                PlannedVolumeMl = 700
            }
        };
        _service.Setup(s => s.GetAutomaticOrdersAsync(7, null, 30, 7))
            .ReturnsAsync(Result<IEnumerable<AutomaticOrderDto>>.Success(payload));

        var result = await _controller.GetAutomaticOrders(7);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var ok = (OkObjectResult)result.Result!;
        Assert.That(ok.Value, Is.EqualTo(payload));
    }

    [Test]
    public async Task WriteOffExpiredStock_WhenOk_ReturnsOkWithPayload()
    {
        var payload = new[]
        {
            new DailyLossDto(new DailyLoss
            {
                Id = 3,
                StoreId = 7,
                ProductId = 10,
                Product = CreateProduct(10, "Milk"),
                Date = new DateOnly(2026, 4, 24),
                Quantity = 2,
                UnitCost = 80m
            })
        };
        _service.Setup(s => s.WriteOffExpiredStockAsync(7, null))
            .ReturnsAsync(Result<IEnumerable<DailyLossDto>>.Success(payload));

        var result = await _controller.WriteOffExpiredStock(7);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var ok = (OkObjectResult)result.Result!;
        Assert.That(ok.Value, Is.EqualTo(payload));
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
