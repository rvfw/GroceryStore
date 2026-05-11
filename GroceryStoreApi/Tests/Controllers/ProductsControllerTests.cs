using Ardalis.Result;
using GroceryStoreApi.Controllers;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

[TestFixture]
public class ProductsControllerTests
{
    private Mock<IProductsService> _service = null!;
    private ProductsController _controller = null!;

    [SetUp]
    public void Setup()
    {
        _service = new Mock<IProductsService>();
        _controller = new ProductsController(_service.Object);
    }

    [Test]
    public async Task GetProducts_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.FindProductsAsync(null, null, "", 10))
            .ReturnsAsync(Result<IEnumerable<ProductDto>>.Success(new[]
            {
                new ProductDto(1, "Молоко", 1, "Категория", 1, "Производитель", null, null)
            }));

        var response = await _controller.GetProducts();
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetById_WhenNotFound_Returns404()
    {
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(Result<ProductDto>.NotFound());
        var response = await _controller.GetById(1);
        Assert.That(response.Result, Is.InstanceOf<ObjectResult>());
        Assert.That(((ObjectResult)response.Result!).StatusCode, Is.EqualTo(404));
    }

    [Test]
    public async Task Create_WhenCreated_ReturnsCreatedAtAction()
    {
        var request = new CreateProductRequest("Сыр", 1, 1);
        _service.Setup(s => s.CreateAsync(request))
            .ReturnsAsync(Result<ProductDto>.Created(
                new ProductDto(2, "Сыр", 1, "Категория", 1, "Производитель", null, null), string.Empty));

        var response = await _controller.Create(request);
        Assert.That(response.Result, Is.InstanceOf<CreatedAtActionResult>());
    }

    [Test]
    public async Task GetById_WhenSuccess_ReturnsOkWithPayload()
    {
        var dto = new ProductDto(2, "Сыр", 1, "Категория", 1, "Производитель", null, null);
        _service.Setup(s => s.GetByIdAsync(2)).ReturnsAsync(Result<ProductDto>.Success(dto));

        var response = await _controller.GetById(2);
        var ok = response.Result as OkObjectResult;

        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(dto));
    }

    [Test]
    public async Task GetProducts_WhenServiceConflict_Returns409()
    {
        _service.Setup(s => s.FindProductsAsync(null, null, "", 10))
            .ReturnsAsync(Result<IEnumerable<ProductDto>>.Conflict("conflict"));

        var response = await _controller.GetProducts();
        Assert.That(response.Result, Is.InstanceOf<ObjectResult>());
        Assert.That(((ObjectResult)response.Result!).StatusCode, Is.EqualTo(409));
    }

    [Test]
    public async Task FindCategories_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.FindCategoriesAsync("мол", 5))
            .ReturnsAsync(Result<IEnumerable<CategoryDto>>.Success(new[] { new CategoryDto(1, "Молочные") }));

        var response = await _controller.FindCategories("мол", 5);
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task FindProducers_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.FindProducersAsync("зав", 3))
            .ReturnsAsync(Result<IEnumerable<ProducerDto>>.Success(new[] { new ProducerDto(1, "Завод") }));

        var response = await _controller.FindProducers("зав", 3);
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task FindGrades_WhenSuccess_ReturnsOk()
    {
        _service.Setup(s => s.FindGradesAsync("выс", 3))
            .ReturnsAsync(Result<IEnumerable<GradeDto>>.Success(new[] { new GradeDto(1, "Высший") }));

        var response = await _controller.FindGrades("выс", 3);
        Assert.That(response.Result, Is.InstanceOf<OkObjectResult>());
    }
}
