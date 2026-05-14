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

        var stockItemResult = await GetTrackedStockItemAsync(sale.StoreId, sale.ProductId, sale.GroupId);
        if (!stockItemResult.IsSuccess)
            return stockItemResult.MapFailure<StockItem, DailySale>();

        var stockItem = stockItemResult.Value;
        var stockValidation = EnsureEnoughStock(stockItem, sale.Quantity);
        if (!stockValidation.IsSuccess)
            return stockValidation.MapFailure<DailySale>();

        sale.UnitCost = stockItem.Cost;
        sale.GroupId = stockItem.GroupId;
        stockItem.Count -= sale.Quantity;

        context.DailySales.Add(sale);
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

        var stockItemResult = await GetTrackedStockItemAsync(loss.StoreId, loss.ProductId, loss.GroupId);
        if (!stockItemResult.IsSuccess)
            return stockItemResult.MapFailure<StockItem, DailyLoss>();

        var stockItem = stockItemResult.Value;
        var stockValidation = EnsureEnoughStock(stockItem, loss.Quantity);
        if (!stockValidation.IsSuccess)
            return stockValidation.MapFailure<DailyLoss>();

        loss.UnitCost = stockItem.Cost;
        loss.GroupId = stockItem.GroupId;
        stockItem.Count -= loss.Quantity;

        context.DailyLosses.Add(loss);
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

        var storeExists = await EnsureStoreExistsAsync(receipt.StoreId);
        if (!storeExists.IsSuccess)
            return storeExists.MapFailure<DailyReceipt>();

        var productExists = await EnsureProductExistsAsync(receipt.ProductId);
        if (!productExists.IsSuccess)
            return productExists.MapFailure<DailyReceipt>();

        var stockItem = await context.StockItems
            .FirstOrDefaultAsync(si =>
                si.StoreId == receipt.StoreId && si.ProductId == receipt.ProductId && si.GroupId == receipt.GroupId);

        var unitCost = decimal.Round(receipt.Cost / receipt.Quantity, 2, MidpointRounding.AwayFromZero);

        if (stockItem == null)
        {
            stockItem = new StockItem(receipt.StoreId, receipt.ProductId, unitCost, receipt.Quantity);
            context.StockItems.Add(stockItem);
        }
        else
        {
            var previousTotalCost = stockItem.Cost * stockItem.Count;
            var newTotalCount = stockItem.Count + receipt.Quantity;

            stockItem.Count = newTotalCount;
            stockItem.Cost = decimal.Round(
                (previousTotalCost + receipt.Cost) / newTotalCount, 2, MidpointRounding.AwayFromZero);
        }

        receipt.GroupId = stockItem.GroupId;

        context.DailyReceipts.Add(receipt);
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
            LoadAnalyticsAsync(context.StockItems)
                .Where(x => x.StoreId == storeId), filters).ToListAsync();

        var salesRevenue = sales.Sum(x => (decimal?)(x.Quantity * x.UnitPrice)) ?? 0m;
        var salesCost = sales.Sum(x => (decimal?)(x.Quantity * x.UnitCost)) ?? 0m;

        var statistics = new StoreStatisticsDto()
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
            CurrentStockQuantity = stockItems.Sum(x => (int?)x.Count) ?? 0,
            CurrentStockCost = stockItems.Sum(x => (decimal?)(x.Count * x.Cost)) ?? 0m,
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
            return Result<StockItem>.NotFound(
                $"Stock item was not found for the specified store id {storeId} and product id {productId}.");

        return Result<StockItem>.Success(stockItem);
    }

    private static Result EnsureEnoughStock(StockItem stockItem, int requestedQuantity)
    {
        if (stockItem.Count < requestedQuantity)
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
}