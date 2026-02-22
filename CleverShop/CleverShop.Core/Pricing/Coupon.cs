// ============================================================================
// LECTURE 1.7 TALK TRACK (Coupons)
// ----------------------------------------------------------------------------
// "Coupons are a great example of rules that change.
//  We model them cleanly so we can test them easily."
//
// "We’ll support two simple types:
//   - Percent: 10% off
//   - Fixed: 20 currency units off"
// ============================================================================

namespace CleverShop.Core.Pricing;

public enum CouponType
{
    Percent,
    Fixed
}

public sealed record Coupon(CouponType Type, decimal Amount);
