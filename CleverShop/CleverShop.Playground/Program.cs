// ============================================================================
// MODULE 1 PLAYGROUND (Teaching File)
// ----------------------------------------------------------------------------
// Purpose:
// - A fast place to demonstrate C# concepts without running the full API.
// - You can run this project anytime:
//     dotnet run --project src/CleverShop.Playground
//
// Recording tip:
// - For each lecture, focus on the matching section below.
// - You can comment out other sections to keep output clean.
// ============================================================================

using CleverShop.Core.Common;
using CleverShop.Core.Models;
using CleverShop.Core.Pricing;
using CleverShop.Playground;

// ============================================================================
// LECTURE 1.1 — Types, nullability, strings, collections
// ----------------------------------------------------------------------------
// TALK TRACK:
// "We model data safely. Nullability prevents runtime crashes."
// "Collections are daily tools: List, Dictionary, HashSet."
// ============================================================================

var products = new List<ProductDto>
{
    new(Guid.NewGuid(), "Keyboard", 49.99m, true),
    new(Guid.NewGuid(), "Mouse", 19.99m, true),
    new(Guid.NewGuid(), "Monitor", 199.99m, false)
};

// Dictionary => fast lookup by key (common in caching and in-memory indexes)
var byId = products.ToDictionary(p => p.Id);

Console.WriteLine($"Total products: {products.Count}");
Console.WriteLine($"First product: {products[0].Name}");
Console.WriteLine($"Lookup by id: {byId[products[1].Id].Name}");

// Nullability: string? means it may be null.
string? search = null;

// Instead of crashing, we handle null/empty safely.
if (string.IsNullOrWhiteSpace(search))
    Console.WriteLine("Search term is empty (handled safely).");

Console.WriteLine();


// ============================================================================
// LECTURE 1.2 — Generics in real apps (services, results, repositories)
// ----------------------------------------------------------------------------
// TALK TRACK:
// "Generics avoid duplication and keep APIs clean."
// "Result<T> represents expected success/failure without exceptions."
// ============================================================================

static Result<decimal> ParsePrice(string input)
{
    // Expected failure => Result.Fail, not exception
    return decimal.TryParse(input, out var value)
        ? Result<decimal>.Ok(value)
        : Result<decimal>.Fail("Invalid price format.");
}

var parsed = ParsePrice("12.50");
Console.WriteLine(parsed.IsSuccess ? $"Parsed: {parsed.Value}" : parsed.Error);

Console.WriteLine();


// ============================================================================
// LECTURE 1.3 — LINQ essentials (filter/sort/project)
// ----------------------------------------------------------------------------
// TALK TRACK:
// "LINQ is used everywhere: in collections and EF Core queries."
// "We learn it in-memory first. Later it becomes SQL."
// ============================================================================

var inStock = products.Where(p => p.InStock);
var sortedByPrice = products.OrderBy(p => p.Price);
var namesOnly = products.Select(p => p.Name).ToList();

Console.WriteLine("In-stock products:");
foreach (var p in inStock) Console.WriteLine($"- {p.Name}");

Console.WriteLine("Sorted by price:");
foreach (var p in sortedByPrice) Console.WriteLine($"- {p.Name} ({p.Price})");

Console.WriteLine("Names only:");
namesOnly.ForEach(Console.WriteLine);

Console.WriteLine();


// ============================================================================
// LECTURE 1.4 — Exceptions: what to throw vs what to return
// ----------------------------------------------------------------------------
// TALK TRACK:
// "Expected failures => Result<T>."
// "Unexpected failures / broken state => exceptions."
// ============================================================================

static Result<string> ApplyCoupon(string code)
{
    if (string.IsNullOrWhiteSpace(code))
        return Result<string>.Fail("Coupon code is required.");

    // This is just a demo of a "should never happen" state:
    if (code == "BOOM")
        throw new DomainException("Unexpected state: BOOM coupon should never exist.");

    return Result<string>.Ok("Coupon applied.");
}

try
{
    var couponResult = ApplyCoupon("");
    Console.WriteLine(couponResult.IsSuccess ? couponResult.Value : couponResult.Error);
}
catch (DomainException ex)
{
    Console.WriteLine($"Domain exception (unexpected): {ex.Message}");
}

Console.WriteLine();


// ============================================================================
// LECTURE 1.5 — async/await + cancellation tokens
// ----------------------------------------------------------------------------
// TALK TRACK:
// "Async helps scalability: don’t block threads waiting for I/O."
// "CancellationToken stops wasted work when clients disconnect."
// ============================================================================

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
var client = new FakeCatalogClient();

var found = await client.SearchAsync("mouse", cts.Token);
Console.WriteLine($"Async search found: {found.Count} item(s).");

Console.WriteLine();


// ============================================================================
// LECTURE 1.6 — IDisposable + using (resource safety)
// ----------------------------------------------------------------------------
// TALK TRACK:
// "Leaks kill servers. IDisposable is cleanup."
// "using/await using ensures resources are released."
// ============================================================================

var path = "demo.txt";
await File.WriteAllTextAsync(path, "Hello disposable world!");

// await using => for IAsyncDisposable (or when async disposal is supported)
await using var stream = File.OpenRead(path);
using var reader = new StreamReader(stream);
Console.WriteLine(await reader.ReadToEndAsync());

Console.WriteLine();


// ============================================================================
// LECTURE 1.7 — Mini-lab: Price/Discount engine (first tests)
// ----------------------------------------------------------------------------
// TALK TRACK:
// "This is real business logic, and it MUST be tested."
// "We return a breakdown: subtotal, discount, total."
// ============================================================================

var calc = new PriceCalculator();
var items = new List<CartItem>
{
    new(Guid.NewGuid(), 10m, 2), // 20
    new(Guid.NewGuid(), 5m, 1)   // 5
};

var pricing = calc.Calculate(items, new Coupon(CouponType.Percent, 10m));
Console.WriteLine(pricing.IsSuccess
    ? $"Subtotal={pricing.Value!.Subtotal}, Discount={pricing.Value.Discount}, Total={pricing.Value.Total}"
    : pricing.Error);
