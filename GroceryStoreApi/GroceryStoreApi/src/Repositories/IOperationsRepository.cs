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
}