// ============================================================================
// LECTURE 1.4 TALK TRACK (Exceptions vs Results)
// ----------------------------------------------------------------------------
// "Rule of thumb:
//   - Expected failures (validation/business rules) => Result<T>
//   - Unexpected failures (bugs, broken invariants, system down) => Exceptions"
//
// "This DomainException is for 'this should never happen' situations.
//  Later, our middleware will catch exceptions and convert them to safe,
//  consistent API responses."
// ============================================================================

namespace CleverShop.Core.Common;

// DomainException: use when something is fundamentally wrong
// (invalid state, bug, corrupted invariant).
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
