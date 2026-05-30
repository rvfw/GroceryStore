using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Moq;

namespace Tests.Services;

[TestFixture]
public class ProductsServiceTests
{
    private Mock<IProductRepository> _repo = null!;
    private ProductsService _service = null!;

    [SetUp]
    public void Setup()
    {
        _repo = new Mock<IProductRepository>();
        _service = new ProductsService(_repo.Object);
    }

    [Test]
    public async Task FindProductsAsync_WhenSuccess_ReturnsMappedDtos()
    {
        _repo.Setup(r => r.FindProductsAsync(null, null, "", 10))
            .ReturnsAsync(Result<IEnumerable<Product>>.Success(new[]
            {
                new Product
            {
                Id = 1,
                Title = "Молоко",
                CategoryId = 1,
                Category = new Category { Id = 1, Title = "Категория" },
                ProducerId = 1,
                Producer = new Producer { Id = 1, Title = "Производитель" },
                ShelfLifeDays = 14
            }
            }));

        var result = await _service.FindProductsAsync();
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.First().Title, Is.EqualTo("Молоко"));
        Assert.That(result.Value.First().ShelfLifeDays, Is.EqualTo(14));
    }

    [Test]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(Result<Product>.NotFound());
        var result = await _service.GetByIdAsync(1);
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateAsync_WhenRepositoryCreated_ReturnsCreated()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync(Result<Product>.Created(new Product
            {
                Id = 5,
                Title = "Сыр",
                CategoryId = 1,
                Category = new Category { Id = 1, Title = "Категория" },
                ProducerId = 1,
                Producer = new Producer { Id = 1, Title = "Производитель" },
                ShelfLifeDays = 21
            }));

        var result = await _service.CreateAsync(new CreateProductRequest("Сыр", 1, 1));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.EqualTo(5));
        Assert.That(result.Value.ShelfLifeDays, Is.EqualTo(21));
    }

    [Test]
    public async Task FindCategoriesAsync_WhenSuccess_ReturnsDtos()
    {
        _repo.Setup(r => r.FindCategoriesAsync("мол", 3))
            .ReturnsAsync(Result<IEnumerable<Category>>.Success(new[] { new Category { Id = 1, Title = "Молочные" } }));

        var result = await _service.FindCategoriesAsync("мол", 3);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.First().Title, Is.EqualTo("Молочные"));
    }

    [Test]
    public async Task FindProductsAsync_WhenRepositoryNotFound_MapsNotFound()
    {
        _repo.Setup(r => r.FindProductsAsync(null, null, "", 10)).ReturnsAsync(Result<IEnumerable<Product>>.NotFound());
        var result = await _service.FindProductsAsync();
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task FindProductsAsync_WithNullQuery_UsesEmptyString()
    {
        _repo.Setup(r => r.FindProductsAsync(1, 2, "", 5))
            .ReturnsAsync(Result<IEnumerable<Product>>.Success(Array.Empty<Product>()));

        await _service.FindProductsAsync(1, 2, null, 5);
        _repo.Verify(r => r.FindProductsAsync(1, 2, "", 5), Times.Once);
    }

    [Test]
    public async Task CreateAsync_PassesFieldsToRepository()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync(Result<Product>.Created(new Product
            {
                Id = 7,
                Title = "Йогурт",
                CategoryId = 2,
                Category = new Category { Id = 2, Title = "К" },
                ProducerId = 3,
                Producer = new Producer { Id = 3, Title = "П" },
                ShelfLifeDays = 21
            }));

        await _service.CreateAsync(new CreateProductRequest("Йогурт", 2, 3) { GradeId = 4, WeightG = 900, VolumeMl = 500, ShelfLifeDays = 21 });

        _repo.Verify(r => r.CreateAsync(It.Is<Product>(p =>
            p.Title == "Йогурт" &&
            p.CategoryId == 2 &&
            p.ProducerId == 3 &&
            p.GradeId == 4 &&
            p.WeightG == 900 &&
            p.VolumeMl == 500 &&
            p.ShelfLifeDays == 21
        )), Times.Once);
    }

    [Test]
    public async Task CreateAsync_PassesShelfLifeToRepository()
    {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync(Result<Product>.Created(new Product
            {
                Id = 8,
                Title = "Сок",
                CategoryId = 2,
                Category = new Category { Id = 2, Title = "К" },
                ProducerId = 3,
                Producer = new Producer { Id = 3, Title = "П" }
            }));

        await _service.CreateAsync(new CreateProductRequest("Сок", 2, 3) { ShelfLifeDays = 21 });

        _repo.Verify(r => r.CreateAsync(It.Is<Product>(p => p.ShelfLifeDays == 21)), Times.Once);
    }

    [Test]
    public async Task FindProducersAsync_WhenSuccess_ReturnsDtos()
    {
        _repo.Setup(r => r.FindProducersAsync("abc", 4))
            .ReturnsAsync(Result<IEnumerable<Producer>>.Success(new[] { new Producer { Id = 1, Title = "P1" } }));
        var result = await _service.FindProducersAsync("abc", 4);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.First().Title, Is.EqualTo("P1"));
    }

    [Test]
    public async Task FindGradesAsync_WhenSuccess_ReturnsDtos()
    {
        _repo.Setup(r => r.FindGradesAsync("g", 4))
            .ReturnsAsync(Result<IEnumerable<Grade>>.Success(new[] { new Grade { Id = 1, Title = "G1" } }));
        var result = await _service.FindGradesAsync("g", 4);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.First().Title, Is.EqualTo("G1"));
    }

    [Test]
    public async Task CreateCategoryAsync_WhenConflict_MapsConflict()
    {
        _repo.Setup(r => r.CreateCategoryAsync(It.IsAny<Category>())).ReturnsAsync(Result<Category>.Conflict("dup"));
        var result = await _service.CreateCategoryAsync(new CreateCategoryRequest("Dup"));
        Assert.That(result.Status, Is.EqualTo(ResultStatus.Conflict));
    }
}
