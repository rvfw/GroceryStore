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
public class StoresController(IStoresService storesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StoreDto>>> GetAll()
    {
        var result = await storesService.GetAllAsync();
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost]
    public async Task<ActionResult<StoreDto>> Create([FromBody] CreateStoreRequest request)
    {
        var result = await storesService.CreateAsync(request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("{id:int}")]
    [StoreAccess(StorePermission.View)]
    public async Task<ActionResult<StoreDto>> GetById(int id)
    {
        var result = await storesService.GetByIdAsync(id);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPatch("{id:int}")]
    [StoreAccess(StorePermission.Configure)]
    public async Task<ActionResult<StoreDto>> Update(int id, [FromBody] UpdateStoreRequest request)
    {
        var result = await storesService.UpdateAsync(id, request);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("{id:int}/groups")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<GroupDto>> AddGroup(int id, [FromBody] CreateGroupRequest request)
    {
        var result = await storesService.AddGroupAsync(id, request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(GetGroups), new { id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("{id:int}/groups")]
    [StoreAccess(StorePermission.View)]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetGroups(int id)
    {
        var result = await storesService.GetGroupsAsync(id);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPost("{id:int}/inventory")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<StockItemDto>> CreateStockItem(int id, [FromBody] CreateStockItemRequest request)
    {
        var result = await storesService.CreateStockItemAsync(id, request);
        if (result.Status == ResultStatus.Created)
            return CreatedAtAction(nameof(GetStockItem), new { storeId = id, productId = result.Value.Product.Id }, result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("{id:int}/inventory")]
    [StoreAccess(StorePermission.View)]
    public async Task<ActionResult<IEnumerable<StockItemDto>>> GetStockItems(int id)
    {
        var result = await storesService.GetStockItemsAsync(id);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpGet("{storeId:int}/inventory/{productId:int}")]
    [StoreAccess(StorePermission.View)]
    public async Task<ActionResult<StockItemDto>> GetStockItem(int storeId, int productId)
    {
        var result = await storesService.GetStockItemAsync(storeId, productId);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }

    [HttpPatch("{storeId:int}/inventory/{productId:int}")]
    [StoreAccess(StorePermission.Manage)]
    public async Task<ActionResult<StockItemDto>> UpdateStockItem(int storeId, int productId, [FromBody] UpdateStockItemDto dto)
    {
        var result = await storesService.UpdateStockItemAsync(storeId, productId, dto);
        if (result.IsSuccess)
            return Ok(result.Value);

        return StatusCode(result.Status.ToHttpStatusCode(), result.ToErrorResponse());
    }
}
