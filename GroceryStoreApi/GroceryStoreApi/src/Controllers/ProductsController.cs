using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Authorization;
using GroceryStoreApi.Services;
using GroceryStoreApi.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Microsoft.AspNetCore.Authorization.Authorize]
[Route("api/v2/[controller]")]
public class ProductsController(IProductsService productsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
        [FromQuery] int? categoryId = null,
        [FromQuery] int? producerId = null,
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var result = await productsService.FindProductsAsync(categoryId, producerId, query, limit);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var result = await productsService.GetByIdAsync(id);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost]
    [StoreAccess(StorePermission.Configure, catalog: true)]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
    {
        var result = await productsService.CreateAsync(request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("categories")]
    [StoreAccess(StorePermission.Configure, catalog: true)]
    public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var result = await productsService.CreateCategoryAsync(request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(FindCategories), new { id = result.Value.Id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> FindCategories(
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var result = await productsService.FindCategoriesAsync(query, limit);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("producers")]
    [StoreAccess(StorePermission.Configure, catalog: true)]
    public async Task<ActionResult<ProducerDto>> CreateProducer([FromBody] CreateProducerRequest request)
    {
        var result = await productsService.CreateProducerAsync(request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(FindProducers), new { id = result.Value.Id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("producers")]
    public async Task<ActionResult<IEnumerable<ProducerDto>>> FindProducers(
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var result = await productsService.FindProducersAsync(query, limit);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("grades")]
    [StoreAccess(StorePermission.Configure, catalog: true)]
    public async Task<ActionResult<GradeDto>> CreateGrade([FromBody] CreateGradeRequest request)
    {
        var result = await productsService.CreateGradeAsync(request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(FindGrades), new { id = result.Value.Id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("grades")]
    public async Task<ActionResult<IEnumerable<GradeDto>>> FindGrades(
        [FromQuery] string query = "",
        [FromQuery] int limit = 10)
    {
        var result = await productsService.FindGradesAsync(query, limit);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }
}
