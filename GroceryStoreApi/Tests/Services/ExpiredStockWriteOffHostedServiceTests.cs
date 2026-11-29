using GroceryStoreApi.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Tests.Services;

[TestFixture]
public class ExpiredStockWriteOffHostedServiceTests
{
    [Test]
    public async Task StartAsync_ResolvesMaintenanceInScopeAndDisposesIt()
    {
        var called = new TaskCompletionSource<DateOnly>(TaskCreationOptions.RunContinuationsAsynchronously);
        var disposed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped<IWarehouseMaintenanceService>(_ => new TestMaintenance(called, disposed));
        services.AddHostedService<ExpiredStockWriteOffHostedService>();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
        var hostedService = provider.GetRequiredService<IHostedService>();

        await hostedService.StartAsync(CancellationToken.None);
        var asOf = await called.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await disposed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await hostedService.StopAsync(CancellationToken.None);

        Assert.That(asOf, Is.EqualTo(DateOnly.FromDateTime(DateTime.UtcNow)));
    }

    private sealed class TestMaintenance(
        TaskCompletionSource<DateOnly> called,
        TaskCompletionSource disposed) : IWarehouseMaintenanceService, IAsyncDisposable
    {
        public Task RunExpiredStockWriteOffAsync(DateOnly asOf)
        {
            called.TrySetResult(asOf);
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            disposed.TrySetResult();
            return ValueTask.CompletedTask;
        }
    }
}
