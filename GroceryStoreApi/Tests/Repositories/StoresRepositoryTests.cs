using Ardalis.Result;
using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

[TestFixture]
public class StoresRepositoryTests
{
    private ApplicationDbContext _context = null!;
    private StoresRepository _repository = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new StoresRepository(_context);
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [Test]
    public async Task GetByIdAsync_WhenStoreMissing_ReturnsNotFound()
    {
        var result = await _repository.GetByIdAsync(999);
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateAsync_WhenValid_ReturnsCreated()
    {
        var result = await _repository.CreateAsync(new Store
        {
            Title = "Тест",
            Address = "Адрес",
            Inn = "7700000001"
        });

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.GreaterThan(0));
    }

    [Test]
    public async Task CreateAsync_WhenInnDuplicate_ReturnsConflict()
    {
        await _repository.CreateAsync(new Store { Title = "S1", Address = "A1", Inn = "7700000001" });

        var result = await _repository.CreateAsync(new Store { Title = "S2", Address = "A2", Inn = "7700000001" });

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Conflict));
    }

    [Test]
    public async Task UpdateAsync_WhenStoreMissing_ReturnsNotFound()
    {
        var result = await _repository.UpdateAsync(999, new Store
        {
            Title = "Новое",
            Address = "Новый",
            Inn = "7700000002"
        });

        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task AddGroupToStoreAsync_WhenDuplicateTitleInStore_ReturnsConflict()
    {
        var store = (await _repository.CreateAsync(new Store
        {
            Title = "S1",
            Address = "A1",
            Inn = "7700000001"
        })).Value;
        await _repository.AddGroupToStoreAsync(new Group(store.Id, "Бакалея"));

        var result = await _repository.AddGroupToStoreAsync(new Group(store.Id, "Бакалея"));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.Conflict));
    }

    [Test]
    public async Task AddGroupToStoreAsync_WhenStoreMissing_ReturnsNotFound()
    {
        var result = await _repository.AddGroupToStoreAsync(new Group(999, "Бакалея"));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateStockItemAsync_WhenAlreadyExists_ReturnsConflict()
    {
        var store = (await _repository.CreateAsync(new Store
        {
            Title = "S1",
            Address = "A1",
            Inn = "7700000001"
        })).Value;
        var category = new Category { Title = "Категория" };
        var producer = new Producer { Title = "Производитель" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        await _context.SaveChangesAsync();
        var product = new Product { Title = "Товар", CategoryId = category.Id, ProducerId = producer.Id };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _repository.CreateStockItemAsync(new StockItem(store.Id, product.Id, 100m, 10));
        var second = await _repository.CreateStockItemAsync(new StockItem(store.Id, product.Id, 120m, 5));

        Assert.That(second.Status, Is.EqualTo(ResultStatus.Conflict));
    }

    [Test]
    public async Task GetStockItemByIdAsync_WhenMissing_ReturnsNotFound()
    {
        var result = await _repository.GetStockItemByIdAsync(1, 1);
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task GetAllAsync_WhenNoData_ReturnsSuccessEmpty()
    {
        var result = await _repository.GetAllAsync();
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.Empty);
    }

    [Test]
    public async Task GetAllAsync_WhenHasData_ReturnsOrderedById()
    {
        await _repository.CreateAsync(new Store { Title = "S1", Address = "A1", Inn = "7700000001" });
        await _repository.CreateAsync(new Store { Title = "S2", Address = "A2", Inn = "7700000002" });

        var result = await _repository.GetAllAsync();
        var stores = result.Value.ToList();
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(stores.Count, Is.EqualTo(2));
        Assert.That(stores[0].Id, Is.LessThan(stores[1].Id));
    }

    [Test]
    public async Task UpdateAsync_WhenExists_UpdatesAndReturnsSuccess()
    {
        var created = await _repository.CreateAsync(new Store { Title = "Old", Address = "A1", Inn = "7700000001" });
        var result = await _repository.UpdateAsync(created.Value.Id, new Store
        {
            Title = "New",
            Address = "A2",
            Inn = "7700000002",
            Phone = "123"
        });

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Title, Is.EqualTo("New"));
        Assert.That(result.Value.Phone, Is.EqualTo("123"));
    }

    [Test]
    public async Task AddGroupToStoreAsync_WhenValid_ReturnsCreated()
    {
        var store = (await _repository.CreateAsync(new Store { Title = "S1", Address = "A1", Inn = "7700000001" })).Value;
        var result = await _repository.AddGroupToStoreAsync(new Group(store.Id, "Отдел 1"));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.GreaterThan(0));
    }

    [Test]
    public async Task GetGroupsByStoreIdAsync_ReturnsOnlyCurrentStoreGroups()
    {
        var s1 = (await _repository.CreateAsync(new Store { Title = "S1", Address = "A1", Inn = "7700000001" })).Value;
        var s2 = (await _repository.CreateAsync(new Store { Title = "S2", Address = "A2", Inn = "7700000002" })).Value;
        await _repository.AddGroupToStoreAsync(new Group(s1.Id, "Отдел 1"));
        await _repository.AddGroupToStoreAsync(new Group(s1.Id, "Отдел 2"));
        await _repository.AddGroupToStoreAsync(new Group(s2.Id, "Отдел 3"));

        var result = await _repository.GetGroupsByStoreIdAsync(s1.Id);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task CreateStockItemAsync_WhenStoreMissing_ReturnsNotFound()
    {
        var result = await _repository.CreateStockItemAsync(new StockItem(999, 1, 100m, 1));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateStockItemAsync_WhenProductMissing_ReturnsNotFound()
    {
        var store = (await _repository.CreateAsync(new Store { Title = "S1", Address = "A1", Inn = "7700000001" })).Value;
        var result = await _repository.CreateStockItemAsync(new StockItem(store.Id, 999, 100m, 1));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }
}
