using CleverShop.Api.Diagnostics;
using CleverShop.Api.Options;
using CleverShop.Api.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// BUILDER PHASE: register services and framework features
// -----------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// We will add controllers, DI services, options, and health checks later.

builder.Services.AddControllers();

builder.Services.AddScoped<ICatalogService, InMemoryCatalogService>();

builder.Services.Configure<CatalogOptions>(
   builder.Configuration.GetSection(CatalogOptions.SectionName));

builder.Services.Configure<CleverShop.Api.Options.StoreOptions>(
   builder.Configuration.GetSection(CleverShop.Api.Options.StoreOptions.SectionName));


builder.Services.AddTransient<ITransientOperation, OperationIdService>();
builder.Services.AddScoped<IScopedOperation, OperationIdService>();
builder.Services.AddSingleton<ISingletonOperation, OperationIdService>();

builder.Services.AddScoped<LifetimeProbeService>();

builder.Services.AddHealthChecks()
   .AddCheck("self", () => HealthCheckResult.Healthy("API is running"), tags: new[] { "live" })
   .AddCheck<StoreConfigurationHealthCheck>("store_config", tags: new[] { "ready" });

var app = builder.Build();

// -----------------------------------------------------------------------------
// APP PHASE: middleware pipeline + endpoints
// -----------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// -----------------------------------------------------------------------------
// MIDDLEWARE DEMO
// -----------------------------------------------------------------------------

// Middleware A: demonstrates "before next" and "after next"
app.Use(async (context, next) =>
{
    var logger = context.RequestServices
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("CleverShop.Api.MiddlewareDemo");

    logger.LogInformation("Middleware A (before next) Path={Path}", context.Request.Path);

    // Per-request storage bag (available to later middleware/endpoints in this request)
    context.Items["RequestStartUtc"] = DateTime.UtcNow;
    context.Response.Headers["X-Demo-Middleware"] = "Executed";
    await next();

    logger.LogInformation("Middleware A (after next) StatusCode={StatusCode}", context.Response.StatusCode);

    // Middleware can modify response on the way out
   
});

// Middleware B: proves order (before goes top->bottom, after goes bottom->top)
app.Use(async (context, next) =>
{
    var logger = context.RequestServices
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("CleverShop.Api.MiddlewareDemo");

    logger.LogInformation("Middleware B (before next)");

    await next();

    logger.LogInformation("Middleware B (after next)");
});

// Short-circuit middleware demo
app.Use(async (context, next) =>
{
    if (context.Request.Query.TryGetValue("block", out var blockValue) &&
        string.Equals(blockValue, "true", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;

        await context.Response.WriteAsJsonAsync(new
        {
            Error = "Request blocked by demo middleware",
            Reason = "Query parameter block=true was provided"
        });

        // No next() => endpoint will NOT run
        return;
    }

    await next();
});


// Simple sanity-check endpoint
app.MapGet("/hello", () => Results.Ok(new
{
    Message = "CleverShop API is running",
    Environment = app.Environment.EnvironmentName
}));

//leson 3.4
//app.MapGet("/hello", (IOptions<CleverShop.Api.Options.StoreOptions> storeOptions) =>
//{
//    var store = storeOptions.Value;

//    return Results.Ok(new
//    {
//        Message = $"Welcome to {store.Name}",
//        Currency = store.Currency,
//        SupportEmail = store.SupportEmail,
//        Environment = app.Environment.EnvironmentName
//    });
//});

// Optional: root goes to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapGet("/api/diagnostics/middleware-demo", (HttpContext context) =>
{
    var started = context.Items.TryGetValue("RequestStartUtc", out var value)
        ? value
        : null;

    return Results.Ok(new
    {
        Message = "Middleware demo endpoint reached",
        Path = context.Request.Path.Value,
        MiddlewareStoredValue = started,
        Note = "Try ?block=true to see short-circuiting"
    });
});

app.Map("/demo-branch", branch =>
{
    branch.Use(async (context, next) =>
    {
        Console.WriteLine($"BRANCH before: {context.Request.Path}");
        await next();
        Console.WriteLine($"BRANCH after: {context.Request.Path}");
    });

    branch.Run(async context =>
    {
        await context.Response.WriteAsync("Branch handled this request.");
    });
});

app.MapGet("/api/diagnostics/lifetimes", (
   ITransientOperation transient1,
   ITransientOperation transient2,
   IScopedOperation scoped1,
   IScopedOperation scoped2,
   ISingletonOperation singleton1,
   ISingletonOperation singleton2,
   LifetimeProbeService probe) =>
{
    return Results.Ok(new
    {
        Explanation = "Transient changes often, Scoped stays same within one request, Singleton stays same across requests",
        DirectInjection = new
        {
            Transient1 = transient1.Id,
            Transient2 = transient2.Id,
            Scoped1 = scoped1.Id,
            Scoped2 = scoped2.Id,
            Singleton1 = singleton1.Id,
            Singleton2 = singleton2.Id
        },
        InsideProbeService = new
        {
            Transient = probe.TransientId,
            Scoped = probe.ScopedId,
            Singleton = probe.SingletonId
        }
    });
});

app.MapGet("/api/diagnostics/log-demo", async (
   string? search,
   int page,
   ICatalogService catalogService,
   ILoggerFactory loggerFactory,
   CancellationToken ct) =>
{
    var logger = loggerFactory.CreateLogger("CleverShop.Api.LogDemo");

    logger.LogInformation("Log demo called Search={Search} Page={Page}", search, page);

    if (page <= 0)
    {
        logger.LogWarning("Invalid page number Page={Page}", page);
        return Results.BadRequest(new { Error = "Page must be greater than 0." });
    }

    var items = await catalogService.GetProductsAsync(search, page, 2, ct);

    logger.LogInformation("Returning {Count} catalog items", items.Count);

    return Results.Ok(items);
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live") || check.Tags.Contains("ready")
});

// Optional all-in-one endpoint
app.MapHealthChecks("/health");

app.MapControllers();

app.Run();
