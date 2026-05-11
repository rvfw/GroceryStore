using Ardalis.Result;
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

    [Test]
    public async Task GetById_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.GetByIdAsync(1))
            .ReturnsAsync(Result<StoreDto>.Success(new StoreDto(1, "S", "A", "7700000001")));

        var response = await _controller.GetById(1);

        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(Result<StoreDto>.NotFound());
        var response = await _controller.GetById(1);
        Assert.That(response.Result, Is.InstanceOf<ObjectResult>());
        Assert.That(((ObjectResult)response.Result!).StatusCode, Is.EqualTo(404));
    }

    [Test]
    public async Task Create_WhenCreated_ReturnsCreatedAtAction()
    {
        var request = new CreateStoreRequest("S", "A", "7700000001");
        _service.Setup(s => s.CreateAsync(request))
            .ReturnsAsync(Result<StoreDto>.Created(new StoreDto(1, "S", "A", "7700000001"), string.Empty));

        var response = await _controller.Create(request);
        Assert.That(response.Result, Is.InstanceOf<CreatedAtActionResult>());
    }

    [Test]
    public async Task AddGroup_WhenConflict_ReturnsConflict()
    {
        _service.Setup(s => s.AddGroupAsync(1, It.IsAny<CreateGroupRequest>()))
            .ReturnsAsync(Result<GroupDto>.Conflict("dup"));

        var response = await _controller.AddGroup(1, new CreateGroupRequest(1, "Бакалея"));
        Assert.That(response.Result, Is.InstanceOf<ObjectResult>());
        Assert.That(((ObjectResult)response.Result!).StatusCode, Is.EqualTo(409));
    }

    [Test]
    public async Task CreateStockItem_WhenNotFound_ReturnsNotFound()
    {
        _service.Setup(s => s.CreateStockItemAsync(1, It.IsAny<CreateStockItemRequest>()))
            .ReturnsAsync(Result<StockItemDto>.NotFound("Store was not found."));

        var response = await _controller.CreateStockItem(1, new CreateStockItemRequest(1, 100m, 1));
        Assert.That(response.Result, Is.InstanceOf<ObjectResult>());
        Assert.That(((ObjectResult)response.Result!).StatusCode, Is.EqualTo(404));
    }

    [Test]
    public async Task GetAll_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(Result<IEnumerable<StoreDto>>.Success(
            new[] { new StoreDto(1, "S", "A", "7700000001") }));
        var response = await _controller.GetAll();
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task Update_WhenSuccess_ReturnsOkWithPayload()
    {
        var dto = new StoreDto(1, "New", "A", "7700000001");
        _service.Setup(s => s.UpdateAsync(1, It.IsAny<UpdateStoreRequest>())).ReturnsAsync(Result<StoreDto>.Success(dto));
        var response = await _controller.Update(1, new UpdateStoreRequest { Title = "New" });
        var ok = response.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(dto));
    }

    [Test]
    public async Task GetGroups_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.GetGroupsAsync(1)).ReturnsAsync(Result<IEnumerable<GroupDto>>.Success(
            new[] { new GroupDto(1, 1, "Отдел 1") }));
        var response = await _controller.GetGroups(1);
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetStockItem_WhenSuccess_ReturnsOk()
    {
        var product = new Product
        {
            Id = 10, Title = "Товар", CategoryId = 1, Category = new Category { Id = 1, Title = "К" },
            ProducerId = 1, Producer = new Producer { Id = 1, Title = "П" }
        };
        _service.Setup(s => s.GetStockItemAsync(1, 10))
            .ReturnsAsync(Result<StockItemDto>.Success(new StockItemDto(1, 1, product, 100m, 10)));
        var response = await _controller.GetStockItem(1, 10);
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task UpdateStockItem_WhenNotFound_Returns404()
    {
        _service.Setup(s => s.UpdateStockItemAsync(1, 10, It.IsAny<UpdateStockItemDto>()))
            .ReturnsAsync(Result<StockItemDto>.NotFound("missing"));
        var response = await _controller.UpdateStockItem(1, 10, new UpdateStockItemDto { Cost = 20m });
        Assert.That(response.Result, Is.InstanceOf<ObjectResult>());
        Assert.That(((ObjectResult)response.Result!).StatusCode, Is.EqualTo(404));
    }
}
