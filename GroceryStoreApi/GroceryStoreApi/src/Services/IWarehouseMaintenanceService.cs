namespace GroceryStoreApi.Services;

public interface IWarehouseMaintenanceService
{
    Task RunExpiredStockWriteOffAsync(DateOnly asOf);
}
