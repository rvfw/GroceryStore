using GroceryStoreApi.Repositories;

namespace GroceryStoreApi.Services;

public class WarehouseMaintenanceService(
    IStoresRepository storesRepository,
    IOperationsRepository operationsRepository,
    ILogger<WarehouseMaintenanceService> logger) : IWarehouseMaintenanceService
{
    public async Task RunExpiredStockWriteOffAsync(DateOnly asOf)
    {
        var storesResult = await storesRepository.GetAllAsync();
        if (!storesResult.IsSuccess)
        {
            logger.LogWarning("Failed to load stores for expired stock write-off.");
            return;
        }

        foreach (var store in storesResult.Value)
        {
            var writeOffResult = await operationsRepository.WriteOffExpiredStockAsync(store.Id, asOf);
            if (!writeOffResult.IsSuccess)
            {
                logger.LogWarning("Failed to write off expired stock for store {StoreId}.", store.Id);
                continue;
            }

            var writtenOffQuantity = writeOffResult.Value.Sum(x => x.Quantity);
            if (writtenOffQuantity > 0)
            {
                logger.LogInformation(
                    "Expired stock write-off completed for store {StoreId}. Items: {Count}, quantity: {Quantity}.",
                    store.Id,
                    writeOffResult.Value.Count(),
                    writtenOffQuantity);
            }
        }
    }
}
