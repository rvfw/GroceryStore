using GroceryStoreApi.Controllers;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

[TestFixture]
public class StoresControllerTests
{
    private Mock<IStoresService> _service = null!;
    private StoresController _controller = null!;

    [SetUp]
    public void Setup()
    {
        _service = new Mock<IStoresService>();
        _controller = new StoresController(_service.Object);
    }

    #region Store

    [Test]
    public async Task GetAll_ReturnsOkWithStores()
    {
        var stores = new List<StoreDto>
        {
            new(1, "Магазин 1", "Адрес 1", "7700000001"),
            new(2, "Магазин 2", "Адрес 2", "7700000002")
        };
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(stores);

        var result = await _controller.GetAll();

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(stores));
    }

    [Test]
    public async Task Create_ValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateStoreRequest("Магазин", "Адрес", "7700000001") { Phone = "+79001234567" };
        var created = new StoreDto(1, "Магазин", "Адрес", "7700000001", "+79001234567");
        _service.Setup(s => s.CreateAsync(dto)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var createdAt = result.Result as CreatedAtActionResult;
        Assert.That(createdAt, Is.Not.Null);
        Assert.That(createdAt!.ActionName, Is.EqualTo(nameof(StoresController.GetById)));
        Assert.That(createdAt.RouteValues!["id"], Is.EqualTo(1));
        Assert.That(createdAt.Value, Is.EqualTo(created));
    }

    [Test]
    public async Task GetById_ExistingId_ReturnsOk()
    {
        var store = new StoreDto(1, "Магазин", "Адрес", "7700000001", "123");
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(store);

        var result = await _controller.GetById(1);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(store));
    }

    [Test]
    public async Task GetById_NotExistingId_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((StoreDto?)null);

        var result = await _controller.GetById(999);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Update_ExistingStore_ReturnsOk()
    {
        var dto = new UpdateStoreRequest { Title = "Новое" };
        var updated = new StoreDto(1, "Новое", "Адрес", "7700000001", "123");
        _service.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(updated);

        var result = await _controller.Update(1, dto);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(updated));
    }

    [Test]
    public async Task Update_NotExistingStore_ReturnsNotFound()
    {
        var dto = new UpdateStoreRequest { Title = "Новое" };
        _service.Setup(s => s.UpdateAsync(999, dto)).ReturnsAsync((StoreDto?)null);

        var result = await _controller.Update(999, dto);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    #endregion

    #region Groups

    [Test]
    public async Task AddGroup_ValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateGroupRequest(1, "Кондитерский");
        var created = new GroupDto(1, 1, "Кондитерский");
        _service.Setup(s => s.AddGroupAsync(1, dto)).ReturnsAsync(created);

        var result = await _controller.AddGroup(1, dto);

        var createdAt = result.Result as CreatedAtActionResult;
        Assert.That(createdAt, Is.Not.Null);
        Assert.That(createdAt!.ActionName, Is.EqualTo(nameof(StoresController.GetGroups)));
        Assert.That(createdAt.RouteValues!["id"], Is.EqualTo(1));
        Assert.That(createdAt.Value, Is.EqualTo(created));
    }

    [Test]
    public async Task GetGroups_ReturnsOkWithGroups()
    {
        var groups = new List<GroupDto>
        {
            new GroupDto(1, 1, "Кондитерский"),
            new GroupDto(2, 1, "Гастроном"),
        };
        _service.Setup(s => s.GetGroupsAsync(1)).ReturnsAsync(groups);

        var result = await _controller.GetGroups(1);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(groups));
    }

    #endregion

    #region Stock Items

    private static Product CreateProduct(int id = 10, string title = "Молоко") =>
        new()
        {
            Id = id, Title = title, CategoryId = 1, Category = new Category(), ProducerId = 1, Producer = new Producer()
        };

    [Test]
    public async Task CreateStockItem_ValidDto_ReturnsCreatedAtAction()
    {
        var product = CreateProduct();
        var dto = new CreateStockItemRequest(10, 150.50m, 100);
        var created = new StockItemDto(1, 1, product, 150.50m, 100);
        _service.Setup(s => s.CreateStockItemAsync(1, dto)).ReturnsAsync(created);

        var result = await _controller.CreateStockItem(1, dto);

        var createdAt = result.Result as CreatedAtActionResult;
        Assert.That(createdAt, Is.Not.Null);
        Assert.That(createdAt!.ActionName, Is.EqualTo(nameof(StoresController.GetStockItem)));
        Assert.That(createdAt.RouteValues!["storeId"], Is.EqualTo(1));
        Assert.That(createdAt.RouteValues["productId"], Is.EqualTo(10));
        Assert.That(createdAt.Value, Is.EqualTo(created));
    }

    [Test]
    public async Task GetStockItems_ReturnsOkWithItems()
    {
        var p1 = CreateProduct(10, "Молоко");
        var p2 = CreateProduct(11, "Кефир");
        var items = new List<StockItemDto>
        {
            new StockItemDto(1, 1, p1, 100m, 50),
            new StockItemDto(2, 1, p2, 80m, 30),
        };
        _service.Setup(s => s.GetStockItemsAsync(1)).ReturnsAsync(items);

        var result = await _controller.GetStockItems(1);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(items));
    }

    [Test]
    public async Task GetStockItem_ExistingItem_ReturnsOk()
    {
        var product = CreateProduct();
        var item = new StockItemDto(1, 1, product, 150m, 25);
        _service.Setup(s => s.GetStockItemAsync(1, 10)).ReturnsAsync(item);

        var result = await _controller.GetStockItem(1, 10);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(item));
    }

    [Test]
    public async Task GetStockItem_NotExisting_ReturnsNotFound()
    {
        _service.Setup(s => s.GetStockItemAsync(1, 999)).ReturnsAsync((StockItemDto?)null);

        var result = await _controller.GetStockItem(1, 999);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task UpdateStockItem_ExistingItem_ReturnsOk()
    {
        var product = CreateProduct();
        var dto = new UpdateStockItemDto { Cost = 200m };
        var updated = new StockItemDto(1, 1, product, 200m, 50);
        _service.Setup(s => s.UpdateStockItemAsync(1, 10, dto)).ReturnsAsync(updated);

        var result = await _controller.UpdateStockItem(1, 10, dto);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(updated));
    }

    [Test]
    public async Task UpdateStockItem_NotExisting_ReturnsNotFound()
    {
        var dto = new UpdateStockItemDto { Cost = 200m };
        _service.Setup(s => s.UpdateStockItemAsync(1, 999, dto)).ReturnsAsync((StockItemDto?)null);

        var result = await _controller.UpdateStockItem(1, 999, dto);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task UpdateStockItem_OnlyCost_ReturnsOk()
    {
        var product = CreateProduct();
        var dto = new UpdateStockItemDto { Cost = 200m };
        var updated = new StockItemDto(1, 1, product, 200m, 50);
        _service.Setup(s => s.UpdateStockItemAsync(1, 10, dto)).ReturnsAsync(updated);

        var result = await _controller.UpdateStockItem(1, 10, dto);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(updated));
    }

    [Test]
    public async Task UpdateStockItem_OnlyGroupId_ReturnsOk()
    {
        var product = CreateProduct();
        var dto = new UpdateStockItemDto { GroupId = 5 };
        var updated = new StockItemDto(1, 1, product, 150m, 50);
        _service.Setup(s => s.UpdateStockItemAsync(1, 10, dto)).ReturnsAsync(updated);

        var result = await _controller.UpdateStockItem(1, 10, dto);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(updated));
    }

    [Test]
    public async Task UpdateStore_OnlyTitle_ReturnsOk()
    {
        var dto = new UpdateStoreRequest { Title = "Новое название" };
        var updated = new StoreDto(1, "Новое название", "Адрес", "7700000001", "123");
        _service.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(updated);

        var result = await _controller.Update(1, dto);

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(updated));
    }

    #endregion
}
