using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IStoresService
{
    Task<StoreDto> CreateAsync(CreateStoreDto dto);
    Task<StoreDto?> GetByIdAsync(int id);
    Task<StoreDto?> UpdateAsync(int id, UpdateStoreDto dto);
    
    Task<GroupDto> AddGroupAsync(int storeId, CreateGroupDto dto);
    Task<IEnumerable<GroupDto>> GetGroupsAsync(int storeId);
    
    Task<StockItemDto> CreateStockItemAsync(int storeId, CreateStockItemDto dto);
    Task<IEnumerable<StockItemDto>> GetStockItemsAsync(int storeId);
    Task<StockItemDto?> GetStockItemAsync(int storeId, int productId);
    Task<StockItemDto?> UpdateStockItemAsync(int storeId, int productId, UpdateStockItemDto dto);
}
