using Microsoft.Extensions.Hosting;

namespace GroceryStoreApi.Services;

public class ExpiredStockWriteOffHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<ExpiredStockWriteOffHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunOnceAsync(stoppingToken);

        using var timer = new PeriodicTimer(CheckInterval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunOnceAsync(stoppingToken);
        }
    }

    private async Task RunOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var warehouseMaintenanceService = scope.ServiceProvider.GetRequiredService<IWarehouseMaintenanceService>();
            await warehouseMaintenanceService.RunExpiredStockWriteOffAsync(DateOnly.FromDateTime(DateTime.UtcNow));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Expired stock write-off cycle failed.");
        }
    }
}
