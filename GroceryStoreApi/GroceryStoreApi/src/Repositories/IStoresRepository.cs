using Ardalis.Result;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.Repositories;

public interface IStoresRepository
{
    Task<Result<IEnumerable<Store>>> GetAllAsync();
    Task<Result<Store>> GetByIdAsync(int id);
    Task<Result<Store>> CreateAsync(Store store);
    Task<Result<Store>> UpdateAsync(int id, Store store);
    
    Task<Result<Group>> AddGroupToStoreAsync(Group group);
    Task<Result<IEnumerable<Group>>> GetGroupsByStoreIdAsync(int storeId);
    
    Task<Result<StockItem>> CreateStockItemAsync(StockItem stockItem);
    Task<Result<IEnumerable<StockItem>>> GetStockItemsAsync(int storeId);
    Task<Result<StockItem>> GetStockItemByIdAsync(int storeId, int productId);
    Task<Result<StockItem>> UpdateStockItemAsync(int storeId, int productId, StockItem stockItem);
}
