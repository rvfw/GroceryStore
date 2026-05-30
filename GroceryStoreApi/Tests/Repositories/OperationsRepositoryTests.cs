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
            GroupId = seed.GroupId,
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
    public async Task CreateSaleAsync_WhenExpiredStockExists_WritesItOffBeforeSale()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 10, cost: 70m);
        _context.StockBatches.Add(new StockBatch
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            GroupId = seed.GroupId,
            ReceivedDate = new DateOnly(2026, 4, 1),
            ExpiresOn = new DateOnly(2026, 4, 10),
            Quantity = 5,
            UnitCost = 65m
        });
        await _context.SaveChangesAsync();

        var sale = new DailySale
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            GroupId = seed.GroupId,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 4,
            UnitPrice = 120m
        };

        var result = await _repository.CreateSaleAsync(sale);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.UnitCost, Is.EqualTo(70m));
        var losses = await _context.DailyLosses.Where(x => x.StoreId == seed.StoreId && x.Date == sale.Date).ToListAsync();
        Assert.That(losses.Sum(x => x.Quantity), Is.EqualTo(5));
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
            GroupId = seed.GroupId,
            Date = new DateOnly(2026, 4, 24),
            Quantity = 5
        };

        var result = await _repository.CreateLossAsync(loss);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Invalid));
    }

    [Test]
    public async Task WriteOffExpiredStockAsync_WhenExpiredBatchesExist_CreatesLosses()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 10, cost: 70m);
        _context.StockBatches.Add(new StockBatch
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            GroupId = seed.GroupId,
            ReceivedDate = new DateOnly(2026, 4, 1),
            ExpiresOn = new DateOnly(2026, 4, 10),
            Quantity = 5,
            UnitCost = 65m
        });
        await _context.SaveChangesAsync();

        var result = await _repository.WriteOffExpiredStockAsync(seed.StoreId, new DateOnly(2026, 4, 24));

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        Assert.That(result.Value.Sum(x => x.Quantity), Is.EqualTo(5));
        Assert.That(await _context.StockBatches.CountAsync(), Is.EqualTo(1));
        var stock = await _context.StockItems.SingleAsync(x => x.StoreId == seed.StoreId && x.ProductId == seed.ProductId);
        Assert.That(stock.Count, Is.EqualTo(10));
    }

    [Test]
    public async Task CreateReceiptAsync_WhenStockItemExists_UpdatesCountAndAverageCost()
    {
        var seed = await SeedBasicStoreWithStockAsync(initialCount: 10, cost: 100m);
        var receipt = new DailyReceipt
        {
            StoreId = seed.StoreId,
            ProductId = seed.ProductId,
            GroupId = seed.GroupId,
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
            Cost = 560m,
            GroupId = null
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

    [Test]
    public async Task GetTopProducts_WhenDescendingTrue_ReturnsMostProfitableFirst()
    {
        var store = new Store { Title = "Main", Address = "Addr", Inn = "1122334455" };
        var category = new Category { Title = "Category" };
        var producer = new Producer { Title = "Producer" };
        var group = new Group { StoreId = 0, Title = "Отдел 1" };
        _context.Stores.Add(store);
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        await _context.SaveChangesAsync();
        group.StoreId = store.Id;
        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        var p1 = new Product { Title = "P1", CategoryId = category.Id, ProducerId = producer.Id };
        var p2 = new Product { Title = "P2", CategoryId = category.Id, ProducerId = producer.Id };
        _context.Products.AddRange(p1, p2);
        await _context.SaveChangesAsync();

        _context.StockItems.AddRange(
            new StockItem(store.Id, p1.Id, 50m, 100) { GroupId = group.Id },
            new StockItem(store.Id, p2.Id, 60m, 100) { GroupId = group.Id });

        _context.DailySales.AddRange(
            new DailySale { StoreId = store.Id, ProductId = p1.Id, Date = new DateOnly(2026, 4, 20), Quantity = 2, UnitCost = 50m, UnitPrice = 90m },
            new DailySale { StoreId = store.Id, ProductId = p2.Id, Date = new DateOnly(2026, 4, 20), Quantity = 5, UnitCost = 60m, UnitPrice = 80m });
        await _context.SaveChangesAsync();

        var result = await _repository.GetTopProducts(
            store.Id,
            new StatisticsFilters(),
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30),
            descending: true,
            count: 10);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        var list = result.Value.ToList();
        Assert.That(list.Count, Is.EqualTo(2));
        Assert.That(list[0].Id, Is.EqualTo(p2.Id));
        Assert.That(list[0].Income, Is.EqualTo(400m));
        Assert.That(list[0].SumCost, Is.EqualTo(300m));
        Assert.That(list[0].Count, Is.EqualTo(5));
    }

    [Test]
    public async Task GetTopProducts_WhenFiltersApplied_ReturnsFilteredItems()
    {
        var store = new Store { Title = "Main", Address = "Addr", Inn = "6677889900" };
        var categoryA = new Category { Title = "A" };
        var categoryB = new Category { Title = "B" };
        var producer = new Producer { Title = "Producer" };
        var groupA = new Group { StoreId = 0, Title = "A-group" };
        var groupB = new Group { StoreId = 0, Title = "B-group" };
        _context.Stores.Add(store);
        _context.Categories.AddRange(categoryA, categoryB);
        _context.Producers.Add(producer);
        await _context.SaveChangesAsync();
        groupA.StoreId = store.Id;
        groupB.StoreId = store.Id;
        _context.Groups.AddRange(groupA, groupB);
        await _context.SaveChangesAsync();

        var p1 = new Product { Title = "P1", CategoryId = categoryA.Id, ProducerId = producer.Id };
        var p2 = new Product { Title = "P2", CategoryId = categoryB.Id, ProducerId = producer.Id };
        _context.Products.AddRange(p1, p2);
        await _context.SaveChangesAsync();

        _context.StockItems.AddRange(
            new StockItem(store.Id, p1.Id, 40m, 100) { GroupId = groupA.Id },
            new StockItem(store.Id, p2.Id, 40m, 100) { GroupId = groupB.Id });
        _context.DailySales.AddRange(
            new DailySale { StoreId = store.Id, ProductId = p1.Id, GroupId = groupA.Id, Date = new DateOnly(2026, 4, 21), Quantity = 3, UnitCost = 40m, UnitPrice = 70m },
            new DailySale { StoreId = store.Id, ProductId = p2.Id, GroupId = groupB.Id, Date = new DateOnly(2026, 4, 21), Quantity = 4, UnitCost = 40m, UnitPrice = 75m });
        await _context.SaveChangesAsync();

        var result = await _repository.GetTopProducts(
            store.Id,
            new StatisticsFilters { groupId = groupA.Id, categoryId = categoryA.Id },
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30),
            descending: true,
            count: 10);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        var list = result.Value.ToList();
        Assert.That(list.Count, Is.EqualTo(1));
        Assert.That(list[0].Id, Is.EqualTo(p1.Id));
    }

    [Test]
    public async Task GetAutomaticOrdersAsync_WhenCapacityLimited_ReturnsVolumeAwarePlan()
    {
        var category = new Category { Title = "Milk" };
        var producer = new Producer { Title = "Factory" };
        var store = new Store { Title = "Main", Address = "Addr", Inn = "1234567890", WarehouseVolumeMl = 500 };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        _context.Stores.Add(store);
        await _context.SaveChangesAsync();

        var group = new Group { StoreId = store.Id, Title = "Chilled" };
        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        var product = new Product
        {
            Title = "Milk",
            CategoryId = category.Id,
            Category = category,
            ProducerId = producer.Id,
            Producer = producer,
            VolumeMl = 50,
            ShelfLifeDays = 10
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _context.StockItems.Add(new StockItem(store.Id, product.Id, 45m, 1) { GroupId = group.Id });
        _context.StockBatches.Add(new StockBatch
        {
            StoreId = store.Id,
            ProductId = product.Id,
            GroupId = group.Id,
            ReceivedDate = new DateOnly(2026, 4, 20),
            Quantity = 1,
            UnitCost = 45m
        });
        _context.DailySales.AddRange(
            new DailySale
            {
                StoreId = store.Id,
                ProductId = product.Id,
                GroupId = group.Id,
                Product = product,
                Group = group,
                Date = new DateOnly(2026, 4, 18),
                Quantity = 10,
                UnitCost = 45m,
                UnitPrice = 70m
            },
            new DailySale
            {
                StoreId = store.Id,
                ProductId = product.Id,
                GroupId = group.Id,
                Product = product,
                Group = group,
                Date = new DateOnly(2026, 4, 19),
                Quantity = 10,
                UnitCost = 45m,
                UnitPrice = 70m
            });
        await _context.SaveChangesAsync();

        var result = await _repository.GetAutomaticOrdersAsync(store.Id, new DateOnly(2026, 4, 24), 14, 7);

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Ok));
        var order = result.Value.Single();
        Assert.That(order.SuggestedQuantity, Is.EqualTo(9));
        Assert.That(order.PlannedVolumeMl, Is.EqualTo(450));
        Assert.That(order.TargetQuantity, Is.EqualTo(10));
    }

    private async Task<(int StoreId, int ProductId, int GroupId, Product Product)> SeedBasicStoreWithStockAsync(int initialCount, decimal cost)
    {
        var category = new Category { Title = "Milk" };
        var producer = new Producer { Title = "Factory" };
        var store = new Store { Title = "Main", Address = "Addr", Inn = "1234567890" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        _context.Stores.Add(store);
        await _context.SaveChangesAsync();
        var group = new Group { StoreId = store.Id, Title = "Default group" };
        _context.Groups.Add(group);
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

        _context.StockItems.Add(new StockItem(store.Id, product.Id, cost, initialCount) { GroupId = group.Id });
        _context.StockBatches.Add(new StockBatch
        {
            StoreId = store.Id,
            ProductId = product.Id,
            GroupId = group.Id,
            ReceivedDate = new DateOnly(2026, 4, 1),
            Quantity = initialCount,
            UnitCost = cost
        });
        await _context.SaveChangesAsync();
        return (store.Id, product.Id, group.Id, product);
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
