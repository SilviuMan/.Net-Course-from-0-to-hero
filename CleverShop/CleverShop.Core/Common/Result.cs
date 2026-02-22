// ============================================================================
// LECTURE 1.2 TALK TRACK (Generics + Result<T>)
// ----------------------------------------------------------------------------
// "Generics are the reason .NET collections and tasks are so powerful.
//  List<T>, Task<T>, Dictionary<TKey,TValue> — these are everywhere."
//
// "In real apps, not every failure should be an exception.
//  Example: 'coupon invalid' or 'quantity is negative' is an expected
//  business rule failure."
//
// "Result<T> is a clean pattern: it returns either a success value OR
//  a failure error message in a predictable way."
//
// "Later, this helps API endpoints return consistent responses without
//  throwing exceptions for normal validation problems."
// ============================================================================

namespace CleverShop.Core.Common;

// Result<T> = generic wrapper that represents either success or failure.
// - IsSuccess tells you if the operation succeeded.
// - Value holds the result data on success.
// - Error holds a human-readable message on failure.
//
// Note: For teaching, this is intentionally simple.
// In big systems you might add ErrorCodes, ValidationErrors, etc.
public sealed record Result<T>(bool IsSuccess, T? Value, string? Error)
{
    // Factory method: success case
    public static Result<T> Ok(T value) => new(true, value, null);

    // Factory method: failure case
    public static Result<T> Fail(string error) => new(false, default, error);
}
