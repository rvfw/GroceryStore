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
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ProductsRepository(_context);
        SeedData();
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    private void SeedData()
    {
        _context.Categories.AddRange(
            new Category { Id = 1, Title = "Молочные" },
            new Category { Id = 2, Title = "Бакалея" },
            new Category { Id = 3, Title = "Морозильник" }
        );

        _context.Producers.AddRange(
            new Producer { Id = 1, Title = "Молочный завод" },
            new Producer { Id = 2, Title = "Фермерское хозяйство" },
            new Producer { Id = 3, Title = "Хлебокомбинат" }
        );

        _context.Grades.AddRange(
            new Grade { Id = 1, Title = "Высший" },
            new Grade { Id = 2, Title = "Первый" },
            new Grade { Id = 3, Title = "Отборный" }
        );

        _context.Products.AddRange(
            new Product
            {
                Id = 1, Title = "Молоко 3.2%", CategoryId = 1, ProducerId = 1, GradeId = 1,
                Category = _context.Categories.Local.First(c => c.Id == 1),
                Producer = _context.Producers.Local.First(p => p.Id == 1),
                Grade = _context.Grades.Local.First(g => g.Id == 1)
            },
            new Product
            {
                Id = 2, Title = "Кефир 2.5%", CategoryId = 1, ProducerId = 2, GradeId = 2,
                Category = _context.Categories.Local.First(c => c.Id == 1),
                Producer = _context.Producers.Local.First(p => p.Id == 2),
                Grade = _context.Grades.Local.First(g => g.Id == 2)
            },
            new Product
            {
                Id = 3, Title = "Хлеб ржаной", CategoryId = 2, ProducerId = 3, GradeId = null,
                Category = _context.Categories.Local.First(c => c.Id == 2),
                Producer = _context.Producers.Local.First(p => p.Id == 3)
            },
            new Product
            {
                Id = 4, Title = "Мороженое пломбир", CategoryId = 3, ProducerId = 1, GradeId = 3,
                Category = _context.Categories.Local.First(c => c.Id == 3),
                Producer = _context.Producers.Local.First(p => p.Id == 1),
                Grade = _context.Grades.Local.First(g => g.Id == 3)
            }
        );

        _context.SaveChanges();
    }

    [Test]
    public async Task FindProductsAsync_ReturnsAll_WithDefaultParameters()
    {
        var products = (await _repository.FindProductsAsync()).ToList();

        Assert.That(products, Has.Count.EqualTo(4));
    }

    [Test]
    public async Task FindProductsAsync_WithCategoryAndProducer_FiltersCorrectly()
    {
        var products = (await _repository.FindProductsAsync(categoryId: 1, producerId: 2)).ToList();

        Assert.That(products, Has.Count.EqualTo(1));
        Assert.That(products[0].Title, Is.EqualTo("Кефир 2.5%"));
    }

    [Test]
    public async Task FindProductsAsync_WithSearchQuery_ReturnsMatchingProducts()
    {
        var products = (await _repository.FindProductsAsync(query: "моло", limit: 10)).ToList();

        Assert.That(products.Any(p => p.Title.Contains("Молоко")), Is.True);
    }

    [Test]
    public async Task FindProductsAsync_WithLimit_ReturnsLimitedAmount()
    {
        var products = (await _repository.FindProductsAsync(limit: 2)).ToList();

        Assert.That(products, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task FindProductsAsync_WithNegativeLimit_ReturnsEmpty()
    {
        var products = (await _repository.FindProductsAsync(limit: -1)).ToList();

        Assert.That(products, Is.Empty);
    }

    [Test]
    public async Task FindCategoriesAsync_WithSearchAndLimit_ReturnsExpected()
    {
        var categories = (await _repository.FindCategoriesAsync(query: "мо", limit: 2)).ToList();

        Assert.That(categories.Count, Is.LessThanOrEqualTo(2));
        Assert.That(categories.Any(c => c.Title.Contains("Мо", StringComparison.OrdinalIgnoreCase)), Is.True);
    }

    [Test]
    public async Task FindProducersAsync_WithSearchAndLimit_ReturnsExpected()
    {
        var producers = (await _repository.FindProducersAsync(query: "фер", limit: 1)).ToList();

        Assert.That(producers, Has.Count.EqualTo(1));
        Assert.That(producers[0].Title, Does.Contain("Фермер").IgnoreCase);
    }

    [Test]
    public async Task FindGradesAsync_WithSearchAndLimit_ReturnsExpected()
    {
        var grades = (await _repository.FindGradesAsync(query: "выс", limit: 5)).ToList();

        Assert.That(grades, Is.Not.Empty);
        Assert.That(grades.Any(g => g.Title.Contains("Высш", StringComparison.OrdinalIgnoreCase)), Is.True);
    }

    [Test]
    public async Task GetByIdAsync_ExistingId_ReturnsProductWithRelations()
    {
        var product = await _repository.GetByIdAsync(1);

        Assert.That(product, Is.Not.Null);
        Assert.That(product!.Category, Is.Not.Null);
        Assert.That(product.Producer, Is.Not.Null);
    }

    [Test]
    public async Task CreateAsync_PersistsAndReturnsEntity()
    {
        var product = new Product
        {
            Title = "Сметана",
            CategoryId = 1,
            ProducerId = 1,
            GradeId = 1
        };

        var created = await _repository.CreateAsync(product);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Сметана"));
    }

    [Test]
    public async Task FindProductsAsync_WithZeroLimit_ReturnsEmpty()
    {
        var products = await _repository.FindProductsAsync(limit: 0);

        Assert.That(products, Is.Empty);
    }

    [Test]
    public async Task FindProductsAsync_WithEmptyQueryAndLimit_ReturnsFirstItemsByLimit()
    {
        var products = (await _repository.FindProductsAsync(query: "", limit: 3)).ToList();

        Assert.That(products, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task FindCategoriesAsync_WithNegativeLimit_ReturnsEmpty()
    {
        var categories = await _repository.FindCategoriesAsync(limit: -1);

        Assert.That(categories, Is.Empty);
    }

    [Test]
    public async Task FindProducersAsync_WithZeroLimit_ReturnsEmpty()
    {
        var producers = await _repository.FindProducersAsync(limit: 0);

        Assert.That(producers, Is.Empty);
    }

    [Test]
    public async Task FindGradesAsync_WithNegativeLimit_ReturnsEmpty()
    {
        var grades = await _repository.FindGradesAsync(limit: -2);

        Assert.That(grades, Is.Empty);
    }

    [Test]
    public async Task GetByIdAsync_NonExisting_ReturnsNull()
    {
        var product = await _repository.GetByIdAsync(9999);

        Assert.That(product, Is.Null);
    }

    [Test]
    public async Task GetCategoryByIdAsync_Existing_ReturnsCategory()
    {
        var category = await _repository.GetCategoryByIdAsync(1);

        Assert.That(category, Is.Not.Null);
        Assert.That(category!.Title, Is.EqualTo("Молочные"));
    }

    [Test]
    public async Task GetCategoryByIdAsync_NotFound_ReturnsNull()
    {
        var category = await _repository.GetCategoryByIdAsync(9999);

        Assert.That(category, Is.Null);
    }

    [Test]
    public async Task GetProducerByIdAsync_Existing_ReturnsProducer()
    {
        var producer = await _repository.GetProducerByIdAsync(1);

        Assert.That(producer, Is.Not.Null);
        Assert.That(producer!.Title, Is.EqualTo("Молочный завод"));
    }

    [Test]
    public async Task GetProducerByIdAsync_NotFound_ReturnsNull()
    {
        var producer = await _repository.GetProducerByIdAsync(9999);

        Assert.That(producer, Is.Null);
    }

    [Test]
    public async Task GetGradeByIdAsync_Existing_ReturnsGrade()
    {
        var grade = await _repository.GetGradeByIdAsync(1);

        Assert.That(grade, Is.Not.Null);
        Assert.That(grade!.Title, Is.EqualTo("Высший"));
    }

    [Test]
    public async Task GetGradeByIdAsync_NotFound_ReturnsNull()
    {
        var grade = await _repository.GetGradeByIdAsync(9999);

        Assert.That(grade, Is.Null);
    }

    [Test]
    public async Task CreateCategoryAsync_PersistsCategory()
    {
        var created = await _repository.CreateCategoryAsync(new Category { Title = "Напитки" });

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Напитки"));
    }

    [Test]
    public async Task CreateProducerAsync_PersistsProducer()
    {
        var created = await _repository.CreateProducerAsync(new Producer { Title = "Новый производитель" });

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Новый производитель"));
    }

    [Test]
    public async Task CreateGradeAsync_PersistsGrade()
    {
        var created = await _repository.CreateGradeAsync(new Grade { Title = "Премиум" });

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Премиум"));
    }

    [Test]
    public async Task FindCategoriesAsync_EmptyTable_ReturnsEmpty()
    {
        _context.Products.RemoveRange(_context.Products);
        await _context.SaveChangesAsync();
        _context.Categories.RemoveRange(_context.Categories);
        await _context.SaveChangesAsync();

        var categories = await _repository.FindCategoriesAsync();

        Assert.That(categories, Is.Empty);
    }

    [Test]
    public async Task FindProducersAsync_EmptyTable_ReturnsEmpty()
    {
        _context.Products.RemoveRange(_context.Products);
        await _context.SaveChangesAsync();
        _context.Producers.RemoveRange(_context.Producers);
        await _context.SaveChangesAsync();

        var producers = await _repository.FindProducersAsync();

        Assert.That(producers, Is.Empty);
    }

    [Test]
    public async Task FindGradesAsync_EmptyTable_ReturnsEmpty()
    {
        _context.Grades.RemoveRange(_context.Grades);
        await _context.SaveChangesAsync();

        var grades = await _repository.FindGradesAsync();

        Assert.That(grades, Is.Empty);
    }
}
