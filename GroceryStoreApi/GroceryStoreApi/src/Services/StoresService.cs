using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Utils;
using System.Security.Claims;

namespace GroceryStoreApi.Services;

public class StoresService(IStoresRepository repository, IHttpContextAccessor? httpContextAccessor = null) : IStoresService
{
    public async Task<Result<IEnumerable<StoreDto>>> GetAllAsync()
    {
        var result = await repository.GetAllAsync();
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<Store>, IEnumerable<StoreDto>>();

        return Result<IEnumerable<StoreDto>>.Success(result.Value.Select(s => new StoreDto(s)));
    }

    public async Task<Result<StoreDto>> CreateAsync(CreateStoreRequest request)
    {
        var store = new Store
        {
            Title = request.Title,
            Address = request.Address,
            Inn = request.Inn,
            Phone = request.Phone,
            WarehouseVolumeMl = request.WarehouseVolumeMl
        };

        if (int.TryParse(httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
            store.OwnerId = ownerId;

        var result = await repository.CreateAsync(store);
        return result.Status == ResultStatus.Created
            ? Result<StoreDto>.Created(new StoreDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<Store, StoreDto>();
    }

    public async Task<Result<StoreDto>> GetByIdAsync(int id)
    {
        var result = await repository.GetByIdAsync(id);
        return result.IsSuccess
            ? Result<StoreDto>.Success(new StoreDto(result.Value))
            : result.MapFailure<Store, StoreDto>();
    }

    public async Task<Result<StoreDto>> UpdateAsync(int id, UpdateStoreRequest request)
    {
        var existingStoreResult = await repository.GetByIdAsync(id);
        if (!existingStoreResult.IsSuccess)
            return existingStoreResult.MapFailure<Store, StoreDto>();

        var existingStore = existingStoreResult.Value;

        var store = new Store
        {
            Title = request.Title ?? existingStore.Title,
            Address = request.Address ?? existingStore.Address,
            Inn = request.Inn ?? existingStore.Inn,
            Phone = request.Phone ?? existingStore.Phone,
            WarehouseVolumeMl = request.WarehouseVolumeMl ?? existingStore.WarehouseVolumeMl
        };

        var result = await repository.UpdateAsync(id, store);
        return result.IsSuccess
            ? Result<StoreDto>.Success(new StoreDto(result.Value))
            : result.MapFailure<Store, StoreDto>();
    }

    public async Task<Result<GroupDto>> AddGroupAsync(int storeId, CreateGroupRequest request)
    {
        var group = new Group(storeId, request.Title);
        var result = await repository.AddGroupToStoreAsync(group);
        return result.Status == ResultStatus.Created
            ? Result<GroupDto>.Created(new GroupDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<Group, GroupDto>();
    }

    public async Task<Result<IEnumerable<GroupDto>>> GetGroupsAsync(int storeId)
    {
        var result = await repository.GetGroupsByStoreIdAsync(storeId);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<Group>, IEnumerable<GroupDto>>();

        return Result<IEnumerable<GroupDto>>.Success(result.Value.Select(g => new GroupDto(g)));
    }

    public async Task<Result<StockItemDto>> CreateStockItemAsync(int storeId, CreateStockItemRequest request)
    {
        var stockItem = new StockItem(storeId, request.ProductId, request.Cost, request.Count, request.GroupId);
        var result = await repository.CreateStockItemAsync(stockItem);
        return result.Status == ResultStatus.Created
            ? Result<StockItemDto>.Created(new StockItemDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<StockItem, StockItemDto>();
    }

    public async Task<Result<IEnumerable<StockItemDto>>> GetStockItemsAsync(int storeId)
    {
        var result = await repository.GetStockItemsAsync(storeId);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<StockItem>, IEnumerable<StockItemDto>>();

        return Result<IEnumerable<StockItemDto>>.Success(result.Value.Select(si => new StockItemDto(si)));
    }

    public async Task<Result<StockItemDto>> GetStockItemAsync(int storeId, int productId)
    {
        var result = await repository.GetStockItemByIdAsync(storeId, productId);
        return result.IsSuccess
            ? Result<StockItemDto>.Success(new StockItemDto(result.Value))
            : result.MapFailure<StockItem, StockItemDto>();
    }

    public async Task<Result<StockItemDto>> UpdateStockItemAsync(int storeId, int productId, UpdateStockItemDto dto)
    {
        var existingItemResult = await repository.GetStockItemByIdAsync(storeId, productId);
        if (!existingItemResult.IsSuccess)
            return existingItemResult.MapFailure<StockItem, StockItemDto>();

        var existingItem = existingItemResult.Value;

        var stockItem = new StockItem
        {
            Cost = dto.Cost ?? existingItem.Cost,
            GroupId = dto.GroupId ?? existingItem.GroupId
        };

        var result = await repository.UpdateStockItemAsync(storeId, productId, stockItem);
        return result.IsSuccess
            ? Result<StockItemDto>.Success(new StockItemDto(result.Value))
            : result.MapFailure<StockItem, StockItemDto>();
    }
}
