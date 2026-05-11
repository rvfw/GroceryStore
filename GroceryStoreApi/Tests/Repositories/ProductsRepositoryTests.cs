using Ardalis.Result;
using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests.Repositories;

[TestFixture]
public class ProductsRepositoryTests
{
    private ApplicationDbContext _context = null!;
    private ProductsRepository _repository = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ProductsRepository(_context);

        var category = new Category { Id = 1, Title = "Молочные" };
        var producer = new Producer { Id = 1, Title = "Завод" };
        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        _context.Products.Add(new Product { Id = 1, Title = "Молоко 3.2%", CategoryId = 1, ProducerId = 1 });
        _context.SaveChanges();
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [Test]
    public async Task GetByIdAsync_WhenMissing_ReturnsNotFound()
    {
        var result = await _repository.GetByIdAsync(999);
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task FindProductsAsync_WithQueryAndLimit_ReturnsSuccessAndFiltered()
    {
        var result = await _repository.FindProductsAsync(query: "мол", limit: 1);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task CreateAsync_WhenValid_ReturnsCreated()
    {
        var result = await _repository.CreateAsync(new Product
        {
            Title = "Кефир",
            CategoryId = 1,
            ProducerId = 1
        });

        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.GreaterThan(0));
    }

    [Test]
    public async Task FindCategoriesAsync_WithNegativeLimit_ReturnsSuccessEmpty()
    {
        var result = await _repository.FindCategoriesAsync(limit: -1);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.Empty);
    }

    [Test]
    public async Task FindProductsAsync_WithCategoryFilter_ReturnsOnlyCategoryItems()
    {
        _context.Categories.Add(new Category { Id = 2, Title = "Бакалея" });
        _context.Producers.Add(new Producer { Id = 2, Title = "Ферма" });
        _context.Products.Add(new Product { Id = 2, Title = "Крупа", CategoryId = 2, ProducerId = 2 });
        await _context.SaveChangesAsync();

        var result = await _repository.FindProductsAsync(categoryId: 2);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Count(), Is.EqualTo(1));
        Assert.That(result.Value.First().Title, Is.EqualTo("Крупа"));
    }

    [Test]
    public async Task FindProductsAsync_WithProducerFilter_ReturnsOnlyProducerItems()
    {
        _context.Producers.Add(new Producer { Id = 3, Title = "Новый" });
        _context.Products.Add(new Product { Id = 3, Title = "Сметана", CategoryId = 1, ProducerId = 3 });
        await _context.SaveChangesAsync();

        var result = await _repository.FindProductsAsync(producerId: 3);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Count(), Is.EqualTo(1));
        Assert.That(result.Value.First().Title, Is.EqualTo("Сметана"));
    }

    [Test]
    public async Task FindProductsAsync_WithZeroLimit_ReturnsEmpty()
    {
        var result = await _repository.FindProductsAsync(limit: 0);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.Empty);
    }

    [Test]
    public async Task GetByIdAsync_WhenExists_ReturnsSuccess()
    {
        var result = await _repository.GetByIdAsync(1);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Title, Is.EqualTo("Молоко 3.2%"));
    }

    [Test]
    public async Task FindProducersAsync_WithQuery_ReturnsMatched()
    {
        var result = await _repository.FindProducersAsync("зав", 10);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value.Any(x => x.Title.Contains("Завод", StringComparison.OrdinalIgnoreCase)), Is.True);
    }

    [Test]
    public async Task FindGradesAsync_WhenNoData_ReturnsSuccessEmpty()
    {
        var result = await _repository.FindGradesAsync(limit: 10);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.Empty);
    }

    [Test]
    public async Task GetCategoryByIdAsync_WhenMissing_ReturnsNotFound()
    {
        var result = await _repository.GetCategoryByIdAsync(999);
        Assert.That(result.Status, Is.EqualTo(ResultStatus.NotFound));
    }

    [Test]
    public async Task CreateCategoryAsync_WhenValid_ReturnsCreated()
    {
        var result = await _repository.CreateCategoryAsync(new Category { Title = "Напитки" });
        Assert.That(result.Status, Is.EqualTo(ResultStatus.Created));
        Assert.That(result.Value.Id, Is.GreaterThan(0));
    }
}
