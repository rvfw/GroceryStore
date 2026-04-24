using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class StoresController(IStoresService storesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StoreDto>>> GetAll()
    {
        var stores = await storesService.GetAllAsync();
        return Ok(stores);
    }

    [HttpPost]
    public async Task<ActionResult<StoreDto>> Create([FromBody] CreateStoreRequest request)
    {
        var store = await storesService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = store.Id }, store);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StoreDto>> GetById(int id)
    {
        var store = await storesService.GetByIdAsync(id);
        if (store == null)
            return NotFound();
        return Ok(store);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<StoreDto>> Update(int id, [FromBody] UpdateStoreRequest request)
    {
        var store = await storesService.UpdateAsync(id, request);
        if (store == null)
            return NotFound();
        return Ok(store);
    }

    [HttpPost("{id:int}/groups")]
    public async Task<ActionResult<GroupDto>> AddGroup(int id, [FromBody] CreateGroupRequest request)
    {
        var group = await storesService.AddGroupAsync(id, request);
        return CreatedAtAction(nameof(GetGroups), new { id }, group);
    }

    [HttpGet("{id:int}/groups")]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetGroups(int id)
    {
        var groups = await storesService.GetGroupsAsync(id);
        return Ok(groups);
    }

    [HttpPost("{id:int}/inventory")]
    public async Task<ActionResult<StockItemDto>> CreateStockItem(int id, [FromBody] CreateStockItemRequest request)
    {
        var item = await storesService.CreateStockItemAsync(id, request);
        return CreatedAtAction(nameof(GetStockItem), new { storeId = id, productId = item.Product.Id }, item);
    }

    [HttpGet("{id:int}/inventory")]
    public async Task<ActionResult<IEnumerable<StockItemDto>>> GetStockItems(int id)
    {
        var items = await storesService.GetStockItemsAsync(id);
        return Ok(items);
    }

    [HttpGet("{storeId:int}/inventory/{productId:int}")]
    public async Task<ActionResult<StockItemDto>> GetStockItem(int storeId, int productId)
    {
        var item = await storesService.GetStockItemAsync(storeId, productId);
        if (item == null)
            return NotFound();
        return Ok(item);
    }

    [HttpPatch("{storeId:int}/inventory/{productId:int}")]
    public async Task<ActionResult<StockItemDto>> UpdateStockItem(int storeId, int productId, [FromBody] UpdateStockItemDto dto)
    {
        var item = await storesService.UpdateStockItemAsync(storeId, productId, dto);
        if (item == null)
            return NotFound();
        return Ok(item);
    }
}
