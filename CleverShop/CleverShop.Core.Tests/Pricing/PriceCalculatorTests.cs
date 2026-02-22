// ============================================================================
// LECTURE 1.7 TALK TRACK (Unit Tests)
// ----------------------------------------------------------------------------
// "We test business logic because bugs here cost money."
// "Unit tests should be fast, deterministic, and easy to read."
//
// "These tests prove:
//  - totals are correct
//  - percent coupon works
//  - discount is capped (never exceeds subtotal)"
//
// "Later in the course, CI/CD will run these tests and block deployment
//  if they fail."
// ============================================================================

using FluentAssertions;
using CleverShop.Core.Pricing;

namespace CleverShop.Core.Tests.Pricing;

public class PriceCalculatorTests
{
    [Fact]
    public void Calculates_total_without_coupon()
    {
        // Arrange
        var calc = new PriceCalculator();
        var items = new List<CartItem>
        {
            new(Guid.NewGuid(), 10m, 2), // 20
            new(Guid.NewGuid(), 5m, 1)   // 5
        };

        // Act
        var result = calc.Calculate(items, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Subtotal.Should().Be(25m);
        result.Value.Discount.Should().Be(0m);
        result.Value.Total.Should().Be(25m);
    }

    [Fact]
    public void Applies_percent_coupon()
    {
        var calc = new PriceCalculator();
        var items = new List<CartItem> { new(Guid.NewGuid(), 100m, 1) };

        var result = calc.Calculate(items, new Coupon(CouponType.Percent, 10m));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Discount.Should().Be(10m);
        result.Value.Total.Should().Be(90m);
    }

    [Fact]
    public void Discount_never_exceeds_subtotal()
    {
        var calc = new PriceCalculator();
        var items = new List<CartItem> { new(Guid.NewGuid(), 50m, 1) };

        var result = calc.Calculate(items, new Coupon(CouponType.Fixed, 100m));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Discount.Should().Be(50m);
        result.Value.Total.Should().Be(0m);
    }
}
