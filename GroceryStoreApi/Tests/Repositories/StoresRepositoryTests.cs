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
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new StoresRepository(_context);
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    #region Store

    [Test]
    public async Task GetAllAsync_ReturnsStoresOrderedById()
    {
        await _repository.CreateAsync(new Store { Title = "Магазин 2", Address = "Адрес 2", Inn = "7700000002" });
        await _repository.CreateAsync(new Store { Title = "Магазин 1", Address = "Адрес 1", Inn = "7700000001" });

        var stores = (await _repository.GetAllAsync()).ToList();

        Assert.That(stores, Has.Count.EqualTo(2));
        Assert.That(stores[0].Id, Is.LessThan(stores[1].Id));
    }

    [Test]
    public async Task CreateAsync_ValidStore_CreatesStore()
    {
        var store = new Store { Title = "Главный", Address = "ул. Ленина, 10", Inn = "7701234567", Phone = "+79001234567" };

        var created = await _repository.CreateAsync(store);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Главный"));
        Assert.That(created.Inn, Is.EqualTo("7701234567"));
    }

    [Test]
    public async Task GetByIdAsync_ExistingId_ReturnsStore()
    {
        var store = await _repository.CreateAsync(new Store { Title = "Магазин", Address = "Адрес", Inn = "7700000001" });

        var found = await _repository.GetByIdAsync(store.Id);

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Id, Is.EqualTo(store.Id));
    }

    [Test]
    public async Task GetByIdAsync_NotExistingId_ReturnsNull()
    {
        var result = await _repository.GetByIdAsync(999);
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateAsync_ExistingStore_UpdatesFields()
    {
        var store = await _repository.CreateAsync(new Store { Title = "Старое", Address = "Старый", Inn = "7700000001", Phone = "111" });

        var updated = await _repository.UpdateAsync(store.Id, new Store { Title = "Новое", Address = "Новый", Inn = "7700000002", Phone = "222" });

        Assert.That(updated, Is.Not.Null);
        Assert.That(updated!.Title, Is.EqualTo("Новое"));
        Assert.That(updated.Phone, Is.EqualTo("222"));
    }

    [Test]
    public async Task UpdateAsync_NotExistingId_ReturnsNull()
    {
        var result = await _repository.UpdateAsync(999, new Store { Title = "Тест", Address = "Тест", Inn = "7700000001" });
        Assert.That(result, Is.Null);
    }

    #endregion

    #region Groups

    [Test]
    public async Task AddGroupToStoreAsync_ValidGroup_CreatesGroup()
    {
        var group = new Group(1, "Кондитерский");

        var created = await _repository.AddGroupToStoreAsync(group);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.StoreId, Is.EqualTo(1));
        Assert.That(created.Title, Is.EqualTo("Кондитерский"));
    }

    [Test]
    public async Task GetGroupsByStoreIdAsync_ReturnsOnlyStoreGroups()
    {
        _context.Groups.AddRange(
            new Group(1, "Кондитерский"),
            new Group(1, "Гастроном"),
            new Group(2, "Бакалея")
        );
        await _context.SaveChangesAsync();

        var groups = await _repository.GetGroupsByStoreIdAsync(1);

        Assert.That(groups.Count(), Is.EqualTo(2));
        Assert.That(groups.All(g => g.StoreId == 1), Is.True);
    }

    [Test]
    public async Task GetGroupsByStoreIdAsync_NoGroups_ReturnsEmpty()
    {
        var groups = await _repository.GetGroupsByStoreIdAsync(1);
        Assert.That(groups, Is.Empty);
    }

    #endregion

    #region Stock Items

    private async Task SeedStockItems()
    {
        var category = new Category { Title = "Категория" };
        var producer = new Producer { Title = "Производитель" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        await _context.SaveChangesAsync();

        var product1 = new Product { Title = "Молоко", CategoryId = category.Id, ProducerId = producer.Id };
        var product2 = new Product { Title = "Кефир", CategoryId = category.Id, ProducerId = producer.Id };
        _context.Products.AddRange(product1, product2);
        await _context.SaveChangesAsync();

        _context.StockItems.AddRange(
            new StockItem(1, product1.Id, 100m, 50),
            new StockItem(1, product2.Id, 80m, 30),
            new StockItem(2, product1.Id, 110m, 20)
        );
        await _context.SaveChangesAsync();
    }

    [Test]
    public async Task CreateStockItemAsync_ValidItem_CreatesStockItem()
    {
        var category = new Category { Title = "Категория" };
        var producer = new Producer { Title = "Производитель" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        await _context.SaveChangesAsync();

        var product = new Product { Title = "Тест", CategoryId = category.Id, ProducerId = producer.Id };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var item = new StockItem(1, product.Id, 150.50m, 100, 3);

        var created = await _repository.CreateStockItemAsync(item);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.StoreId, Is.EqualTo(1));
        Assert.That(created.ProductId, Is.EqualTo(product.Id));
        Assert.That(created.Cost, Is.EqualTo(150.50m));
        Assert.That(created.GroupId, Is.EqualTo(3));
    }

    [Test]
    public async Task GetStockItemsAsync_ReturnsStoreItemsWithProducts()
    {
        await SeedStockItems();

        var items = await _repository.GetStockItemsAsync(1);

        Assert.That(items.Count(), Is.EqualTo(2));
        Assert.That(items.All(si => si.StoreId == 1), Is.True);
        Assert.That(items.All(si => si.Product != null), Is.True);
    }

    [Test]
    public async Task GetStockItemsAsync_NoItems_ReturnsEmpty()
    {
        var items = await _repository.GetStockItemsAsync(1);
        Assert.That(items, Is.Empty);
    }

    [Test]
    public async Task GetStockItemByIdAsync_ExistingItem_ReturnsItemWithProduct()
    {
        await SeedStockItems();

        var item = await _repository.GetStockItemByIdAsync(1, 1);

        Assert.That(item, Is.Not.Null);
        Assert.That(item!.StoreId, Is.EqualTo(1));
        Assert.That(item.Product.Title, Is.EqualTo("Молоко"));
    }

    [Test]
    public async Task GetStockItemByIdAsync_NotExisting_ReturnsNull()
    {
        var result = await _repository.GetStockItemByIdAsync(1, 999);
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateStockItemAsync_UpdatesCostAndGroupId()
    {
        await SeedStockItems();

        var updateItem = new StockItem { Cost = 150m, GroupId = 5 };
        var result = await _repository.UpdateStockItemAsync(1, 1, updateItem);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Cost, Is.EqualTo(150m));
        Assert.That(result.GroupId, Is.EqualTo(5));

        var verified = await _repository.GetStockItemByIdAsync(1, 1);
        Assert.That(verified!.Cost, Is.EqualTo(150m));
        Assert.That(verified.GroupId, Is.EqualTo(5));
    }

    [Test]
    public async Task UpdateStockItemAsync_NotExisting_ReturnsNull()
    {
        var result = await _repository.UpdateStockItemAsync(1, 999, new StockItem { Cost = 150m });
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_WithoutPhone_CreatesStore()
    {
        var store = new Store { Title = "Без телефона", Address = "ул. Мира, 1", Inn = "7709998888" };

        var created = await _repository.CreateAsync(store);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Без телефона"));
        Assert.That(created.Phone, Is.Null);
    }

    [Test]
    public async Task GetStockItemsAsync_IncludesProductWithCategory()
    {
        await SeedStockItems();

        var items = await _repository.GetStockItemsAsync(1);

        Assert.That(items.Count(), Is.EqualTo(2));
        var firstItem = items.First();
        Assert.That(firstItem.Product, Is.Not.Null);
        Assert.That(firstItem.Product.Category, Is.Not.Null);
        Assert.That(firstItem.Product.Category.Title, Is.EqualTo("Категория"));
    }

    [Test]
    public async Task GetStockItemByIdAsync_IncludesProduct()
    {
        await SeedStockItems();

        var item = await _repository.GetStockItemByIdAsync(1, 1);

        Assert.That(item, Is.Not.Null);
        Assert.That(item!.Product, Is.Not.Null);
        Assert.That(item.Product.Title, Is.EqualTo("Молоко"));
        Assert.That(item.Product.Category, Is.Not.Null);
    }

    [Test]
    public async Task CreateStockItemAsync_WithoutGroupId_CreatesStockItem()
    {
        var category = new Category { Title = "Категория" };
        var producer = new Producer { Title = "Производитель" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        await _context.SaveChangesAsync();

        var product = new Product { Title = "Тест", CategoryId = category.Id, ProducerId = producer.Id };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var item = new StockItem(1, product.Id, 150.50m, 100);

        var created = await _repository.CreateStockItemAsync(item);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.StoreId, Is.EqualTo(1));
        Assert.That(created.ProductId, Is.EqualTo(product.Id));
        Assert.That(created.GroupId, Is.Null);
    }

    [Test]
    public async Task UpdateStockItemAsync_OnlyCost_UpdatesCost()
    {
        await SeedStockItems();

        var updateItem = new StockItem { Cost = 200m, GroupId = null };
        var result = await _repository.UpdateStockItemAsync(1, 1, updateItem);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Cost, Is.EqualTo(200m));
        Assert.That(result.GroupId, Is.Null);

        var verified = await _repository.GetStockItemByIdAsync(1, 1);
        Assert.That(verified!.Cost, Is.EqualTo(200m));
    }

    [Test]
    public async Task UpdateStockItemAsync_OnlyGroupId_UpdatesGroupId()
    {
        await SeedStockItems();
        
        var updateItem = new StockItem { Cost = 100m, GroupId = 10 };
        var result = await _repository.UpdateStockItemAsync(1, 1, updateItem);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.GroupId, Is.EqualTo(10));
        Assert.That(result.Cost, Is.EqualTo(100m));

        var verified = await _repository.GetStockItemByIdAsync(1, 1);
        Assert.That(verified!.GroupId, Is.EqualTo(10));
    }

    #endregion
}
