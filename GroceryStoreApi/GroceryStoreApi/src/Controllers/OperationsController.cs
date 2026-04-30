using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using GroceryStoreApi.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Route("api/v1/stores/{storeId:int}")]
public class OperationsController(IOperationsService operationsService) : ControllerBase
{
    [HttpPost("daily/sales")]
    public async Task<ActionResult<DailySaleDto>> CreateSale(int storeId, [FromBody] CreateDailySaleRequest request)
    {
        var result = await operationsService.CreateSaleAsync(storeId, request);
        if (result.IsSuccess)
            return Created(nameof(GetStatistics), result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), new { errors = result.Errors });
    }

    [HttpPost("daily/loss")]
    public async Task<ActionResult<DailyLossDto>> CreateLoss(int storeId, [FromBody] CreateDailyLossRequest request)
    {
        var result = await operationsService.CreateLossAsync(storeId, request);
        if (result.IsSuccess)
            return Created(nameof(GetStatistics), result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), new { errors = result.Errors });
    }

    [HttpPost("daily/receipts")]
    public async Task<ActionResult<DailyReceiptDto>> CreateReceipt(int storeId,
        [FromBody] CreateDailyReceiptRequest request)
    {
        var result = await operationsService.CreateReceiptAsync(storeId, request);
        if (result.IsSuccess)
            return Created(nameof(GetStatistics), result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), new { errors = result.Errors });
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<StoreReportDto>> GetStatistics(
        int storeId,
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery(Name = "product_id")] int? productId = null,
        [FromQuery(Name = "group_id")] int? groupId = null,
        [FromQuery(Name = "category_id")] int? categoryId = null,
        [FromQuery(Name = "producer_id")] int? producerId = null)
    {
        var result = await operationsService.GetStatisticsAsync(storeId, from, to, productId, groupId, categoryId,
            producerId);

        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), new { errors = result.Errors });
    }
    
    [HttpGet("statistics/top-products")]
    public async Task<ActionResult<IEnumerable<StockItemStatisticsDto>>> GetTopProducts(
        int storeId,
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery(Name = "group_id")] int? groupId = null,
        [FromQuery(Name = "category_id")] int? categoryId = null,
        [FromQuery(Name = "producer_id")] int? producerId = null,
        [FromQuery(Name = "desc")] bool descending = false,
        [FromQuery] int count = 10)
    {
        var result = await operationsService.GetTopProducts(storeId, descending, count, from, to, groupId, categoryId,
            producerId);

        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), new { errors = result.Errors });
    }
}