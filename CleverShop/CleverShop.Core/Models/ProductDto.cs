// ============================================================================
// LECTURE 1.1 TALK TRACK (read this while recording)
// ----------------------------------------------------------------------------
// "We need a clean way to represent data in a web app. In real projects, we
//  almost never expose database entities directly. Instead, we use DTOs
//  (Data Transfer Objects) for requests and responses."
//
// "A record is perfect for DTOs because it’s immutable by default and it’s
//  designed to represent 'data'. It also gives us value-like equality,
//  which is super useful in tests and comparisons."
//
// "This ProductDto is our example 'shape of data' used across the module.
//  Later in the course, you’ll see DTOs returned from APIs and mapped from
//  database entities."
// ============================================================================

namespace CleverShop.Core.Models;

// record = data-focused type (great for DTOs).
// sealed = small performance win + prevents inheritance (simplifies design).
public sealed record ProductDto(
    Guid Id,
    string Name,
    decimal Price,
    bool InStock
);
