using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;

namespace GroceryStoreApi.Services;

public class StoresService(IStoresRepository repository) : IStoresService
{
    public async Task<IEnumerable<StoreDto>> GetAllAsync()
    {
        var stores = await repository.GetAllAsync();
        return stores.Select(s => new StoreDto(s));
    }

    public async Task<StoreDto> CreateAsync(CreateStoreRequest request)
    {
        var store = new Store
        {
            Title = request.Title,
            Address = request.Address,
            Inn = request.Inn,
            Phone = request.Phone
        };

        var createdStore = await repository.CreateAsync(store);
        return new StoreDto(createdStore);
    }

    public async Task<StoreDto?> GetByIdAsync(int id)
    {
        var store = await repository.GetByIdAsync(id);
        if (store == null)
            return null;

        return new StoreDto(store);
    }

    public async Task<StoreDto?> UpdateAsync(int id, UpdateStoreRequest request)
    {
        var existingStore = await repository.GetByIdAsync(id);
        if (existingStore == null)
            return null;

        var store = new Store
        {
            Title = request.Title ?? existingStore.Title,
            Address = request.Address ?? existingStore.Address,
            Inn = request.Inn ?? existingStore.Inn,
            Phone = request.Phone ?? existingStore.Phone
        };

        var updatedStore = await repository.UpdateAsync(id, store);
        if (updatedStore == null)
            return null;

        return new StoreDto(updatedStore);
    }

    public async Task<GroupDto> AddGroupAsync(int storeId, CreateGroupRequest request)
    {
        var group = new Group(storeId, request.Title);
        var createdGroup = await repository.AddGroupToStoreAsync(group);
        return new GroupDto(createdGroup);
    }

    public async Task<IEnumerable<GroupDto>> GetGroupsAsync(int storeId)
    {
        var groups = await repository.GetGroupsByStoreIdAsync(storeId);
        return groups.Select(g => new GroupDto(g));
    }

    public async Task<StockItemDto> CreateStockItemAsync(int storeId, CreateStockItemRequest request)
    {
        var stockItem = new StockItem(storeId, request.ProductId, request.Cost, request.Count, request.GroupId);
        var createdItem = await repository.CreateStockItemAsync(stockItem);
        return new StockItemDto(createdItem);
    }

    public async Task<IEnumerable<StockItemDto>> GetStockItemsAsync(int storeId)
    {
        var items = await repository.GetStockItemsAsync(storeId);
        return items.Select(si => new StockItemDto(si));
    }

    public async Task<StockItemDto?> GetStockItemAsync(int storeId, int productId)
    {
        var item = await repository.GetStockItemByIdAsync(storeId, productId);
        return item == null ? null : new StockItemDto(item);
    }

    public async Task<StockItemDto?> UpdateStockItemAsync(int storeId, int productId, UpdateStockItemDto dto)
    {
        var existingItem = await repository.GetStockItemByIdAsync(storeId, productId);
        if (existingItem == null)
            return null;

        var stockItem = new StockItem
        {
            Cost = dto.Cost ?? existingItem.Cost,
            GroupId = dto.GroupId ?? existingItem.GroupId
        };

        var updatedItem = await repository.UpdateStockItemAsync(storeId, productId, stockItem);
        return updatedItem == null ? null : new StockItemDto(updatedItem);
    }
}
