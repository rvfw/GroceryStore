using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IStoresService
{
    Task<IEnumerable<StoreDto>> GetAllAsync();
    Task<StoreDto> CreateAsync(CreateStoreRequest request);
    Task<StoreDto?> GetByIdAsync(int id);
    Task<StoreDto?> UpdateAsync(int id, UpdateStoreRequest request);
    
    Task<GroupDto> AddGroupAsync(int storeId, CreateGroupRequest request);
    Task<IEnumerable<GroupDto>> GetGroupsAsync(int storeId);
    
    Task<StockItemDto> CreateStockItemAsync(int storeId, CreateStockItemRequest request);
    Task<IEnumerable<StockItemDto>> GetStockItemsAsync(int storeId);
    Task<StockItemDto?> GetStockItemAsync(int storeId, int productId);
    Task<StockItemDto?> UpdateStockItemAsync(int storeId, int productId, UpdateStockItemDto dto);
}
