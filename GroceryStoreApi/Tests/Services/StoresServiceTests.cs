using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Moq;

namespace Tests.Services;

[TestFixture]
public class StoresServiceTests
{
    private Mock<IStoresRepository> _repo = null!;
    private StoresService _service = null!;

    [SetUp]
    public void Setup()
    {
        _repo = new Mock<IStoresRepository>();
        _service = new StoresService(_repo.Object);
    }

    #region Store

    [Test]
    public async Task GetAllAsync_ReturnsStoreDtos()
    {
        _repo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Store>
            {
                new() { Id = 1, Title = "Магазин 1", Address = "Адрес 1", Inn = "7700000001" },
                new() { Id = 2, Title = "Магазин 2", Address = "Адрес 2", Inn = "7700000002" }
            });

        var result = (await _service.GetAllAsync()).ToList();

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Id, Is.EqualTo(1));
        Assert.That(result[1].Id, Is.EqualTo(2));
    }

    [Test]
    public async Task CreateAsync_ValidDto_CreatesStore()
    {
        var dto = new CreateStoreRequest("Магазин", "Адрес", "7700000001") { Phone = "+79001234567" };
        _repo.Setup(r => r.CreateAsync(It.IsAny<Store>()))
            .ReturnsAsync(new Store { Id = 1, Title = "Магазин", Address = "Адрес", Inn = "7700000001", Phone = "+79001234567" });

        var result = await _service.CreateAsync(dto);

        Assert.That(result.Id, Is.EqualTo(1));
        Assert.That(result.Title, Is.EqualTo("Магазин"));
        Assert.That(result.Phone, Is.EqualTo("+79001234567"));
    }

    [Test]
    public async Task CreateAsync_PassesCorrectStoreToRepository()
    {
        var dto = new CreateStoreRequest("Тест", "Адрес", "7700000001") { Phone = "123" };
        _repo.Setup(r => r.CreateAsync(It.IsAny<Store>()))
            .ReturnsAsync(new Store { Id = 1 });

        await _service.CreateAsync(dto);

        _repo.Verify(r => r.CreateAsync(It.Is<Store>(s =>
            s.Title == "Тест" && s.Address == "Адрес" && s.Inn == "7700000001" && s.Phone == "123"
        )), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_ExistingId_ReturnsDto()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Store { Id = 1, Title = "Магазин", Address = "Адрес", Inn = "7700000001", Phone = "123" });

        var result = await _service.GetByIdAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Магазин"));
    }

    [Test]
    public async Task GetByIdAsync_NotExistingId_ReturnsNull()
    {
        _repo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Store?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateAsync_ExistingStore_ReturnsUpdatedDto()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Store { Id = 1, Title = "Старое", Address = "Старый", Inn = "7700000001", Phone = "111" });
        _repo.Setup(r => r.UpdateAsync(1, It.IsAny<Store>()))
            .ReturnsAsync(new Store { Id = 1, Title = "Новое", Address = "Новый", Inn = "7700000002", Phone = "222" });

        var result = await _service.UpdateAsync(1, new UpdateStoreRequest { Title = "Новое", Phone = "222" });

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Новое"));
    }

    [Test]
    public async Task UpdateAsync_NotExistingId_ReturnsNull()
    {
        _repo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Store?)null);

        var result = await _service.UpdateAsync(999, new UpdateStoreRequest { Title = "Новое" });

        Assert.That(result, Is.Null);
        _repo.Verify(r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Store>()), Times.Never);
    }

    [Test]
    public async Task UpdateAsync_PartialUpdate_KeepsExistingValues()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Store { Id = 1, Title = "Старое", Address = "Старый", Inn = "7700000001", Phone = "111" });
        _repo.Setup(r => r.UpdateAsync(1, It.IsAny<Store>()))
            .ReturnsAsync((int _, Store s) => s);

        await _service.UpdateAsync(1, new UpdateStoreRequest { Title = "Новое" });

        _repo.Verify(r => r.UpdateAsync(1, It.Is<Store>(s =>
            s.Title == "Новое" && s.Address == "Старый" && s.Inn == "7700000001" && s.Phone == "111"
        )), Times.Once);
    }

    #endregion

    #region Groups

    [Test]
    public async Task AddGroupAsync_ValidDto_CreatesGroup()
    {
        _repo.Setup(r => r.AddGroupToStoreAsync(It.IsAny<Group>()))
            .ReturnsAsync(new Group { Id = 1, StoreId = 5, Title = "Кондитерский" });

        var result = await _service.AddGroupAsync(5, new CreateGroupRequest(5, "Кондитерский"));

        Assert.That(result.Id, Is.EqualTo(1));
        Assert.That(result.Title, Is.EqualTo("Кондитерский"));
    }

    [Test]
    public async Task AddGroupAsync_PassesGroupWithStoreIdToRepository()
    {
        _repo.Setup(r => r.AddGroupToStoreAsync(It.IsAny<Group>()))
            .ReturnsAsync(new Group { Id = 1, StoreId = 5, Title = "Гастроном" });

        await _service.AddGroupAsync(5, new CreateGroupRequest(5, "Гастроном"));

        _repo.Verify(r => r.AddGroupToStoreAsync(It.Is<Group>(g =>
            g.StoreId == 5 && g.Title == "Гастроном"
        )), Times.Once);
    }

    [Test]
    public async Task GetGroupsAsync_ReturnsGroupDtos()
    {
        _repo.Setup(r => r.GetGroupsByStoreIdAsync(5))
            .ReturnsAsync(new List<Group>
            {
                new Group(5, "Кондитерский") { Id = 1 },
                new Group(5, "Гастроном") { Id = 2 },
            });

        var result = await _service.GetGroupsAsync(5);

        Assert.That(result.Count(), Is.EqualTo(2));
        Assert.That(result.Select(g => g.Title), Is.EquivalentTo(new[] { "Кондитерский", "Гастроном" }));
    }

    #endregion

    #region Stock Items

    private static Product CreateProduct(int id = 10, string title = "Молоко") =>
        new()
        {
            Id = id, Title = title, CategoryId = 1, Category = new Category(), ProducerId = 1, Producer = new Producer()
        };

    [Test]
    public async Task CreateStockItemAsync_ValidDto_CreatesStockItem()
    {
        var product = CreateProduct();
        var createdItem = new StockItem(5, 10, 150.50m, 100, 3) { Id = 1, Product = product };
        _repo.Setup(r => r.CreateStockItemAsync(It.IsAny<StockItem>()))
            .ReturnsAsync(createdItem);

        var result = await _service.CreateStockItemAsync(5, new CreateStockItemRequest(10, 150.50m, 100, 3));

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Cost, Is.EqualTo(150.50m));
        Assert.That(result.Count, Is.EqualTo(100));
        Assert.That(result.GroupId, Is.EqualTo(3));
        Assert.That(result.Product.Title, Is.EqualTo("Молоко"));
    }

    [Test]
    public async Task CreateStockItemAsync_PassesStockItemWithStoreIdToRepository()
    {
        var product = CreateProduct();
        var createdItem = new StockItem(5, 10, 200m, 50) { Id = 1, Product = product };
        _repo.Setup(r => r.CreateStockItemAsync(It.IsAny<StockItem>()))
            .ReturnsAsync(createdItem);

        await _service.CreateStockItemAsync(5, new CreateStockItemRequest(10, 200m, 50));

        _repo.Verify(r => r.CreateStockItemAsync(It.Is<StockItem>(si =>
            si.StoreId == 5 && si.ProductId == 10 && si.Cost == 200m && si.Count == 50
        )), Times.Once);
    }

    [Test]
    public async Task GetStockItemsAsync_ReturnsStockItemDtos()
    {
        var p1 = CreateProduct(1, "Молоко");
        var p2 = CreateProduct(2, "Кефир");
        _repo.Setup(r => r.GetStockItemsAsync(5))
            .ReturnsAsync(new List<StockItem>
            {
                new StockItem(5, 1, 100m, 50) { Id = 1, Product = p1 },
                new StockItem(5, 2, 80m, 30) { Id = 2, Product = p2 },
            });

        var result = await _service.GetStockItemsAsync(5);

        Assert.That(result.Count(), Is.EqualTo(2));
        Assert.That(result.All(si => si.Product != null), Is.True);
    }

    [Test]
    public async Task GetStockItemAsync_ExistingItem_ReturnsDto()
    {
        var product = CreateProduct();
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 10))
            .ReturnsAsync(new StockItem(5, 10, 150m, 25) { Product = product });

        var result = await _service.GetStockItemAsync(5, 10);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Cost, Is.EqualTo(150m));
        Assert.That(result.Count, Is.EqualTo(25));
    }

    [Test]
    public async Task GetStockItemAsync_NotExisting_ReturnsNull()
    {
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 999)).ReturnsAsync((StockItem?)null);

        var result = await _service.GetStockItemAsync(5, 999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateStockItemAsync_ExistingItem_UpdatesCost()
    {
        var product = CreateProduct();
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 10))
            .ReturnsAsync(new StockItem(5, 10, 100m, 50, 2) { Product = product });
        _repo.Setup(r => r.UpdateStockItemAsync(5, 10, It.IsAny<StockItem>()))
            .ReturnsAsync(new StockItem(5, 10, 200m, 50, 7) { Product = product });

        var result = await _service.UpdateStockItemAsync(5, 10, new UpdateStockItemDto { Cost = 200m, GroupId = 7 });

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Cost, Is.EqualTo(200m));
    }

    [Test]
    public async Task UpdateStockItemAsync_PassesCorrectStockItemToRepository()
    {
        var product = CreateProduct();
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 10))
            .ReturnsAsync(new StockItem(5, 10, 100m, 50, 2) { Product = product });
        _repo.Setup(r => r.UpdateStockItemAsync(5, 10, It.IsAny<StockItem>()))
            .ReturnsAsync(new StockItem(5, 10, 200m, 50, 7) { Product = product });

        await _service.UpdateStockItemAsync(5, 10, new UpdateStockItemDto { Cost = 200m, GroupId = 7 });

        _repo.Verify(r => r.UpdateStockItemAsync(5, 10, It.Is<StockItem>(si =>
            si.Cost == 200m && si.GroupId == 7
        )), Times.Once);
    }

    [Test]
    public async Task UpdateStockItemAsync_NotExisting_ReturnsNull()
    {
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 999)).ReturnsAsync((StockItem?)null);

        var result = await _service.UpdateStockItemAsync(5, 999, new UpdateStockItemDto { Cost = 150m });

        Assert.That(result, Is.Null);
        _repo.Verify(r => r.UpdateStockItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<StockItem>()), Times.Never);
    }

    [Test]
    public async Task GetGroupsAsync_EmptyResult_ReturnsEmptyList()
    {
        _repo.Setup(r => r.GetGroupsByStoreIdAsync(5))
            .ReturnsAsync(new List<Group>());

        var result = await _service.GetGroupsAsync(5);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetStockItemsAsync_EmptyResult_ReturnsEmptyList()
    {
        _repo.Setup(r => r.GetStockItemsAsync(5))
            .ReturnsAsync(new List<StockItem>());

        var result = await _service.GetStockItemsAsync(5);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task CreateStockItemAsync_WithoutGroupId_CreatesStockItem()
    {
        var product = CreateProduct();
        var createdItem = new StockItem(5, 10, 200m, 50) { Id = 1, Product = product };
        _repo.Setup(r => r.CreateStockItemAsync(It.IsAny<StockItem>()))
            .ReturnsAsync(createdItem);

        var result = await _service.CreateStockItemAsync(5, new CreateStockItemRequest(10, 200m, 50));

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Cost, Is.EqualTo(200m));
        Assert.That(result.Count, Is.EqualTo(50));
        Assert.That(result.GroupId, Is.Null);
    }

    [Test]
    public async Task UpdateStockItemAsync_OnlyCost_UpdatesCost()
    {
        var product = CreateProduct();
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 10))
            .ReturnsAsync(new StockItem(5, 10, 100m, 50, 2) { Product = product });
        _repo.Setup(r => r.UpdateStockItemAsync(5, 10, It.IsAny<StockItem>()))
            .ReturnsAsync(new StockItem(5, 10, 200m, 50, 2) { Product = product });

        var result = await _service.UpdateStockItemAsync(5, 10, new UpdateStockItemDto { Cost = 200m });

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Cost, Is.EqualTo(200m));
        Assert.That(result.GroupId, Is.EqualTo(2));
    }

    [Test]
    public async Task UpdateStockItemAsync_OnlyGroupId_UpdatesGroupId()
    {
        var product = CreateProduct();
        _repo.Setup(r => r.GetStockItemByIdAsync(5, 10))
            .ReturnsAsync(new StockItem(5, 10, 100m, 50, 2) { Product = product });
        _repo.Setup(r => r.UpdateStockItemAsync(5, 10, It.IsAny<StockItem>()))
            .ReturnsAsync(new StockItem(5, 10, 100m, 50, 7) { Product = product });

        var result = await _service.UpdateStockItemAsync(5, 10, new UpdateStockItemDto { GroupId = 7 });

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Cost, Is.EqualTo(100m));
        Assert.That(result.GroupId, Is.EqualTo(7));
    }

    [Test]
    public async Task UpdateAsync_OnlyTitle_KeepsOtherValues()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Store { Id = 1, Title = "Старое", Address = "Старый адрес", Inn = "7700000001", Phone = "111" });
        _repo.Setup(r => r.UpdateAsync(1, It.IsAny<Store>()))
            .ReturnsAsync((int _, Store s) => s);

        await _service.UpdateAsync(1, new UpdateStoreRequest { Title = "Новое" });

        _repo.Verify(r => r.UpdateAsync(1, It.Is<Store>(s =>
            s.Title == "Новое" &&
            s.Address == "Старый адрес" &&
            s.Inn == "7700000001" &&
            s.Phone == "111"
        )), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_OnlyPhone_KeepsOtherValues()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Store { Id = 1, Title = "Магазин", Address = "Адрес", Inn = "7700000001", Phone = "111" });
        _repo.Setup(r => r.UpdateAsync(1, It.IsAny<Store>()))
            .ReturnsAsync((int _, Store s) => s);

        await _service.UpdateAsync(1, new UpdateStoreRequest { Phone = "999" });

        _repo.Verify(r => r.UpdateAsync(1, It.Is<Store>(s =>
            s.Title == "Магазин" &&
            s.Address == "Адрес" &&
            s.Inn == "7700000001" &&
            s.Phone == "999"
        )), Times.Once);
    }

    [Test]
    public async Task CreateStockItemAsync_PassesGroupIdToRepository()
    {
        var product = CreateProduct();
        var createdItem = new StockItem(5, 10, 200m, 50, 3) { Id = 1, Product = product };
        _repo.Setup(r => r.CreateStockItemAsync(It.IsAny<StockItem>()))
            .ReturnsAsync(createdItem);

        await _service.CreateStockItemAsync(5, new CreateStockItemRequest(10, 200m, 50, 3));

        _repo.Verify(r => r.CreateStockItemAsync(It.Is<StockItem>(si =>
            si.StoreId == 5 && si.ProductId == 10 && si.GroupId == 3
        )), Times.Once);
    }

    #endregion
}
