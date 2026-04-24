using GroceryStoreApi.Models;

namespace GroceryStoreApi.Repositories;

public interface IStoresRepository
{
    Task<IEnumerable<Store>> GetAllAsync();
    Task<Store?> GetByIdAsync(int id);
    Task<Store> CreateAsync(Store store);
    Task<Store?> UpdateAsync(int id, Store store);
    
    Task<Group> AddGroupToStoreAsync(Group group);
    Task<IEnumerable<Group>> GetGroupsByStoreIdAsync(int storeId);
    
    Task<StockItem> CreateStockItemAsync(StockItem stockItem);
    Task<IEnumerable<StockItem>> GetStockItemsAsync(int storeId);
    Task<StockItem?> GetStockItemByIdAsync(int storeId, int productId);
    Task<StockItem?> UpdateStockItemAsync(int storeId, int productId, StockItem stockItem);
}
