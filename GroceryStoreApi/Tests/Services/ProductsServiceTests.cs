using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Moq;

namespace Tests.Services;

[TestFixture]
public class ProductsServiceTests
{
    private Mock<IProductRepository> _repositoryMock = null!;
    private ProductsService _service = null!;

    [SetUp]
    public void Setup()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _service = new ProductsService(_repositoryMock.Object);
    }

    [Test]
    public async Task GetAllAsync_ReturnsProductDtos()
    {
        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Title = "Молоко",
                CategoryId = 1,
                Category = new Category { Title = "Молоко" },
                ProducerId = 1,
                Producer = new Producer { Title = "Завод" },
                GradeId = 1,
                Grade = new Grade { Title = "Высший" }
            },
            new Product
            {
                Id = 2,
                Title = "Кефир",
                CategoryId = 1,
                Category = new Category { Title = "Молоко" },
                ProducerId = 1,
                Producer = new Producer { Title = "Завод" },
                GradeId = 1,
                Grade = new Grade { Title = "Высший" }
            }
        };

        _repositoryMock.Setup(r => r.GetAllAsync(null, null))
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync();

        Assert.That(result.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task GetAllAsync_WithFilters_PassesFiltersToRepository()
    {
        _repositoryMock.Setup(r => r.GetAllAsync(1, 2))
            .ReturnsAsync(new List<Product>());

        await _service.GetAllAsync(1, 2);

        _repositoryMock.Verify(r => r.GetAllAsync(1, 2), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_ExistingId_ReturnsProductDto()
    {
        var product = new Product
        {
            Id = 1,
            Title = "Молоко",
            CategoryId = 1,
            Category = new Category { Title = "Молоко" },
            ProducerId = 1,
            Producer = new Producer { Title = "Завод" },
            GradeId = 1,
            Grade = new Grade { Title = "Высший" }
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _service.GetByIdAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Молоко"));
    }

    [Test]
    public async Task GetByIdAsync_NotExistingId_ReturnsNull()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_ValidDto_CreatesProduct()
    {
        var dto = new CreateProductDto("Сыр", 1, 1);

        var createdProduct = new Product
        {
            Id = 1,
            Title = "Сыр",
            CategoryId = 1,
            ProducerId = 1,
            Category = new Category { Title = "Категория" },
            Producer = new Producer { Title = "Производитель" }
        };

        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync(createdProduct);

        var result = await _service.CreateAsync(dto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Title, Is.EqualTo("Сыр"));
    }

    [Test]
    public async Task GetAllCategoriesAsync_ReturnsCategoryDtos()
    {
        var categories = new List<Category>
        {
            new Category { Id = 1, Title = "Молоко" },
            new Category { Id = 2, Title = "Хлеб" }
        };

        _repositoryMock.Setup(r => r.GetAllCategoriesAsync())
            .ReturnsAsync(categories);

        var result = await _service.GetAllCategoriesAsync();

        Assert.That(result.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task CreateCategoryAsync_ValidDto_CreatesCategory()
    {
        var dto = new CreateCategoryDto("Новая категория");
        var createdCategory = new Category { Id = 1, Title = "Новая категория" };

        _repositoryMock.Setup(r => r.CreateCategoryAsync(It.IsAny<Category>()))
            .ReturnsAsync(createdCategory);

        var result = await _service.CreateCategoryAsync(dto);

        Assert.That(result.Title, Is.EqualTo("Новая категория"));
    }

    [Test]
    public async Task GetAllProducersAsync_ReturnsProducerDtos()
    {
        var producers = new List<Producer>
        {
            new Producer { Id = 1, Title = "Завод 1" },
            new Producer { Id = 2, Title = "Завод 2" }
        };

        _repositoryMock.Setup(r => r.GetAllProducersAsync())
            .ReturnsAsync(producers);

        var result = await _service.GetAllProducersAsync();

        Assert.That(result.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task CreateProducerAsync_ValidDto_CreatesProducer()
    {
        var dto = new CreateProducerDto("Новый производитель");
        var createdProducer = new Producer { Id = 1, Title = "Новый производитель" };

        _repositoryMock.Setup(r => r.CreateProducerAsync(It.IsAny<Producer>()))
            .ReturnsAsync(createdProducer);

        var result = await _service.CreateProducerAsync(dto);

        Assert.That(result.Title, Is.EqualTo("Новый производитель"));
    }

    [Test]
    public async Task GetAllGradesAsync_ReturnsGradeDtos()
    {
        var grades = new List<Grade>
        {
            new Grade { Id = 1, Title = "Высший" },
            new Grade { Id = 2, Title = "Первый" }
        };

        _repositoryMock.Setup(r => r.GetAllGradesAsync())
            .ReturnsAsync(grades);

        var result = await _service.GetAllGradesAsync();

        Assert.That(result.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task CreateGradeAsync_ValidDto_CreatesGrade()
    {
        var dto = new CreateGradeDto("Второй сорт");
        var createdGrade = new Grade { Id = 1, Title = "Второй сорт" };

        _repositoryMock.Setup(r => r.CreateGradeAsync(It.IsAny<Grade>()))
            .ReturnsAsync(createdGrade);

        var result = await _service.CreateGradeAsync(dto);

        Assert.That(result.Title, Is.EqualTo("Второй сорт"));
    }
}
