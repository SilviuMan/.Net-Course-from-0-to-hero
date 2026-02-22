// ============================================================================
// LECTURE 1.7 TALK TRACK (Return a breakdown, not just a number)
// ----------------------------------------------------------------------------
// "In real apps we usually return a breakdown:
//  subtotal, discount, total — so the UI and receipts can show details."
// ============================================================================

namespace CleverShop.Core.Pricing;

public sealed record PriceBreakdown(decimal Subtotal, decimal Discount, decimal Total);
