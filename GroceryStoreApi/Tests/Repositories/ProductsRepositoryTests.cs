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
        var category = new Category { Id = 1, Title = "Молоко" };
        var producer = new Producer { Id = 1, Title = "Молочный завод" };
        var grade = new Grade { Id = 1, Title = "Высший сорт" };

        _context.Categories.Add(category);
        _context.Producers.Add(producer);
        _context.Grades.Add(grade);

        _context.Products.Add(new Product
        {
            Id = 1,
            Title = "Молоко",
            CategoryId = 1,
            ProducerId = 1,
            GradeId = 1,
            WeightG = 1000
        });

        _context.Products.Add(new Product
        {
            Id = 2,
            Title = "Кефир",
            CategoryId = 1,
            ProducerId = 1,
            GradeId = 1
        });

        _context.SaveChanges();
    }

    [Test]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        var products = await _repository.GetAllAsync();

        Assert.That(products.Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task GetAllAsync_WithCategoryId_ReturnsFilteredProducts()
    {
        var products = await _repository.GetAllAsync(categoryId: 1);

        Assert.That(products.Count(), Is.EqualTo(2));
        Assert.That(products.All(p => p.CategoryId == 1), Is.True);
    }

    [Test]
    public async Task GetAllAsync_WithProducerId_ReturnsFilteredProducts()
    {
        var products = await _repository.GetAllAsync(producerId: 1);

        Assert.That(products.Count(), Is.EqualTo(2));
        Assert.That(products.All(p => p.ProducerId == 1), Is.True);
    }

    [Test]
    public async Task GetByIdAsync_ExistingId_ReturnsProduct()
    {
        var product = await _repository.GetByIdAsync(1);

        Assert.That(product, Is.Not.Null);
        Assert.That(product!.Title, Is.EqualTo("Молоко"));
    }

    [Test]
    public async Task GetByIdAsync_NotExistingId_ReturnsNull()
    {
        var product = await _repository.GetByIdAsync(999);

        Assert.That(product, Is.Null);
    }

    [Test]
    public async Task CreateAsync_ValidProduct_CreatesProduct()
    {
        var newProduct = new Product
        {
            Title = "Сыр",
            CategoryId = 1,
            ProducerId = 1,
            GradeId = 1
        };

        var created = await _repository.CreateAsync(newProduct);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Сыр"));
    }

    [Test]
    public async Task GetAllCategoriesAsync_ReturnsAllCategories()
    {
        var categories = await _repository.GetAllCategoriesAsync();

        Assert.That(categories.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task CreateCategoryAsync_ValidCategory_CreatesCategory()
    {
        var newCategory = new Category { Title = "Кисломолочные" };

        var created = await _repository.CreateCategoryAsync(newCategory);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Кисломолочные"));
    }

    [Test]
    public async Task GetAllProducersAsync_ReturnsAllProducers()
    {
        var producers = await _repository.GetAllProducersAsync();

        Assert.That(producers.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task CreateProducerAsync_ValidProducer_CreatesProducer()
    {
        var newProducer = new Producer { Title = "Новый производитель" };

        var created = await _repository.CreateProducerAsync(newProducer);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Новый производитель"));
    }

    [Test]
    public async Task GetAllGradesAsync_ReturnsAllGrades()
    {
        var grades = await _repository.GetAllGradesAsync();

        Assert.That(grades.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task CreateGradeAsync_ValidGrade_CreatesGrade()
    {
        var newGrade = new Grade { Title = "Первый сорт" };

        var created = await _repository.CreateGradeAsync(newGrade);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Первый сорт"));
    }

    [Test]
    public async Task GetAllAsync_EmptyTable_ReturnsEmptyList()
    {
        _context.Products.RemoveRange(_context.Products);
        await _context.SaveChangesAsync();

        var products = await _repository.GetAllAsync();

        Assert.That(products, Is.Empty);
    }

    [Test]
    public async Task GetAllAsync_WithBothFilters_ReturnsFilteredProducts()
    {
        var products = await _repository.GetAllAsync(categoryId: 1, producerId: 1);

        Assert.That(products.Count(), Is.EqualTo(2));
        Assert.That(products.All(p => p.CategoryId == 1 && p.ProducerId == 1), Is.True);
    }

    [Test]
    public async Task GetAllAsync_NonExistentCategoryId_ReturnsEmpty()
    {
        var products = await _repository.GetAllAsync(categoryId: 999);

        Assert.That(products, Is.Empty);
    }

    [Test]
    public async Task CreateAsync_WithGradeId_CreatesProduct()
    {
        var newProduct = new Product
        {
            Title = "Сыр с сортом",
            CategoryId = 1,
            ProducerId = 1,
            GradeId = 1
        };

        var created = await _repository.CreateAsync(newProduct);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Сыр с сортом"));
        Assert.That(created.GradeId, Is.EqualTo(1));
    }

    [Test]
    public async Task CreateAsync_WithoutGradeId_CreatesProduct()
    {
        var newProduct = new Product
        {
            Title = "Хлеб без сорта",
            CategoryId = 1,
            ProducerId = 1,
            GradeId = null
        };

        var created = await _repository.CreateAsync(newProduct);

        Assert.That(created.Id, Is.GreaterThan(0));
        Assert.That(created.Title, Is.EqualTo("Хлеб без сорта"));
        Assert.That(created.GradeId, Is.Null);
    }

    [Test]
    public async Task GetByIdAsync_IncludesCategoryAndProducer()
    {
        var product = await _repository.GetByIdAsync(1);

        Assert.That(product, Is.Not.Null);
        Assert.That(product!.Category, Is.Not.Null);
        Assert.That(product.Category.Title, Is.EqualTo("Молоко"));
        Assert.That(product.Producer, Is.Not.Null);
        Assert.That(product.Producer.Title, Is.EqualTo("Молочный завод"));
    }

    [Test]
    public async Task GetByIdAsync_IncludesGrade_WhenPresent()
    {
        var product = await _repository.GetByIdAsync(1);

        Assert.That(product, Is.Not.Null);
        Assert.That(product!.Grade, Is.Not.Null);
        Assert.That(product.Grade.Title, Is.EqualTo("Высший сорт"));
    }

    [Test]
    public async Task GetAllCategoriesAsync_EmptyTable_ReturnsEmptyList()
    {
        _context.Products.RemoveRange(_context.Products);
        await _context.SaveChangesAsync();
        _context.Categories.RemoveRange(_context.Categories);
        await _context.SaveChangesAsync();

        var categories = await _repository.GetAllCategoriesAsync();

        Assert.That(categories, Is.Empty);
    }

    [Test]
    public async Task GetAllProducersAsync_EmptyTable_ReturnsEmptyList()
    {
        _context.Products.RemoveRange(_context.Products);
        await _context.SaveChangesAsync();
        _context.Producers.RemoveRange(_context.Producers);
        await _context.SaveChangesAsync();

        var producers = await _repository.GetAllProducersAsync();

        Assert.That(producers, Is.Empty);
    }

    [Test]
    public async Task GetAllGradesAsync_EmptyTable_ReturnsEmptyList()
    {
        _context.Grades.RemoveRange(_context.Grades);
        await _context.SaveChangesAsync();

        var grades = await _repository.GetAllGradesAsync();

        Assert.That(grades, Is.Empty);
    }
}
