using GroceryStoreApi.Data;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.OpenApi;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection"))
           .UseSnakeCaseNamingConvention());

var keyPath = builder.Configuration["Auth:KeyPath"] ?? Path.Combine(Path.GetTempPath(), "grocery-keys");
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keyPath));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "grocery.auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<PasswordService>();
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 30,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddScoped<IProductRepository, ProductsRepository>();
builder.Services.AddScoped<IProductsService, ProductsService>();
builder.Services.AddScoped<IStoresRepository, StoresRepository>();
builder.Services.AddScoped<IStoresService, StoresService>();
builder.Services.AddScoped<IOperationsRepository, OperationsRepository>();
builder.Services.AddScoped<IOperationsService, OperationsService>();
builder.Services.AddScoped<IWarehouseMaintenanceService, WarehouseMaintenanceService>();
builder.Services.AddHostedService<ExpiredStockWriteOffHostedService>();

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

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

app.Use(async (context, next) =>
{
    if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method) &&
        context.Request.Headers.TryGetValue("Origin", out var origin))
    {
        var currentOrigin = $"{context.Request.Scheme}://{context.Request.Host}";
        var configuredOrigin = builder.Configuration["Frontend:Url"];
        var allowedOrigin = string.IsNullOrWhiteSpace(configuredOrigin) ? "http://localhost:5173" : configuredOrigin;
        if (origin != currentOrigin && origin != allowedOrigin)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
    }

    await next();
});

var frontendUrl = builder.Configuration["Frontend:Url"];
app.UseRouting();
app.UseCors(policy =>
{
    if (string.IsNullOrWhiteSpace(frontendUrl))
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
        return;
    }

    policy.WithOrigins(frontendUrl)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Grocery Service"); });
}



app.Run();
