using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController(IProductsService productsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] int? categoryId = null, [FromQuery] int? producerId = null)
    {
        var products = await productsService.GetAllAsync(categoryId, producerId);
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
        return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, category);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        var categories = await productsService.GetAllCategoriesAsync();
        return Ok(categories);
    }

    [HttpPost("producers")]
    public async Task<ActionResult<ProducerDto>> CreateProducer([FromBody] CreateProducerRequest request)
    {
        var producer = await productsService.CreateProducerAsync(request);
        return CreatedAtAction(nameof(GetProducers), new { id = producer.Id }, producer);
    }

    [HttpGet("producers")]
    public async Task<ActionResult<IEnumerable<ProducerDto>>> GetProducers()
    {
        var producers = await productsService.GetAllProducersAsync();
        return Ok(producers);
    }

    [HttpPost("grades")]
    public async Task<ActionResult<GradeDto>> CreateGrade([FromBody] CreateGradeRequest request)
    {
        var grade = await productsService.CreateGradeAsync(request);
        return CreatedAtAction(nameof(GetGrades), new { id = grade.Id }, grade);
    }

    [HttpGet("grades")]
    public async Task<ActionResult<IEnumerable<GradeDto>>> GetGrades()
    {
        var grades = await productsService.GetAllGradesAsync();
        return Ok(grades);
    }
}