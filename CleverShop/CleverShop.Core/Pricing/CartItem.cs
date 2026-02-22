// ============================================================================
// LECTURE 1.7 TALK TRACK (Mini-lab: Pricing Engine)
// ----------------------------------------------------------------------------
// "We’re building business logic — the kind companies pay for.
//  Controllers and UI are just delivery. Business rules are the product."
//
// "CartItem is a small, explicit model for pricing.
//  It’s separate from ProductDto on purpose:
//   - ProductDto is UI/API data
//   - CartItem is domain/business data for calculations"
// ============================================================================

namespace CleverShop.Core.Pricing;

public sealed record CartItem(Guid ProductId, decimal UnitPrice, int Quantity);
