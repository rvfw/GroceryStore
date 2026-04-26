using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController(IProductsService productsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
        [FromQuery] int? categoryId = null,
        [FromQuery] int? producerId = null,
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var products = await productsService.FindProductsAsync(categoryId, producerId, query, limit);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await productsService.GetByIdAsync(id);
        if (product == null)
            return NotFound();
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
    {
        var product = await productsService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPost("categories")]
    public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var category = await productsService.CreateCategoryAsync(request);
        return CreatedAtAction(nameof(FindCategories), new { id = category.Id }, category);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> FindCategories(
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var categories = await productsService.FindCategoriesAsync(query, limit);
        return Ok(categories);
    }

    [HttpPost("producers")]
    public async Task<ActionResult<ProducerDto>> CreateProducer([FromBody] CreateProducerRequest request)
    {
        var producer = await productsService.CreateProducerAsync(request);
        return CreatedAtAction(nameof(FindProducers), new { id = producer.Id }, producer);
    }

    [HttpGet("producers")]
    public async Task<ActionResult<IEnumerable<ProducerDto>>> FindProducers(
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var producers = await productsService.FindProducersAsync(query, limit);
        return Ok(producers);
    }

    [HttpPost("grades")]
    public async Task<ActionResult<GradeDto>> CreateGrade([FromBody] CreateGradeRequest request)
    {
        var grade = await productsService.CreateGradeAsync(request);
        return CreatedAtAction(nameof(FindGrades), new { id = grade.Id }, grade);
    }

    [HttpGet("grades")]
    public async Task<ActionResult<IEnumerable<GradeDto>>> FindGrades(
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var grades = await productsService.FindGradesAsync(query, limit);
        return Ok(grades);
    }
}