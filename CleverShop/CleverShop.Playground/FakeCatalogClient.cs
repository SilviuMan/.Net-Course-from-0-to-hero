// ============================================================================
// LECTURE 1.5 TALK TRACK (Async/Await + CancellationToken)
// ----------------------------------------------------------------------------
// "Async in web apps is about scalability, not speed.
//  Requests often wait for I/O: DB, HTTP calls, Redis, file storage."
//
// "CancellationToken is important:
//  if the user closes the browser, we should stop doing work."
//
// "This FakeCatalogClient simulates a DB/network call using Task.Delay,
//  so we can demonstrate async patterns without EF Core yet."
// ============================================================================

using CleverShop.Core.Models;

namespace CleverShop.Playground;

public sealed class FakeCatalogClient
{
    public async Task<List<ProductDto>> SearchAsync(string? term, CancellationToken ct)
    {
        // Simulate latency (like DB/network). ct allows cancellation.
        await Task.Delay(300, ct);

        term ??= "";

        var all = new List<ProductDto>
        {
            new(Guid.NewGuid(), "Keyboard", 49.99m, true),
            new(Guid.NewGuid(), "Mouse", 19.99m, true),
            new(Guid.NewGuid(), "Monitor", 199.99m, false)
        };

        // LINQ filtering in memory (later this becomes SQL in EF Core)
        return all
            .Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
