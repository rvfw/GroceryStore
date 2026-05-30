using Ardalis.Result;
using GroceryStoreApi.DTOs;

namespace GroceryStoreApi.Services;

public interface IOperationsService
{
    Task<Result<DailySaleDto>> CreateSaleAsync(int storeId, CreateDailySaleRequest request);
    Task<Result<DailyLossDto>> CreateLossAsync(int storeId, CreateDailyLossRequest request);
    Task<Result<DailyReceiptDto>> CreateReceiptAsync(int storeId, CreateDailyReceiptRequest request);
    Task<Result<StoreReportDto>> GetStatisticsAsync(
        int storeId,
        DateOnly? from = null,
        DateOnly? to = null,
        int? productId = null,
        int? groupId = null,
        int? categoryId = null,
        int? producerId = null);
    Task<Result<IEnumerable<StockItemStatisticsDto>>> GetTopProducts(
        int storeId,
        bool descending = false,
        int count = 10,
        DateOnly? from = null,
        DateOnly? to = null,
        int? groupId = null,
        int? categoryId = null,
        int? producerId = null);
    Task<Result<IEnumerable<AutomaticOrderDto>>> GetAutomaticOrdersAsync(
        int storeId,
        DateOnly? asOf = null,
        int analysisDays = 30,
        int coverageDays = 7);
    Task<Result<IEnumerable<DailyLossDto>>> WriteOffExpiredStockAsync(
        int storeId,
        DateOnly? asOf = null);
}
