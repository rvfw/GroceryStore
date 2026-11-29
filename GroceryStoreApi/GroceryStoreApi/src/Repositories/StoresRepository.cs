using Ardalis.Result;
using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GroceryStoreApi.Repositories;

public class StoresRepository(ApplicationDbContext context, IHttpContextAccessor? httpContextAccessor = null) : IStoresRepository
{
    public async Task<Result<IEnumerable<Store>>> GetAllAsync()
    {
        var query = context.Stores.AsQueryable();
        if (int.TryParse(httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            query = query.Where(store => store.OwnerId == userId ||
                context.StoreMembers.Any(member => member.StoreId == store.Id && member.UserId == userId));

        var stores = await query
            .OrderBy(s => s.Id)
            .ToListAsync();
        return Result<IEnumerable<Store>>.Success(stores);
    }

    public async Task<Result<Store>> GetByIdAsync(int id)
    {
        var store = await context.Stores
            .FirstOrDefaultAsync(s => s.Id == id);
        return store == null
            ? Result<Store>.NotFound("Store was not found.")
            : Result<Store>.Success(store);
    }

    public async Task<Result<Store>> CreateAsync(Store store)
    {
        var inn = store.Inn.Trim();
        var innExists = await context.Stores.AnyAsync(s => s.Inn == inn);
        if (innExists)
            return Result<Store>.Conflict("Store with this INN already exists.");

        store.Inn = inn;
        context.Stores.Add(store);
        await context.SaveChangesAsync();
        return Result<Store>.Created(store);
    }

    public async Task<Result<Store>> UpdateAsync(int id, Store store)
    {
        var existingStore = await context.Stores.FindAsync(id);
        if (existingStore == null)
            return Result<Store>.NotFound("Store was not found.");

        existingStore.Title = store.Title;
        existingStore.Address = store.Address;
        existingStore.Inn = store.Inn;
        existingStore.Phone = store.Phone;

        await context.SaveChangesAsync();
        return Result<Store>.Success(existingStore);
    }

    public async Task<Result<Group>> AddGroupToStoreAsync(Group group)
    {
        var storeExists = await context.Stores.AnyAsync(s => s.Id == group.StoreId);
        if (!storeExists)
            return Result<Group>.NotFound("Store was not found.");

        var duplicateExists = await context.Groups.AnyAsync(g => g.StoreId == group.StoreId && g.Title == group.Title);
        if (duplicateExists)
            return Result<Group>.Conflict("Group with this title already exists in this store.");

        context.Groups.Add(group);
        await context.SaveChangesAsync();
        return Result<Group>.Created(group);
    }

    public async Task<Result<IEnumerable<Group>>> GetGroupsByStoreIdAsync(int storeId)
    {
        var groups = await context.Groups.Where(g => g.StoreId == storeId).ToListAsync();
        return Result<IEnumerable<Group>>.Success(groups);
    }

    public async Task<Result<StockItem>> CreateStockItemAsync(StockItem stockItem)
    {
        var storeExists = await context.Stores.AnyAsync(s => s.Id == stockItem.StoreId);
        if (!storeExists)
            return Result<StockItem>.NotFound("Store was not found.");

        var productExists = await context.Products.AnyAsync(p => p.Id == stockItem.ProductId);
        if (!productExists)
            return Result<StockItem>.NotFound("Product was not found.");

        var exists = await context.StockItems
            .AnyAsync(si => si.StoreId == stockItem.StoreId && si.ProductId == stockItem.ProductId && si.GroupId == stockItem.GroupId);
        if (exists)
            return Result<StockItem>.Conflict("Stock item already exists for this store and product.");

        context.StockItems.Add(stockItem);
        var product = await context.Products.FirstAsync(p => p.Id == stockItem.ProductId);
        context.StockBatches.Add(new StockBatch
        {
            StoreId = stockItem.StoreId,
            ProductId = stockItem.ProductId,
            GroupId = stockItem.GroupId,
            ReceivedDate = DateOnly.FromDateTime(DateTime.UtcNow),
            ExpiresOn = product.ShelfLifeDays.HasValue
                ? DateOnly.FromDateTime(DateTime.UtcNow).AddDays(product.ShelfLifeDays.Value)
                : null,
            Quantity = stockItem.Count,
            UnitCost = stockItem.Cost
        });
        await context.SaveChangesAsync();

        var created = await context.StockItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Product)
                .ThenInclude(p => p.Producer)
            .Include(si => si.Group)
            .FirstAsync(si => si.Id == stockItem.Id);
        return Result<StockItem>.Created(created);
    }

    public async Task<Result<IEnumerable<StockItem>>> GetStockItemsAsync(int storeId)
    {
        var items = await context.StockItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Product)
                .ThenInclude(p => p.Producer)
            .Include(si => si.Group)
            .Where(si => si.StoreId == storeId)
            .ToListAsync();

        await ApplyActiveBatchValuesAsync(items, DateOnly.FromDateTime(DateTime.UtcNow));
        return Result<IEnumerable<StockItem>>.Success(items);
    }

    public async Task<Result<StockItem>> GetStockItemByIdAsync(int storeId, int productId)
    {
        var item = await context.StockItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Product)
                .ThenInclude(p => p.Producer)
            .Include(si => si.Group)
            .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId);

        if (item != null)
            await ApplyActiveBatchValuesAsync([item], DateOnly.FromDateTime(DateTime.UtcNow));

        return item == null
            ? Result<StockItem>.NotFound("Stock item was not found.")
            : Result<StockItem>.Success(item);
    }

    public async Task<Result<StockItem>> UpdateStockItemAsync(int storeId, int productId, StockItem stockItem)
    {
        var existingItem = await context.StockItems
            .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId);

        if (existingItem == null)
            return Result<StockItem>.NotFound("Stock item was not found.");

        var previousGroupId = existingItem.GroupId;
        existingItem.Cost = stockItem.Cost;
        existingItem.GroupId = stockItem.GroupId;

        var batches = await context.StockBatches
            .Where(sb => sb.StoreId == storeId && sb.ProductId == productId && sb.GroupId == previousGroupId)
            .ToListAsync();

        foreach (var batch in batches)
        {
            batch.UnitCost = stockItem.Cost;
            batch.GroupId = stockItem.GroupId;
        }

        await context.SaveChangesAsync();
        return Result<StockItem>.Success(existingItem);
    }

    private async Task ApplyActiveBatchValuesAsync(IEnumerable<StockItem> items, DateOnly asOf)
    {
        var itemsList = items.ToList();
        if (itemsList.Count == 0)
            return;

        var aggregated = await context.StockBatches
            .Where(sb => sb.Quantity > 0 && (sb.ExpiresOn == null || sb.ExpiresOn > asOf))
            .GroupBy(sb => new { sb.StoreId, sb.ProductId, sb.GroupId })
            .Select(group => new
            {
                group.Key.StoreId,
                group.Key.ProductId,
                group.Key.GroupId,
                Quantity = group.Sum(x => x.Quantity),
                Cost = group.Sum(x => x.Quantity * x.UnitCost) / group.Sum(x => x.Quantity)
            })
            .ToListAsync();

        foreach (var item in itemsList)
        {
            var match = aggregated.FirstOrDefault(x =>
                x.StoreId == item.StoreId &&
                x.ProductId == item.ProductId &&
                x.GroupId == item.GroupId);

            if (match == null)
            {
                item.Count = 0;
                item.Cost = 0m;
                continue;
            }

            item.Count = match.Quantity;
            item.Cost = decimal.Round(match.Cost, 2, MidpointRounding.AwayFromZero);
        }
    }
}
