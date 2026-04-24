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
        int? departmentId = null,
        int? categoryId = null,
        int? producerId = null);
}
