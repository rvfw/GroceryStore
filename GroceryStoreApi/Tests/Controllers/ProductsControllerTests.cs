using GroceryStoreApi.Controllers;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

[TestFixture]
public class ProductsControllerTests
{
    private Mock<IProductsService> _serviceMock = null!;
    private ProductsController _controller = null!;

    [SetUp]
    public void Setup()
    {
        _serviceMock = new Mock<IProductsService>();
        _controller = new ProductsController(_serviceMock.Object);
    }

    [Test]
    public async Task GetProducts_ReturnsOk_WithProducts()
    {
        var products = new List<ProductDto>
        {
            new(1, "Молоко", 1, "Молочные", 1, "Завод", null, null),
            new(2, "Кефир", 1, "Молочные", 1, "Завод", null, null)
        };

        _serviceMock.Setup(s => s.FindProductsAsync(null, null, "", 10)).ReturnsAsync(products);

        var result = await _controller.GetProducts();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.EqualTo(products));
    }

    [Test]
    public async Task GetProducts_WithSearchAndLimit_PassesParametersToService()
    {
        _serviceMock.Setup(s => s.FindProductsAsync(3, 7, "мол", 2))
            .ReturnsAsync(new List<ProductDto>());

        await _controller.GetProducts(categoryId: 3, producerId: 7, query: "мол", limit: 2);

        _serviceMock.Verify(s => s.FindProductsAsync(3, 7, "мол", 2), Times.Once);
    }

    [Test]
    public async Task GetById_ExistingId_ReturnsOk()
    {
        var product = new ProductDto(10, "Сыр", 1, "Молочные", 2, "Ферма", null, null);
        _serviceMock.Setup(s => s.GetByIdAsync(10)).ReturnsAsync(product);

        var result = await _controller.GetById(10);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.EqualTo(product));
    }

    [Test]
    public async Task GetById_NotFound_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(404)).ReturnsAsync((ProductDto?)null);

        var result = await _controller.GetById(404);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var request = new CreateProductRequest("Йогурт", 1, 1);
        var created = new ProductDto(12, "Йогурт", 1, "Молочные", 1, "Завод", null, null);
        _serviceMock.Setup(s => s.CreateAsync(request)).ReturnsAsync(created);

        var result = await _controller.Create(request);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdAt = (CreatedAtActionResult)result.Result!;
        Assert.That(createdAt.Value, Is.EqualTo(created));
    }

    [Test]
    public async Task FindCategories_WithSearchAndLimit_PassesParametersToService()
    {
        var categories = new List<CategoryDto> { new(1, "Молочные") };
        _serviceMock.Setup(s => s.FindCategoriesAsync("мол", 3)).ReturnsAsync(categories);

        var result = await _controller.FindCategories("мол", 3);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        _serviceMock.Verify(s => s.FindCategoriesAsync("мол", 3), Times.Once);
    }

    [Test]
    public async Task FindProducers_WithSearchAndLimit_PassesParametersToService()
    {
        var producers = new List<ProducerDto> { new(1, "Молкомбинат") };
        _serviceMock.Setup(s => s.FindProducersAsync("мол", 4)).ReturnsAsync(producers);

        var result = await _controller.FindProducers("мол", 4);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        _serviceMock.Verify(s => s.FindProducersAsync("мол", 4), Times.Once);
    }

    [Test]
    public async Task FindGrades_WithSearchAndLimit_PassesParametersToService()
    {
        var grades = new List<GradeDto> { new(1, "Высший") };
        _serviceMock.Setup(s => s.FindGradesAsync("выс", 5)).ReturnsAsync(grades);

        var result = await _controller.FindGrades("выс", 5);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        _serviceMock.Verify(s => s.FindGradesAsync("выс", 5), Times.Once);
    }

    [Test]
    public async Task GetProducts_OnlyCategoryId_PassesFilter()
    {
        _serviceMock.Setup(s => s.FindProductsAsync(5, null, "", 10))
            .ReturnsAsync(new List<ProductDto>());

        await _controller.GetProducts(categoryId: 5);

        _serviceMock.Verify(s => s.FindProductsAsync(5, null, "", 10), Times.Once);
    }

    [Test]
    public async Task GetProducts_OnlyProducerId_PassesFilter()
    {
        _serviceMock.Setup(s => s.FindProductsAsync(null, 3, "", 10))
            .ReturnsAsync(new List<ProductDto>());

        await _controller.GetProducts(producerId: 3);

        _serviceMock.Verify(s => s.FindProductsAsync(null, 3, "", 10), Times.Once);
    }

    [Test]
    public async Task Create_WithGradeId_ReturnsCreatedAtAction()
    {
        var request = new CreateProductRequest("Сыр", 1, 1) { GradeId = 2 };
        var created = new ProductDto(12, "Сыр", 1, "Молочные", 1, "Завод", 2, "Высший");
        _serviceMock.Setup(s => s.CreateAsync(request)).ReturnsAsync(created);

        var result = await _controller.Create(request);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdAt = (CreatedAtActionResult)result.Result!;
        Assert.That(createdAt.Value, Is.EqualTo(created));
    }

    [Test]
    public async Task FindCategories_EmptyList_ReturnsOk()
    {
        _serviceMock.Setup(s => s.FindCategoriesAsync("", 10)).ReturnsAsync(new List<CategoryDto>());

        var result = await _controller.FindCategories();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task FindProducers_EmptyList_ReturnsOk()
    {
        _serviceMock.Setup(s => s.FindProducersAsync("", 10)).ReturnsAsync(new List<ProducerDto>());

        var result = await _controller.FindProducers();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task FindGrades_EmptyList_ReturnsOk()
    {
        _serviceMock.Setup(s => s.FindGradesAsync("", 10)).ReturnsAsync(new List<GradeDto>());

        var result = await _controller.FindGrades();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }
}
