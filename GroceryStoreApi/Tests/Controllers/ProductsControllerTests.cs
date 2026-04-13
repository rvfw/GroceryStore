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
    public async Task GetAll_ReturnsOkResult_WithProducts()
    {
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Молоко", 1, "Молоко", 1, "Завод", null, null),
            new ProductDto(2, "Кефир", 1, "Молоко", 1, "Завод", null, null)
        };

        _serviceMock.Setup(s => s.GetAllAsync(null, null))
            .ReturnsAsync(products);

        var result = await _controller.GetAll();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(products));
    }

    [Test]
    public async Task GetAll_WithFilters_PassesFiltersToService()
    {
        _serviceMock.Setup(s => s.GetAllAsync(1, 2))
            .ReturnsAsync(new List<ProductDto>());

        await _controller.GetAll(1, 2);

        _serviceMock.Verify(s => s.GetAllAsync(1, 2), Times.Once);
    }

    [Test]
    public async Task GetById_ExistingId_ReturnsOkResult()
    {
        var product = new ProductDto(1, "Молоко", 1, "Молоко", 1, "Завод", null, null);

        _serviceMock.Setup(s => s.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _controller.GetById(1);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(product));
    }

    [Test]
    public async Task GetById_NotExistingId_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(999))
            .ReturnsAsync((ProductDto?)null);

        var result = await _controller.GetById(999);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Create_ValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateProductRequest("Сыр", 1, 1);
        var createdProduct = new ProductDto(1, "Сыр", 1, "Категория", 1, "Производитель", null, null);

        _serviceMock.Setup(s => s.CreateAsync(dto))
            .ReturnsAsync(createdProduct);

        var result = await _controller.Create(dto);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdAtResult = result.Result as CreatedAtActionResult;
        Assert.That(createdAtResult!.Value, Is.EqualTo(createdProduct));
    }

    [Test]
    public async Task CreateCategory_ValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateCategoryRequest("Новая категория");
        var createdCategory = new CategoryDto(1, "Новая категория");

        _serviceMock.Setup(s => s.CreateCategoryAsync(dto))
            .ReturnsAsync(createdCategory);

        var result = await _controller.CreateCategory(dto);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
    }

    [Test]
    public async Task GetCategories_ReturnsOkResult_WithCategories()
    {
        var categories = new List<CategoryDto>
        {
            new CategoryDto(1, "Молоко"),
            new CategoryDto(2, "Хлеб")
        };

        _serviceMock.Setup(s => s.GetAllCategoriesAsync())
            .ReturnsAsync(categories);

        var result = await _controller.GetCategories();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task CreateProducer_ValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateProducerRequest("Новый производитель");
        var createdProducer = new ProducerDto(1, "Новый производитель");

        _serviceMock.Setup(s => s.CreateProducerAsync(dto))
            .ReturnsAsync(createdProducer);

        var result = await _controller.CreateProducer(dto);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
    }

    [Test]
    public async Task GetProducers_ReturnsOkResult_WithProducers()
    {
        var producers = new List<ProducerDto>
        {
            new ProducerDto(1, "Завод 1"),
            new ProducerDto(2, "Завод 2")
        };

        _serviceMock.Setup(s => s.GetAllProducersAsync())
            .ReturnsAsync(producers);

        var result = await _controller.GetProducers();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task CreateGrade_ValidDto_ReturnsCreatedAtAction()
    {
        var dto = new CreateGradeRequest("Высший сорт");
        var createdGrade = new GradeDto(1, "Высший сорт");

        _serviceMock.Setup(s => s.CreateGradeAsync(dto))
            .ReturnsAsync(createdGrade);

        var result = await _controller.CreateGrade(dto);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
    }

    [Test]
    public async Task GetGrades_ReturnsOkResult_WithGrades()
    {
        var grades = new List<GradeDto>
        {
            new GradeDto(1, "Высший"),
            new GradeDto(2, "Первый")
        };

        _serviceMock.Setup(s => s.GetAllGradesAsync())
            .ReturnsAsync(grades);

        var result = await _controller.GetGrades();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetAll_EmptyList_ReturnsOkResult()
    {
        _serviceMock.Setup(s => s.GetAllAsync(null, null))
            .ReturnsAsync(new List<ProductDto>());

        var result = await _controller.GetAll();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(new List<ProductDto>()));
    }

    [Test]
    public async Task GetAll_OnlyCategoryId_PassesFilterToService()
    {
        _serviceMock.Setup(s => s.GetAllAsync(5, null))
            .ReturnsAsync(new List<ProductDto>());

        await _controller.GetAll(categoryId: 5);

        _serviceMock.Verify(s => s.GetAllAsync(5, null), Times.Once);
    }

    [Test]
    public async Task GetAll_OnlyProducerId_PassesFilterToService()
    {
        _serviceMock.Setup(s => s.GetAllAsync(null, 3))
            .ReturnsAsync(new List<ProductDto>());

        await _controller.GetAll(producerId: 3);

        _serviceMock.Verify(s => s.GetAllAsync(null, 3), Times.Once);
    }

    [Test]
    public async Task Create_WithGradeId_ReturnsCreatedAtAction()
    {
        var dto = new CreateProductRequest("Сыр", 1, 1) { GradeId = 2 };
        var createdProduct = new ProductDto(1, "Сыр", 1, "Категория", 1, "Производитель", 2, "Высший");

        _serviceMock.Setup(s => s.CreateAsync(dto))
            .ReturnsAsync(createdProduct);

        var result = await _controller.Create(dto);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdAtResult = result.Result as CreatedAtActionResult;
        Assert.That(createdAtResult!.Value, Is.EqualTo(createdProduct));
    }

    [Test]
    public async Task GetCategories_EmptyList_ReturnsOkResult()
    {
        _serviceMock.Setup(s => s.GetAllCategoriesAsync())
            .ReturnsAsync(new List<CategoryDto>());

        var result = await _controller.GetCategories();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(new List<CategoryDto>()));
    }

    [Test]
    public async Task GetProducers_EmptyList_ReturnsOkResult()
    {
        _serviceMock.Setup(s => s.GetAllProducersAsync())
            .ReturnsAsync(new List<ProducerDto>());

        var result = await _controller.GetProducers();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(new List<ProducerDto>()));
    }

    [Test]
    public async Task GetGrades_EmptyList_ReturnsOkResult()
    {
        _serviceMock.Setup(s => s.GetAllGradesAsync())
            .ReturnsAsync(new List<GradeDto>());

        var result = await _controller.GetGrades();

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult!.Value, Is.EqualTo(new List<GradeDto>()));
    }
}
