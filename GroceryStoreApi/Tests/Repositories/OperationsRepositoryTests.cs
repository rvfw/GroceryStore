using Ardalis.Result;
using GroceryStoreApi.Data;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Tests.Repositories;

[TestFixture]
public class OperationsRepositoryTests
{
    private ApplicationDbContext _context = null!;
    private OperationsRepository _repository = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _context = new ApplicationDbContext(options);
        _repository = new OperationsRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task CreateSaleAsync_WhenEnoughStock_DecreasesStockAndReturnsCreated()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 10, cost: 70m);
        var sale = new DailySale
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 4,
            UnitPrice = 120m
        };

        var result = await _repository.CreateSaleAsync(sale);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.UnitCost, Is.EqualTo(70m));
        var stock = await _context.StockItems.SingleAsync(x => x.StoreId == seed.StoreId && x.ProductId == seed.ProductId);
        Assert.That(stock.Count, Is.EqualTo(6));
    }

    [Test]
    public async Task CreateLossAsync_WhenInsufficientStock_ReturnsInvalid()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 2, cost: 50m);
        var loss = new DailyLoss
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 5
        };

        var result = await _repository.CreateLossAsync(loss);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Invalid));
    }

    [Test]
    public async Task CreateReceiptAsync_WhenStockItemExists_UpdatesCountAndAverageCost()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 10, cost: 100m);
        var receipt = new DailyReceipt
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 5,
            Cost = 250m
        };

        var result = await _repository.CreateReceiptAsync(receipt);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        var stock = await _context.StockItems.SingleAsync(x => x.StoreId == seed.StoreId && x.ProductId == seed.ProductId);
        Assert.That(stock.Count, Is.EqualTo(15));
        Assert.That(stock.Cost, Is.EqualTo(83.33m).Within(0.01m));
    }

    [Test]
    public async Task CreateReceiptAsync_WhenStockItemMissing_CreatesStockItem()
    {
        var (storeId, productId) = await SeedStoreAndProductOnlyAsync();
        var receipt = new DailyReceipt
        {
            StoreId = storeId,
            ProductId = productId,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 8,
            Cost = 560m
        };

        var result = await _repository.CreateReceiptAsync(receipt);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        var stock = await _context.StockItems.SingleAsync(x => x.StoreId == storeId && x.ProductId == productId);
        Assert.That(stock.Count, Is.EqualTo(8));
        Assert.That(stock.Cost, Is.EqualTo(70m));
    }

    [Test]
    public async Task GetStatisticsAsync_WhenDataExists_ReturnsAggregatedReport()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 20, cost: 50m);
        _context.DailySales.Add(new DailySale
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            Product = seed.Product,
            Date = new DateOnly(2026, 4, 10),
            Quantity = 5,
            UnitCost = 50m,
            UnitPrice = 80m
        });
        _context.DailyLosses.Add(new DailyLoss
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            Product = seed.Product,
            Date = new DateOnly(2026, 4, 11),
            Quantity = 2,
            UnitCost = 50m
        });
        _context.DailyReceipts.Add(new DailyReceipt
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            Product = seed.Product,
            Date = new DateOnly(2026, 4, 12),
            Quantity = 4,
            Cost = 240m
        });
        await _context.SaveChangesAsync();

        var result = await _repository.GetStatisticsAsync(
            seed.StoreId,
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30),
            new StatisticsFilters { productId = seed.ProductId });

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        Assert.That(result.Value.StoreId, Is.EqualTo(seed.StoreId));
        Assert.That(result.Value.Statistics.SoldQuantity, Is.EqualTo(5));
        Assert.That(result.Value.Statistics.SalesRevenue, Is.EqualTo(400m));
        Assert.That(result.Value.Statistics.SalesCost, Is.EqualTo(250m));
        Assert.That(result.Value.Statistics.LostQuantity, Is.EqualTo(2));
        Assert.That(result.Value.Statistics.ReceiptQuantity, Is.EqualTo(4));
        Assert.That(result.Value.ProductId, Is.EqualTo(seed.ProductId));
    }

    [Test]
    public async Task GetStatisticsAsync_WhenStoreMissing_ReturnsNotFound()
    {
        var result = await _repository.GetStatisticsAsync(
            777,
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30),
            new StatisticsFilters());

        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    private async Task<(int StoreId, int ProductId, Product Product)> SeedBasicStoreWithStockAsync(int initialCount, decimal cost)
    {
        var category = new Category { Title = "Milk" };
        var producer = new Producer { Title = "Factory" };
        var store = new Store { Title = "Main", Address = "Addr", Inn = "1234567890" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        _context.Stores.Add(store);
        await _context.SaveChangesAsync();

        var product = new Product
        {
            Title = "Product A",
            CategoryId = category.Id,
            Category = category,
            ProducerId = producer.Id,
            Producer = producer
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _context.StockItems.Add(new StockItem(store.Id, product.Id, cost, initialCount));
        await _context.SaveChangesAsync();
        return (store.Id, product.Id, product);
    }

    private async Task<(int StoreId, int ProductId)> SeedStoreAndProductOnlyAsync()
    {
        var category = new Category { Title = "Bakery" };
        var producer = new Producer { Title = "Factory" };
        var store = new Store { Title = "Main", Address = "Addr", Inn = "0987654321" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        _context.Stores.Add(store);
        await _context.SaveChangesAsync();

        var product = new Product
        {
            Title = "Bread",
            CategoryId = category.Id,
            Category = category,
            ProducerId = producer.Id,
            Producer = producer
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return (store.Id, product.Id);
    }
}
