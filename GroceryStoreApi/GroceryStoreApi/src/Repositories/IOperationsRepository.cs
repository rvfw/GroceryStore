using Ardalis.Result;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.Repositories;

public interface IOperationsRepository
{
    Task<Result<DailySale>> CreateSaleAsync(DailySale sale);
    Task<Result<DailyLoss>> CreateLossAsync(DailyLoss loss);
    Task<Result<DailyReceipt>> CreateReceiptAsync(DailyReceipt receipt);

    Task<Result<StoreReportDto>> GetStatisticsAsync(int storeId, DateOnly from, DateOnly to,
        StatisticsFilters filters);

    Task<Result<IEnumerable<StockItemStatisticsDto>>> GetTopProducts(
        int storeId,
        StatisticsFilters filters,
        DateOnly from,
        DateOnly to,
        bool descending = false,
        int count = 10);
    Task<Result<IEnumerable<AutomaticOrderDto>>> GetAutomaticOrdersAsync(
        int storeId,
        DateOnly asOf,
        int analysisDays,
        int coverageDays);
    Task<Result<IEnumerable<DailyLoss>>> WriteOffExpiredStockAsync(int storeId, DateOnly asOf);
}
