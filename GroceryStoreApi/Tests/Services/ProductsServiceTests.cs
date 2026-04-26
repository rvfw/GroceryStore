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
    public async Task FindProductsAsync_MapsToDto()
    {
        var products = new List<Product>
        {
            new()
            {
                Id = 1,
                Title = "Молоко",
                CategoryId = 10,
                Category = new Category { Id = 10, Title = "Молочные" },
                ProducerId = 20,
                Producer = new Producer { Id = 20, Title = "Завод" },
                GradeId = 30,
                Grade = new Grade { Id = 30, Title = "Высший" },
                WeightG = 900
            }
        };

        _repositoryMock.Setup(r => r.FindProductsAsync(null, null, "", 10))
            .ReturnsAsync(products);

        var result = (await _service.FindProductsAsync()).ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Title, Is.EqualTo("Молоко"));
        Assert.That(result[0].CategoryTitle, Is.EqualTo("Молочные"));
        Assert.That(result[0].ProducerTitle, Is.EqualTo("Завод"));
        Assert.That(result[0].GradeTitle, Is.EqualTo("Высший"));
        Assert.That(result[0].WeightG, Is.EqualTo(900));
    }

    [Test]
    public async Task FindProductsAsync_WithSearchAndLimit_PassesParametersToRepository()
    {
        _repositoryMock.Setup(r => r.FindProductsAsync(1, 2, "мол", 3))
            .ReturnsAsync(new List<Product>());

        await _service.FindProductsAsync(1, 2, "мол", 3);

        _repositoryMock.Verify(r => r.FindProductsAsync(1, 2, "мол", 3), Times.Once);
    }

    [Test]
    public async Task GetByIdAsync_NotFound_ReturnsNull()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task CreateAsync_PassesMappedEntityToRepository()
    {
        var request = new CreateProductRequest("Сыр", 1, 2) { GradeId = 3, VolumeMl = 250 };
        var created = new Product
        {
            Id = 5,
            Title = "Сыр",
            CategoryId = 1,
            Category = new Category { Id = 1, Title = "Молочные" },
            ProducerId = 2,
            Producer = new Producer { Id = 2, Title = "Ферма" },
            GradeId = 3,
            Grade = new Grade { Id = 3, Title = "Премиум" },
            VolumeMl = 250
        };

        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Product>())).ReturnsAsync(created);

        var result = await _service.CreateAsync(request);

        Assert.That(result.Id, Is.EqualTo(5));
        _repositoryMock.Verify(r => r.CreateAsync(It.Is<Product>(p =>
            p.Title == "Сыр" &&
            p.CategoryId == 1 &&
            p.ProducerId == 2 &&
            p.GradeId == 3 &&
            p.VolumeMl == 250
        )), Times.Once);
    }

    [Test]
    public async Task FindCategoriesAsync_WithSearchAndLimit_MapsAndPassesParameters()
    {
        _repositoryMock.Setup(r => r.FindCategoriesAsync("мол", 2))
            .ReturnsAsync(new List<Category>
            {
                new() { Id = 1, Title = "Молочные" },
                new() { Id = 2, Title = "Кисломолочные" }
            });

        var result = (await _service.FindCategoriesAsync("мол", 2)).ToList();

        Assert.That(result.Select(x => x.Title), Is.EquivalentTo(new[] { "Молочные", "Кисломолочные" }));
        _repositoryMock.Verify(r => r.FindCategoriesAsync("мол", 2), Times.Once);
    }

    [Test]
    public async Task FindProducersAsync_WithSearchAndLimit_MapsAndPassesParameters()
    {
        _repositoryMock.Setup(r => r.FindProducersAsync("фер", 1))
            .ReturnsAsync(new List<Producer> { new() { Id = 5, Title = "Фермерский двор" } });

        var result = (await _service.FindProducersAsync("фер", 1)).ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Title, Is.EqualTo("Фермерский двор"));
        _repositoryMock.Verify(r => r.FindProducersAsync("фер", 1), Times.Once);
    }

    [Test]
    public async Task FindGradesAsync_WithSearchAndLimit_MapsAndPassesParameters()
    {
        _repositoryMock.Setup(r => r.FindGradesAsync("выс", 4))
            .ReturnsAsync(new List<Grade> { new() { Id = 2, Title = "Высший" } });

        var result = (await _service.FindGradesAsync("выс", 4)).ToList();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Title, Is.EqualTo("Высший"));
        _repositoryMock.Verify(r => r.FindGradesAsync("выс", 4), Times.Once);
    }

    [Test]
    public async Task FindProductsAsync_EmptyRepositoryResult_ReturnsEmpty()
    {
        _repositoryMock.Setup(r => r.FindProductsAsync(null, null, "", 10))
            .ReturnsAsync(new List<Product>());

        var result = await _service.FindProductsAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task FindProductsAsync_OnlyCategoryId_PassesFilter()
    {
        _repositoryMock.Setup(r => r.FindProductsAsync(9, null, "", 10))
            .ReturnsAsync(new List<Product>());

        await _service.FindProductsAsync(categoryId: 9);

        _repositoryMock.Verify(r => r.FindProductsAsync(9, null, "", 10), Times.Once);
    }

    [Test]
    public async Task FindProductsAsync_OnlyProducerId_PassesFilter()
    {
        _repositoryMock.Setup(r => r.FindProductsAsync(null, 4, "", 10))
            .ReturnsAsync(new List<Product>());

        await _service.FindProductsAsync(producerId: 4);

        _repositoryMock.Verify(r => r.FindProductsAsync(null, 4, "", 10), Times.Once);
    }

    [Test]
    public async Task FindProductsAsync_DefaultLimit_Uses10()
    {
        _repositoryMock.Setup(r => r.FindProductsAsync(null, null, "мо", 10))
            .ReturnsAsync(new List<Product>());

        await _service.FindProductsAsync(query: "мо");

        _repositoryMock.Verify(r => r.FindProductsAsync(null, null, "мо", 10), Times.Once);
    }

    [Test]
    public async Task CreateCategoryAsync_MapsResult()
    {
        var request = new CreateCategoryRequest("Бакалея");
        _repositoryMock.Setup(r => r.CreateCategoryAsync(It.IsAny<Category>()))
            .ReturnsAsync(new Category { Id = 7, Title = "Бакалея" });

        var result = await _service.CreateCategoryAsync(request);

        Assert.That(result.Id, Is.EqualTo(7));
        Assert.That(result.Title, Is.EqualTo("Бакалея"));
        _repositoryMock.Verify(r => r.CreateCategoryAsync(It.Is<Category>(c => c.Title == "Бакалея")), Times.Once);
    }

    [Test]
    public async Task CreateProducerAsync_MapsResult()
    {
        var request = new CreateProducerRequest("Новый завод");
        _repositoryMock.Setup(r => r.CreateProducerAsync(It.IsAny<Producer>()))
            .ReturnsAsync(new Producer { Id = 8, Title = "Новый завод" });

        var result = await _service.CreateProducerAsync(request);

        Assert.That(result.Id, Is.EqualTo(8));
        Assert.That(result.Title, Is.EqualTo("Новый завод"));
        _repositoryMock.Verify(r => r.CreateProducerAsync(It.Is<Producer>(p => p.Title == "Новый завод")), Times.Once);
    }

    [Test]
    public async Task CreateGradeAsync_MapsResult()
    {
        var request = new CreateGradeRequest("Экстра");
        _repositoryMock.Setup(r => r.CreateGradeAsync(It.IsAny<Grade>()))
            .ReturnsAsync(new Grade { Id = 9, Title = "Экстра" });

        var result = await _service.CreateGradeAsync(request);

        Assert.That(result.Id, Is.EqualTo(9));
        Assert.That(result.Title, Is.EqualTo("Экстра"));
        _repositoryMock.Verify(r => r.CreateGradeAsync(It.Is<Grade>(g => g.Title == "Экстра")), Times.Once);
    }

    [Test]
    public async Task FindCategoriesAsync_EmptyResult_ReturnsEmpty()
    {
        _repositoryMock.Setup(r => r.FindCategoriesAsync("", 10)).ReturnsAsync(new List<Category>());

        var result = await _service.FindCategoriesAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task FindProducersAsync_EmptyResult_ReturnsEmpty()
    {
        _repositoryMock.Setup(r => r.FindProducersAsync("", 10)).ReturnsAsync(new List<Producer>());

        var result = await _service.FindProducersAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task FindGradesAsync_EmptyResult_ReturnsEmpty()
    {
        _repositoryMock.Setup(r => r.FindGradesAsync("", 10)).ReturnsAsync(new List<Grade>());

        var result = await _service.FindGradesAsync();

        Assert.That(result, Is.Empty);
    }
}
