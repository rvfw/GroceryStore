using Ardalis.Result;
using GroceryStoreApi.Data;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Utils;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Repositories;

public class OperationsRepository(ApplicationDbContext context) : IOperationsRepository
{
    public async Task<Result<DailySale>> CreateSaleAsync(DailySale sale)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        var expiredResult = await WriteOffExpiredStockInternalAsync(sale.StoreId, sale.Date);
        if (!expiredResult.IsSuccess)
            return expiredResult.MapFailure<IEnumerable<DailyLoss>, DailySale>();

        var stockItemResult = await GetTrackedStockItemAsync(sale.StoreId, sale.ProductId, sale.GroupId);
        if (!stockItemResult.IsSuccess)
            return stockItemResult.MapFailure<StockItem, DailySale>();

        var stockItem = stockItemResult.Value;
        var stockValidation = await EnsureEnoughStockAsync(sale.StoreId, sale.ProductId, stockItem.GroupId, sale.Quantity, sale.Date);
        if (!stockValidation.IsSuccess)
            return stockValidation.MapFailure<DailySale>();

        sale.UnitCost = await ConsumeStockAsync(sale.StoreId, sale.ProductId, stockItem.GroupId, sale.Quantity, sale.Date);
        sale.GroupId = stockItem.GroupId;

        context.DailySales.Add(sale);
        await context.SaveChangesAsync();
        await RebuildStockItemAsync(sale.StoreId, sale.ProductId, sale.GroupId);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        var result = await LoadAnalyticsAsync(context.DailySales).FirstOrDefaultAsync(x => x.Id == sale.Id);
        return result == null
            ? Result<DailySale>.Error("Created analytics could not be reloaded.")
            : Result<DailySale>.Created(result);
    }

    public async Task<Result<DailyLoss>> CreateLossAsync(DailyLoss loss)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        var expiredResult = await WriteOffExpiredStockInternalAsync(loss.StoreId, loss.Date);
        if (!expiredResult.IsSuccess)
            return expiredResult.MapFailure<IEnumerable<DailyLoss>, DailyLoss>();

        var stockItemResult = await GetTrackedStockItemAsync(loss.StoreId, loss.ProductId, loss.GroupId);
        if (!stockItemResult.IsSuccess)
            return stockItemResult.MapFailure<StockItem, DailyLoss>();

        var stockItem = stockItemResult.Value;
        var stockValidation = await EnsureEnoughStockAsync(loss.StoreId, loss.ProductId, stockItem.GroupId, loss.Quantity, loss.Date);
        if (!stockValidation.IsSuccess)
            return stockValidation.MapFailure<DailyLoss>();

        loss.UnitCost = await ConsumeStockAsync(loss.StoreId, loss.ProductId, stockItem.GroupId, loss.Quantity, loss.Date);
        loss.GroupId = stockItem.GroupId;

        context.DailyLosses.Add(loss);
        await context.SaveChangesAsync();
        await RebuildStockItemAsync(loss.StoreId, loss.ProductId, loss.GroupId);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        var result = await LoadAnalyticsAsync(context.DailyLosses).FirstOrDefaultAsync(x => x.Id == loss.Id);
        return result == null
            ? Result<DailyLoss>.Error("Created analytics could not be reloaded.")
            : Result<DailyLoss>.Created(result);
    }

    public async Task<Result<DailyReceipt>> CreateReceiptAsync(DailyReceipt receipt)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        var expiredResult = await WriteOffExpiredStockInternalAsync(receipt.StoreId, receipt.Date);
        if (!expiredResult.IsSuccess)
            return expiredResult.MapFailure<IEnumerable<DailyLoss>, DailyReceipt>();

        var storeExists = await EnsureStoreExistsAsync(receipt.StoreId);
        if (!storeExists.IsSuccess)
            return storeExists.MapFailure<DailyReceipt>();

        var productExists = await EnsureProductExistsAsync(receipt.ProductId);
        if (!productExists.IsSuccess)
            return productExists.MapFailure<DailyReceipt>();

        var product = await context.Products.FirstAsync(p => p.Id == receipt.ProductId);
        DateOnly? expirationDate = product.ShelfLifeDays.HasValue
            ? receipt.Date.AddDays(product.ShelfLifeDays.Value)
            : null;

        var stockBatch = new StockBatch
        {
            StoreId = receipt.StoreId,
            ProductId = receipt.ProductId,
            GroupId = receipt.GroupId,
            ReceivedDate = receipt.Date,
            ExpiresOn = expirationDate,
            Quantity = receipt.Quantity,
            UnitCost = decimal.Round(receipt.Cost / receipt.Quantity, 2, MidpointRounding.AwayFromZero)
        };

        context.StockBatches.Add(stockBatch);
        receipt.GroupId = stockBatch.GroupId;
        context.DailyReceipts.Add(receipt);
        await context.SaveChangesAsync();
        await RebuildStockItemAsync(receipt.StoreId, receipt.ProductId, receipt.GroupId);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        var result = await LoadAnalyticsAsync(context.DailyReceipts).FirstOrDefaultAsync(x => x.Id == receipt.Id);
        return result == null
            ? Result<DailyReceipt>.Error("Created analytics could not be reloaded.")
            : Result<DailyReceipt>.Created(result);
    }

    public async Task<Result<StoreReportDto>> GetStatisticsAsync(int storeId, DateOnly from, DateOnly to,
        StatisticsFilters filters)
    {
        var storeExists = await EnsureStoreExistsAsync(storeId);
        if (!storeExists.IsSuccess)
            return storeExists.MapFailure<StoreReportDto>();

        var sales = await ApplyFilters(
            LoadAnalyticsAsync(context.DailySales)
                .Where(x => x.StoreId == storeId && x.Date >= from && x.Date <= to), filters).ToListAsync();

        var losses = await ApplyFilters(
            LoadAnalyticsAsync(context.DailyLosses)
                .Where(x => x.StoreId == storeId && x.Date >= from && x.Date <= to), filters).ToListAsync();

        var receipts = await ApplyFilters(
            LoadAnalyticsAsync(context.DailyReceipts)
                .Where(x => x.StoreId == storeId && x.Date >= from && x.Date <= to), filters).ToListAsync();

        var stockItems = await ApplyFilters(
            LoadAnalyticsAsync(context.StockBatches)
                .Where(x => x.StoreId == storeId && (x.ExpiresOn == null || x.ExpiresOn > to)), filters).ToListAsync();

        var salesRevenue = sales.Sum(x => (decimal?)(x.Quantity * x.UnitPrice)) ?? 0m;
        var salesCost = sales.Sum(x => (decimal?)(x.Quantity * x.UnitCost)) ?? 0m;

        var statistics = new StoreStatisticsDto
        {
            SoldQuantity = sales.Sum(x => (int?)x.Quantity) ?? 0,
            SalesRevenue = salesRevenue,
            SalesCost = salesCost,
            SalesProfit = salesRevenue - salesCost,
            LostQuantity = losses.Sum(x => (int?)x.Quantity) ?? 0,
            LossCost = losses.Sum(x => (decimal?)(x.Quantity * x.UnitCost)) ?? 0m,
            ReceiptQuantity = receipts.Sum(x => (int?)x.Quantity) ?? 0,
            ReceiptsCost = receipts.Sum(x => (decimal?)x.Cost) ?? 0m,
        };

        return Result<StoreReportDto>.Success(new StoreReportDto
        {
            StoreId = storeId,
            From = from,
            To = to,
            ProductId = filters.productId,
            GroupId = filters.groupId,
            CategoryId = filters.categoryId,
            ProducerId = filters.producerId,
            CurrentStockQuantity = stockItems.Sum(x => (int?)x.Quantity) ?? 0,
            CurrentStockCost = stockItems.Sum(x => (decimal?)(x.Quantity * x.UnitCost)) ?? 0m,
            Statistics = statistics,
            Sales = sales.Select(x => new DailySaleDto(x)).ToList(),
            Losses = losses.Select(x => new DailyLossDto(x)).ToList(),
            Receipts = receipts.Select(x => new DailyReceiptDto(x)).ToList(),
        });
    }

    public async Task<Result<IEnumerable<StockItemStatisticsDto>>> GetTopProducts(int storeId,
        StatisticsFilters filters, DateOnly from,
        DateOnly to, bool descending = false, int count = 10)
    {
        var storeExists = await EnsureStoreExistsAsync(storeId);
        if (!storeExists.IsSuccess)
            return storeExists.MapFailure<IEnumerable<StockItemStatisticsDto>>();

        var sales = ApplyFilters(
            LoadAnalyticsAsync(context.DailySales)
                .Where(x => x.StoreId == storeId && x.Date >= from && x.Date <= to), filters);

        var normalizedCount = count >= 0 ? count : 10;

        List<StockItemStatisticsDto> result;
        if (context.Database.IsNpgsql())
        {
            var topProducts = sales.GroupBy(x => new
            {
                x.ProductId,
                x.StoreId,
                x.GroupId,
                GroupTitle = x.Group != null ? x.Group.Title : null,
            }).Select(g => new StockItemStatisticsDto(g.Key.ProductId, g.Key.StoreId, g.Key.GroupId, g.Key.GroupTitle)
            {
                SumCost = g.Sum(ds => ds.UnitCost * ds.Quantity),
                Income = g.Sum(ds => ds.UnitPrice * ds.Quantity),
                Count = g.Sum(ds => ds.Quantity),
            });

            topProducts = descending
                ? topProducts.OrderByDescending(x => x.Income - x.SumCost)
                : topProducts.OrderBy(x => x.Income - x.SumCost);

            result = await topProducts.Take(normalizedCount).ToListAsync();
        }
        else
        {
            var salesItems = await sales.ToListAsync();
            var grouped = salesItems.GroupBy(x => new
                {
                    x.ProductId,
                    x.StoreId,
                    x.GroupId,
                    GroupTitle = x.Group?.Title,
                })
                .Select(g => new StockItemStatisticsDto(g.Key.ProductId, g.Key.StoreId, g.Key.GroupId, g.Key.GroupTitle)
                {
                    SumCost = g.Sum(ds => ds.UnitCost * ds.Quantity),
                    Income = g.Sum(ds => ds.UnitPrice * ds.Quantity),
                    Count = g.Sum(ds => ds.Quantity),
                });

            result = (descending
                    ? grouped.OrderByDescending(x => x.Income - x.SumCost)
                    : grouped.OrderBy(x => x.Income - x.SumCost))
                .Take(normalizedCount)
                .ToList();
        }

        return Result<IEnumerable<StockItemStatisticsDto>>.Success(result);
    }

    public async Task<Result<IEnumerable<AutomaticOrderDto>>> GetAutomaticOrdersAsync(
        int storeId,
        DateOnly asOf,
        int analysisDays,
        int coverageDays)
    {
        if (analysisDays <= 0)
        {
            return Result<IEnumerable<AutomaticOrderDto>>.Invalid(new ValidationError
            {
                Identifier = nameof(analysisDays),
                ErrorMessage = "`analysisDays` must be greater than zero."
            });
        }

        if (coverageDays <= 0)
        {
            return Result<IEnumerable<AutomaticOrderDto>>.Invalid(new ValidationError
            {
                Identifier = nameof(coverageDays),
                ErrorMessage = "`coverageDays` must be greater than zero."
            });
        }

        var store = await context.Stores.FirstOrDefaultAsync(s => s.Id == storeId);
        if (store == null)
            return Result<IEnumerable<AutomaticOrderDto>>.NotFound("Store was not found.");

        var stockBatches = await LoadAnalyticsAsync(context.StockBatches)
            .Where(x => x.StoreId == storeId && (x.ExpiresOn == null || x.ExpiresOn > asOf))
            .ToListAsync();

        var salesFrom = asOf.AddDays(-analysisDays);
        var sales = await LoadAnalyticsAsync(context.DailySales)
            .Where(x => x.StoreId == storeId && x.Date >= salesFrom && x.Date <= asOf)
            .ToListAsync();

        var currentStockByKey = stockBatches
            .GroupBy(x => new { x.ProductId, x.GroupId })
            .ToDictionary(
                g => new StockKey(g.Key.ProductId, g.Key.GroupId),
                g => new StockSummary
                {
                    Quantity = g.Sum(x => x.Quantity),
                    Volume = g.Sum(x => x.Quantity * GetStorageVolume(x.Product))
                });

        var salesByKey = sales
            .GroupBy(x => new { x.ProductId, x.GroupId })
            .ToDictionary(
                g => new StockKey(g.Key.ProductId, g.Key.GroupId),
                g => new SalesSummary
                {
                    Product = g.First().Product,
                    Group = g.First().Group,
                    Quantity = g.Sum(x => x.Quantity)
                });

        var candidates = salesByKey
            .Select(pair =>
            {
                var current = currentStockByKey.TryGetValue(pair.Key, out var summary)
                    ? summary
                    : new StockSummary();
                var product = pair.Value.Product;
                var group = pair.Value.Group;
                var averageDailySales = (decimal)pair.Value.Quantity / analysisDays;
                var targetDays = product.ShelfLifeDays.HasValue
                    ? Math.Min(product.ShelfLifeDays.Value, coverageDays)
                    : coverageDays;
                var targetQuantity = (int)Math.Ceiling(averageDailySales * targetDays);
                var requiredQuantity = Math.Max(0, targetQuantity - current.Quantity);
                var unitVolume = GetStorageVolume(product);
                var score = unitVolume > 0 ? averageDailySales / unitVolume : averageDailySales;

                return new OrderCandidate(pair.Key, product, group, current.Quantity, targetQuantity, requiredQuantity, averageDailySales, unitVolume, score);
            })
            .Where(x => x.RequiredQuantity > 0)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Product.ShelfLifeDays ?? int.MaxValue)
            .ThenByDescending(x => x.AverageDailySales)
            .ToList();

        var availableVolume = store.WarehouseVolumeMl.HasValue
            ? Math.Max(0, store.WarehouseVolumeMl.Value - currentStockByKey.Values.Sum(x => x.Volume))
            : int.MaxValue;

        var result = new List<AutomaticOrderDto>();
        foreach (var candidate in candidates)
        {
            var maxByVolume = availableVolume == int.MaxValue
                ? candidate.RequiredQuantity
                : Math.Min(candidate.RequiredQuantity, availableVolume / candidate.UnitVolumeMl);

            if (maxByVolume <= 0)
                continue;

            var dto = new AutomaticOrderDto(storeId, candidate.Product, candidate.Group?.Id, candidate.Group?.Title)
            {
                CurrentQuantity = candidate.CurrentQuantity,
                TargetQuantity = candidate.TargetQuantity,
                SuggestedQuantity = maxByVolume,
                AverageDailySales = decimal.Round(candidate.AverageDailySales, 2, MidpointRounding.AwayFromZero),
                PlannedVolumeMl = maxByVolume * candidate.UnitVolumeMl
            };

            result.Add(dto);
            if (availableVolume != int.MaxValue)
                availableVolume -= dto.PlannedVolumeMl;
        }

        return Result<IEnumerable<AutomaticOrderDto>>.Success(result);
    }

    public async Task<Result<IEnumerable<DailyLoss>>> WriteOffExpiredStockAsync(int storeId, DateOnly asOf)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var result = await WriteOffExpiredStockInternalAsync(storeId, asOf);
        if (!result.IsSuccess)
            return result;

        await transaction.CommitAsync();
        return result;
    }

    private IQueryable<T> ApplyFilters<T>(IQueryable<T> query, StatisticsFilters filters) where T : IHaveProductInfo
    {
        if (filters.productId.HasValue)
            query = query.Where(x => x.ProductId == filters.productId.Value);

        if (filters.groupId.HasValue)
            query = query.Where(x => x.GroupId == filters.groupId.Value);

        if (filters.categoryId.HasValue)
            query = query.Where(x => x.Product.CategoryId == filters.categoryId.Value);

        if (filters.producerId.HasValue)
            query = query.Where(x => x.Product.ProducerId == filters.producerId.Value);

        return query;
    }

    private async Task<Result<StockItem>> GetTrackedStockItemAsync(int storeId, int productId, int? groupId)
    {
        var storeExists = await EnsureStoreExistsAsync(storeId);
        if (!storeExists.IsSuccess)
            return storeExists.MapFailure<StockItem>();

        var productExists = await EnsureProductExistsAsync(productId);
        if (!productExists.IsSuccess)
            return productExists.MapFailure<StockItem>();

        var stockItem = await context.StockItems
            .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId && si.GroupId == groupId);

        if (stockItem == null)
        {
            await RebuildStockItemAsync(storeId, productId, groupId);
            stockItem = await context.StockItems
                .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId && si.GroupId == groupId);
        }

        if (stockItem == null)
            return Result<StockItem>.NotFound(
                $"Stock item was not found for the specified store id {storeId} and product id {productId}.");

        return Result<StockItem>.Success(stockItem);
    }

    private async Task<Result> EnsureEnoughStockAsync(int storeId, int productId, int? groupId, int requestedQuantity, DateOnly asOf)
    {
        var availableQuantity = await context.StockBatches
            .Where(x =>
                x.StoreId == storeId &&
                x.ProductId == productId &&
                x.GroupId == groupId &&
                (x.ExpiresOn == null || x.ExpiresOn > asOf))
            .SumAsync(x => (int?)x.Quantity) ?? 0;

        if (availableQuantity < requestedQuantity)
        {
            return Result.Invalid(new ValidationError
            {
                Identifier = nameof(requestedQuantity),
                ErrorMessage = "Insufficient stock for this operation."
            });
        }

        return Result.Success();
    }

    private async Task<Result> EnsureStoreExistsAsync(int storeId)
    {
        var exists = await context.Stores.AnyAsync(s => s.Id == storeId);
        if (!exists)
            return Result.NotFound("Store was not found.");

        return Result.Success();
    }

    private async Task<Result> EnsureProductExistsAsync(int productId)
    {
        var exists = await context.Products.AnyAsync(p => p.Id == productId);
        if (!exists)
            return Result.NotFound("Product was not found.");

        return Result.Success();
    }

    private IQueryable<T> LoadAnalyticsAsync<T>(DbSet<T> daily) where T : class, IHaveProductInfo
    {
        return daily
            .Include(x => x.Product)
            .ThenInclude(x => x.Category)
            .Include(x => x.Product)
            .ThenInclude(x => x.Producer)
            .Include(x => x.Product)
            .ThenInclude(x => x.Grade)
            .Include(x => x.Group);
    }

    private async Task<Result<IEnumerable<DailyLoss>>> WriteOffExpiredStockInternalAsync(int storeId, DateOnly asOf)
    {
        var expiredBatches = await context.StockBatches
            .Include(x => x.Product)
                .ThenInclude(x => x.Category)
            .Include(x => x.Product)
                .ThenInclude(x => x.Producer)
            .Include(x => x.Product)
                .ThenInclude(x => x.Grade)
            .Include(x => x.Group)
            .Where(x => x.StoreId == storeId && x.ExpiresOn != null && x.ExpiresOn <= asOf && x.Quantity > 0)
            .OrderBy(x => x.ProductId)
            .ThenBy(x => x.GroupId)
            .ThenBy(x => x.ExpiresOn)
            .ThenBy(x => x.ReceivedDate)
            .ToListAsync();

        if (expiredBatches.Count == 0)
            return Result<IEnumerable<DailyLoss>>.Success([]);

        var losses = expiredBatches
            .GroupBy(x => new { x.ProductId, x.GroupId })
            .Select(group =>
            {
                var quantity = group.Sum(x => x.Quantity);
                var totalCost = group.Sum(x => x.UnitCost * x.Quantity);
                var product = group.First().Product;
                var stockGroup = group.First().Group;

                return new DailyLoss
                {
                    StoreId = storeId,
                    ProductId = group.Key.ProductId,
                    Product = product,
                    GroupId = group.Key.GroupId,
                    Group = stockGroup,
                    Date = asOf,
                    Quantity = quantity,
                    UnitCost = decimal.Round(totalCost / quantity, 2, MidpointRounding.AwayFromZero)
                };
            })
            .ToList();

        context.DailyLosses.AddRange(losses);
        context.StockBatches.RemoveRange(expiredBatches);
        await context.SaveChangesAsync();

        foreach (var key in expiredBatches.Select(x => new StockKey(x.ProductId, x.GroupId)).Distinct())
            await RebuildStockItemAsync(storeId, key.ProductId, key.GroupId);

        await context.SaveChangesAsync();
        return Result<IEnumerable<DailyLoss>>.Success(losses);
    }

    private async Task RebuildStockItemAsync(int storeId, int productId, int? groupId)
    {
        var stockItem = await context.StockItems
            .FirstOrDefaultAsync(si => si.StoreId == storeId && si.ProductId == productId && si.GroupId == groupId);

        var batches = await context.StockBatches
            .Where(x =>
                x.StoreId == storeId &&
                x.ProductId == productId &&
                x.GroupId == groupId &&
                x.Quantity > 0)
            .ToListAsync();

        var totalQuantity = batches.Sum(x => x.Quantity);
        var totalCost = batches.Sum(x => x.Quantity * x.UnitCost);
        var averageCost = totalQuantity > 0
            ? decimal.Round(totalCost / totalQuantity, 2, MidpointRounding.AwayFromZero)
            : 0m;

        if (stockItem == null)
        {
            if (totalQuantity == 0)
                return;

            stockItem = new StockItem(storeId, productId, averageCost, totalQuantity, groupId);
            context.StockItems.Add(stockItem);
            return;
        }

        stockItem.Count = totalQuantity;
        stockItem.Cost = averageCost;
        stockItem.GroupId = groupId;
    }

    private async Task<decimal> ConsumeStockAsync(int storeId, int productId, int? groupId, int requestedQuantity, DateOnly asOf)
    {
        var batches = await context.StockBatches
            .Where(x =>
                x.StoreId == storeId &&
                x.ProductId == productId &&
                x.GroupId == groupId &&
                (x.ExpiresOn == null || x.ExpiresOn > asOf) &&
                x.Quantity > 0)
            .OrderBy(x => x.ExpiresOn ?? DateOnly.MaxValue)
            .ThenBy(x => x.ReceivedDate)
            .ThenBy(x => x.Id)
            .ToListAsync();

        var remaining = requestedQuantity;
        decimal consumedCost = 0m;

        foreach (var batch in batches)
        {
            if (remaining <= 0)
                break;

            var taken = Math.Min(batch.Quantity, remaining);
            consumedCost += taken * batch.UnitCost;
            batch.Quantity -= taken;
            remaining -= taken;

            if (batch.Quantity == 0)
                context.StockBatches.Remove(batch);
        }

        return decimal.Round(consumedCost / requestedQuantity, 2, MidpointRounding.AwayFromZero);
    }

    private static int GetStorageVolume(Product product)
    {
        return product.VolumeMl ?? product.WeightG ?? 1;
    }

    private sealed record StockKey(int ProductId, int? GroupId);

    private sealed class StockSummary
    {
        public int Quantity { get; set; }
        public int Volume { get; set; }
    }

    private sealed class SalesSummary
    {
        public Product Product { get; init; } = null!;
        public Group? Group { get; init; }
        public int Quantity { get; init; }
    }

    private sealed record OrderCandidate(
        StockKey Key,
        Product Product,
        Group? Group,
        int CurrentQuantity,
        int TargetQuantity,
        int RequiredQuantity,
        decimal AverageDailySales,
        int UnitVolumeMl,
        decimal Score);
}
