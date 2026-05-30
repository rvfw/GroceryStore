using Ardalis.Result;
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

    [Test]
    public async Task GetAllAsync_WhenSuccess_ReturnsDtoCollection()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(Result<IEnumerable<Store>>.Success(
            new[]
            {
                new Store { Id = 1, Title = "S1", Address = "A1", Inn = "7700000001" },
                new Store { Id = 2, Title = "S2", Address = "A2", Inn = "7700000002" }
            }));

        var result = await _service.GetAllAsync();

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(Result<Store>.NotFound());
        var result = await _service.GetByIdAsync(10);
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateAsync_WhenSuccess_ReturnsCreatedDto()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Store>()))
            .ReturnsAsync(Result<Store>.Created(new Store { Id = 5, Title = "S", Address = "A", Inn = "7700000001", WarehouseVolumeMl = 1000 }));

        var result = await _service.CreateAsync(new CreateStoreRequest("S", "A", "7700000001") { WarehouseVolumeMl = 1000 });

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.EqualTo(5));
        Assert.That(result.Value.WarehouseVolumeMl, Is.EqualTo(1000));
    }

    [Test]
    public async Task CreateAsync_PassesWarehouseVolumeToRepository()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Store>()))
            .ReturnsAsync(Result<Store>.Created(new Store { Id = 6, Title = "S2", Address = "A2", Inn = "7700000002", WarehouseVolumeMl = 1500 }));

        await _service.CreateAsync(new CreateStoreRequest("S2", "A2", "7700000002") { WarehouseVolumeMl = 1500 });

        _repo.Verify(r => r.CreateAsync(It.Is<Store>(s => s.WarehouseVolumeMl == 1500)), Times.Once);
    }

    [Test]
    public async Task AddGroupAsync_WhenConflictFromRepository_ReturnsConflict()
    {
        _repo.Setup(r => r.AddGroupToStoreAsync(It.IsAny<Group>()))
            .ReturnsAsync(Result<Group>.Conflict("dup"));

        var result = await _service.AddGroupAsync(1, new CreateGroupRequest(1, "Бакалея"));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.Conflict));
    }

    [Test]
    public async Task UpdateStockItemAsync_WhenItemMissing_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetStockItemByIdAsync(1, 1)).ReturnsAsync(Result<StockItem>.NotFound());
        var result = await _service.UpdateStockItemAsync(1, 1, new UpdateStockItemDto { Cost = 10m });
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateStockItemAsync_WhenRepositoryCreated_ReturnsCreatedDto()
    {
        var product = new Product
        {
            Id = 10,
            Title = "Молоко",
            CategoryId = 1,
            Category = new Category { Id = 1, Title = "К" },
            ProducerId = 1,
            Producer = new Producer { Id = 1, Title = "П" }
        };

        _repo.Setup(r => r.CreateStockItemAsync(It.IsAny<StockItem>()))
            .ReturnsAsync(Result<StockItem>.Created(new StockItem(1, 10, 100m, 5) { Id = 1, Product = product }));

        var result = await _service.CreateStockItemAsync(1, new CreateStockItemRequest(10, 100m, 5));

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Product.Title, Is.EqualTo("Молоко"));
    }

    [Test]
    public async Task GetAllAsync_WhenRepositoryNotFound_MapsNotFound()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(Result<IEnumerable<Store>>.NotFound());
        var result = await _service.GetAllAsync();
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task UpdateAsync_WhenStoreExists_UsesExistingValuesForNullFields()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Result<Store>.Success(
            new Store { Id = 1, Title = "Old", Address = "A1", Inn = "7700000001", Phone = "123" }));
        _repo.Setup(r => r.UpdateAsync(1, It.IsAny<Store>())).ReturnsAsync(Result<Store>.Success(
            new Store { Id = 1, Title = "New", Address = "A1", Inn = "7700000001", Phone = "123" }));

        var result = await _service.UpdateAsync(1, new UpdateStoreRequest { Title = "New" });

        Assert.That(result.IsSuccess, Is.True);
        _repo.Verify(r => r.UpdateAsync(1, It.Is<Store>(s =>
            s.Title == "New" && s.Address == "A1" && s.Inn == "7700000001" && s.Phone == "123")), Times.Once);
    }

    [Test]
    public async Task GetGroupsAsync_WhenSuccess_ReturnsMapped()
    {
        _repo.Setup(r => r.GetGroupsByStoreIdAsync(1)).ReturnsAsync(Result<IEnumerable<Group>>.Success(
            new[] { new Group(1, "Отдел 1") { Id = 1 } }));
        var result = await _service.GetGroupsAsync(1);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.First().Title, Is.EqualTo("Отдел 1"));
    }

    [Test]
    public async Task GetStockItemAsync_WhenSuccess_ReturnsMapped()
    {
        var product = new Product
        {
            Id = 10, Title = "Товар", CategoryId = 1, Category = new Category { Id = 1, Title = "К" },
            ProducerId = 1, Producer = new Producer { Id = 1, Title = "П" }
        };
        _repo.Setup(r => r.GetStockItemByIdAsync(1, 10))
            .ReturnsAsync(Result<StockItem>.Success(new StockItem(1, 10, 25m, 7) { Product = product }));

        var result = await _service.GetStockItemAsync(1, 10);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Cost, Is.EqualTo(25m));
    }

    [Test]
    public async Task UpdateStockItemAsync_WhenRepositoryReturnsSuccess_ReturnsMapped()
    {
        var product = new Product
        {
            Id = 10, Title = "Товар", CategoryId = 1, Category = new Category { Id = 1, Title = "К" },
            ProducerId = 1, Producer = new Producer { Id = 1, Title = "П" }
        };
        _repo.Setup(r => r.GetStockItemByIdAsync(1, 10))
            .ReturnsAsync(Result<StockItem>.Success(new StockItem(1, 10, 20m, 7) { Product = product }));
        _repo.Setup(r => r.UpdateStockItemAsync(1, 10, It.IsAny<StockItem>()))
            .ReturnsAsync(Result<StockItem>.Success(new StockItem(1, 10, 30m, 9) { Product = product }));

        var result = await _service.UpdateStockItemAsync(1, 10, new UpdateStockItemDto { Cost = 30m, GroupId = 9 });
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Cost, Is.EqualTo(30m));
    }
}
