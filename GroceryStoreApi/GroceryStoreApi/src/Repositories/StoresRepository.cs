using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Repositories;

public class StoresRepository(ApplicationDbContext context) : IStoresRepository
{
    public async Task<IEnumerable<Store>> GetAllAsync()
    {
        return await context.Stores
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<Store?> GetByIdAsync(int id)
    {
        return await context.Stores
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Store> CreateAsync(Store store)
    {
        context.Stores.Add(store);
        await context.SaveChangesAsync();
        return store;
    }

    public async Task<Store?> UpdateAsync(int id, Store store)
    {
        var existingStore = await context.Stores.FindAsync(id);
        if (existingStore == null)
            return null;

        existingStore.Title = store.Title;
        existingStore.Address = store.Address;
        existingStore.Inn = store.Inn;
        existingStore.Phone = store.Phone;

        await context.SaveChangesAsync();
        return existingStore;
    }

    public async Task<Group> AddGroupToStoreAsync(Group group)
    {
        context.Groups.Add(group);
        await context.SaveChangesAsync();
        return group;
    }

    public async Task<IEnumerable<Group>> GetGroupsByStoreIdAsync(int storeId)
    {
        return await context.Groups.Where(g => g.StoreId == storeId).ToListAsync();
    }

    public async Task<StockItem> CreateStockItemAsync(StockItem stockItem)
    {
        context.StockItems.Add(stockItem);
        await context.SaveChangesAsync();

        return await context.StockItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Product)
                .ThenInclude(p => p.Producer)
            .Include(si => si.Group)
            .FirstAsync(si => si.Id == stockItem.Id);
    }

    public async Task<IEnumerable<StockItem>> GetStockItemsAsync(int storeId)
    {
        return await context.StockItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Product)
                .ThenInclude(p => p.Producer)
            .Include(si => si.Group)
            .Where(si => si.StoreId == storeId)
            .ToListAsync();
    }

    public async Task<StockItem?> GetStockItemByIdAsync(int storeId, int productId)
    {
        return await context.StockItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Product)
                .ThenInclude(p => p.Producer)
            .Include(si => si.Group)
            .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId);
    }

    public async Task<StockItem?> UpdateStockItemAsync(int storeId, int productId, StockItem stockItem)
    {
        var existingItem = await context.StockItems
            .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId);

        if (existingItem == null)
            return null;

        existingItem.Cost = stockItem.Cost;
        existingItem.GroupId = stockItem.GroupId;

        await context.SaveChangesAsync();
        return existingItem;
    }
}
