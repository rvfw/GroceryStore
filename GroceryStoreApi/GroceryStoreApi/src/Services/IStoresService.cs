using Ardalis.Result;
using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IStoresService
{
    Task<Result<IEnumerable<StoreDto>>> GetAllAsync();
    Task<Result<StoreDto>> CreateAsync(CreateStoreRequest request);
    Task<Result<StoreDto>> GetByIdAsync(int id);
    Task<Result<StoreDto>> UpdateAsync(int id, UpdateStoreRequest request);
    
    Task<Result<GroupDto>> AddGroupAsync(int storeId, CreateGroupRequest request);
    Task<Result<IEnumerable<GroupDto>>> GetGroupsAsync(int storeId);
    
    Task<Result<StockItemDto>> CreateStockItemAsync(int storeId, CreateStockItemRequest request);
    Task<Result<IEnumerable<StockItemDto>>> GetStockItemsAsync(int storeId);
    Task<Result<StockItemDto>> GetStockItemAsync(int storeId, int productId);
    Task<Result<StockItemDto>> UpdateStockItemAsync(int storeId, int productId, UpdateStockItemDto dto);
}
