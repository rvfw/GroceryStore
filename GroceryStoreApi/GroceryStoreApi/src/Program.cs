using GroceryStoreApi.Data;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection"))
           .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IProductRepository, ProductsRepository>();
builder.Services.AddScoped<IProductsService, ProductsService>();
builder.Services.AddScoped<IStoresRepository, StoresRepository>();
builder.Services.AddScoped<IStoresService, StoresService>();
builder.Services.AddScoped<IOperationsRepository, OperationsRepository>();
builder.Services.AddScoped<IOperationsService, OperationsService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Grocery Service",
        Version = "v1"
    });
});

var app = builder.Build();

using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");

// In docker the database container may report "healthy" slightly before it is ready for migrations.
// Apply migrations with a small retry loop and log what happened so it's debuggable on new machines.
for (var attempt = 1; ; attempt++)
{
    try
    {
        var pending = (await db.Database.GetPendingMigrationsAsync()).ToArray();
        if (pending.Length > 0)
        {
            logger.LogInformation("Applying EF migrations (count={Count})...", pending.Length);
            await db.Database.MigrateAsync();
            logger.LogInformation("EF migrations applied.");
        }
        else
        {
            logger.LogInformation("No pending EF migrations.");
        }

        var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
        logger.LogInformation("Applied EF migrations (count={Count}). Last={Last}", applied.Length, applied.LastOrDefault() ?? "-");
        break;
    }
    catch (NpgsqlException ex) when (attempt < 15)
    {
        logger.LogWarning(ex, "Database is not ready yet (attempt {Attempt}/15). Waiting...", attempt);
        await Task.Delay(TimeSpan.FromSeconds(2));
    }
}

app.UseHttpsRedirection();

var frontendUrl = builder.Configuration["Frontend:Url"];
app.UseCors(policy =>
{
    if (string.IsNullOrWhiteSpace(frontendUrl))
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
        return;
    }

    policy.WithOrigins(frontendUrl)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
});

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Grocery Service"); });
}



app.Run();
