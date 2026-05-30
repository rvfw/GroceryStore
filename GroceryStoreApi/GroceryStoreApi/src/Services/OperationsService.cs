using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Utils;

namespace GroceryStoreApi.Services;

public class OperationsService(IOperationsRepository repository) : IOperationsService
{
    public async Task<Result<DailySaleDto>> CreateSaleAsync(int storeId, CreateDailySaleRequest request)
    {
        var sale = new DailySale
        {
            StoreId = storeId,
            ProductId = request.ProductId,
            GroupId = request.GroupId,
            Date = request.Date,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice
        };

        var result = await repository.CreateSaleAsync(sale);
        return result.Status == ResultStatus.Created
            ? Result<DailySaleDto>.Created(new DailySaleDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<DailySale, DailySaleDto>();
    }

    public async Task<Result<DailyLossDto>> CreateLossAsync(int storeId, CreateDailyLossRequest request)
    {
        var loss = new DailyLoss
        {
            StoreId = storeId,
            ProductId = request.ProductId,
            GroupId = request.GroupId,
            Date = request.Date,
            Quantity = request.Quantity
        };

        var result = await repository.CreateLossAsync(loss);
        return result.Status == ResultStatus.Created
            ? Result<DailyLossDto>.Created(new DailyLossDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<DailyLoss, DailyLossDto>();
    }

    public async Task<Result<DailyReceiptDto>> CreateReceiptAsync(int storeId, CreateDailyReceiptRequest request)
    {
        var receipt = new DailyReceipt
        {
            StoreId = storeId,
            ProductId = request.ProductId,
            GroupId = request.GroupId,
            Date = request.Date,
            Quantity = request.Quantity,
            Cost = request.Cost
        };

        var result = await repository.CreateReceiptAsync(receipt);
        return result.Status == ResultStatus.Created
            ? Result<DailyReceiptDto>.Created(new DailyReceiptDto(result.Value), result.Location ?? string.Empty)
            : result.MapFailure<DailyReceipt, DailyReceiptDto>();
    }

    public async Task<Result<StoreReportDto>> GetStatisticsAsync(
        int storeId,
        DateOnly? from = null,
        DateOnly? to = null,
        int? productId = null,
        int? groupId = null,
        int? categoryId = null,
        int? producerId = null)
    {
        var effectiveTo = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveFrom = from ?? effectiveTo.AddMonths(-1);

        if (effectiveFrom > effectiveTo)
        {
            return Result<StoreReportDto>.Invalid(new ValidationError
            {
                Identifier = nameof(from),
                ErrorMessage = "`from` must be less than or equal to `to`."
            });
        }

        var filters = new StatisticsFilters()
        {
            categoryId = categoryId,
            productId = productId,
            groupId = groupId,
            producerId = producerId,
        };

        return await repository.GetStatisticsAsync(storeId, effectiveFrom, effectiveTo, filters);
    }

    public async Task<Result<IEnumerable<StockItemStatisticsDto>>> GetTopProducts(int storeId, bool descending = false, int count = 10,
        DateOnly? from = null, DateOnly? to = null, int? groupId = null, int? categoryId = null, int? producerId = null)
    {
        var effectiveTo = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveFrom = from ?? effectiveTo.AddMonths(-1);

        if (effectiveFrom > effectiveTo)
        {
            return Result<IEnumerable<StockItemStatisticsDto>>.Invalid(new ValidationError
            {
                Identifier = nameof(from),
                ErrorMessage = "`from` must be less than or equal to `to`."
            });
        }
        
        var filters = new StatisticsFilters()
        {
            categoryId = categoryId,
            productId = null,
            groupId = groupId,
            producerId = producerId,
        };

        return await repository.GetTopProducts(storeId, filters, effectiveFrom, effectiveTo, descending, count);
    }

    public async Task<Result<IEnumerable<AutomaticOrderDto>>> GetAutomaticOrdersAsync(
        int storeId,
        DateOnly? asOf = null,
        int analysisDays = 30,
        int coverageDays = 7)
    {
        var effectiveAsOf = asOf ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await repository.GetAutomaticOrdersAsync(storeId, effectiveAsOf, analysisDays, coverageDays);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<AutomaticOrderDto>, IEnumerable<AutomaticOrderDto>>();

        return Result<IEnumerable<AutomaticOrderDto>>.Success(result.Value);
    }

    public async Task<Result<IEnumerable<DailyLossDto>>> WriteOffExpiredStockAsync(int storeId, DateOnly? asOf = null)
    {
        var effectiveAsOf = asOf ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await repository.WriteOffExpiredStockAsync(storeId, effectiveAsOf);
        if (!result.IsSuccess)
            return result.MapFailure<IEnumerable<DailyLoss>, IEnumerable<DailyLossDto>>();

        return Result<IEnumerable<DailyLossDto>>.Success(result.Value.Select(x => new DailyLossDto(x)).ToList());
    }
}
