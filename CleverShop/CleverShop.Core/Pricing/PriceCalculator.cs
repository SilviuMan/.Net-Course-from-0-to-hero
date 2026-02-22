// ============================================================================
// LECTURE 1.7 TALK TRACK (Pricing Engine + why tests matter)
// ----------------------------------------------------------------------------
// "This is the kind of code you MUST test.
//  It’s business logic: small changes can cause real money issues."
//
// "Notice we return Result<PriceBreakdown> instead of throwing exceptions.
//  Empty cart or invalid quantity are expected user mistakes,
//  not system failures."
//
// "We also clamp discount so it can never go below 0 or above subtotal.
//  This avoids negative totals and prevents bugs."
// ============================================================================

using CleverShop.Core.Common;

namespace CleverShop.Core.Pricing;

public sealed class PriceCalculator
{
    public Result<PriceBreakdown> Calculate(IReadOnlyList<CartItem> items, Coupon? coupon)
    {
        // Expected validation problems => Result.Fail
        if (items.Count == 0)
            return Result<PriceBreakdown>.Fail("Cart is empty.");

        if (items.Any(i => i.Quantity <= 0))
            return Result<PriceBreakdown>.Fail("Invalid quantity. Quantity must be greater than 0.");

        // Subtotal = sum of (price * quantity)
        var subtotal = items.Sum(i => i.UnitPrice * i.Quantity);

        // Compute discount based on coupon type
        var discount = coupon switch
        {
            null => 0m,

            // Percent discount example: 10 => subtotal * 0.10
            { Type: CouponType.Percent } => Math.Round(subtotal * (coupon.Amount / 100m), 2),

            // Fixed discount example: 20 => subtract 20
            { Type: CouponType.Fixed } => coupon.Amount,

            _ => 0m
        };

        // Defensive rules:
        // - discount should never be negative
        // - discount should never exceed subtotal
        if (discount < 0) discount = 0;
        if (discount > subtotal) discount = subtotal;

        var total = subtotal - discount;

        return Result<PriceBreakdown>.Ok(new PriceBreakdown(subtotal, discount, total));
    }
}
