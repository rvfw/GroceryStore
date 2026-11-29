using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Authorization;
using GroceryStoreApi.Services;
using GroceryStoreApi.Utils;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Microsoft.AspNetCore.Authorization.Authorize]
[Route("api/v2/stores/{storeId:int}")]
public class OperationsController(IOperationsService operationsService) : ControllerBase
{
    [HttpPost("daily/sales")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<DailySaleDto>> CreateSale(int storeId, [FromBody] CreateDailySaleRequest request)
    {
        var result = await operationsService.CreateSaleAsync(storeId, request);
        if (result.IsSuccess)
            return Created(nameof(GetStatistics), result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("daily/loss")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<DailyLossDto>> CreateLoss(int storeId, [FromBody] CreateDailyLossRequest request)
    {
        var result = await operationsService.CreateLossAsync(storeId, request);
        if (result.IsSuccess)
            return Created(nameof(GetStatistics), result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("daily/receipts")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<DailyReceiptDto>> CreateReceipt(int storeId,
        [FromBody] CreateDailyReceiptRequest request)
    {
        var result = await operationsService.CreateReceiptAsync(storeId, request);
        if (result.IsSuccess)
            return Created(nameof(GetStatistics), result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("statistics")]
    [StoreAccess(StorePermission.View)]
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

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }
    
    [HttpGet("statistics/top-products")]
    [StoreAccess(StorePermission.View)]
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

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("automatic-orders")]
    [StoreAccess(StorePermission.View)]
    public async Task<ActionResult<IEnumerable<AutomaticOrderDto>>> GetAutomaticOrders(
        int storeId,
        [FromQuery(Name = "as_of")] DateOnly? asOf = null,
        [FromQuery(Name = "analysis_days")] int analysisDays = 30,
        [FromQuery(Name = "coverage_days")] int coverageDays = 7)
    {
        var result = await operationsService.GetAutomaticOrdersAsync(storeId, asOf, analysisDays, coverageDays);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("daily/expired-losses")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<IEnumerable<DailyLossDto>>> WriteOffExpiredStock(
        int storeId,
        [FromQuery(Name = "as_of")] DateOnly? asOf = null)
    {
        var result = await operationsService.WriteOffExpiredStockAsync(storeId, asOf);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }
}
