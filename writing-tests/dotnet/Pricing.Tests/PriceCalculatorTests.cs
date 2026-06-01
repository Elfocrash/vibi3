using Xunit;

namespace Pricing.Tests;

public class PriceCalculatorTests
{
    // The test suite is intentionally empty. Add tests here as part of the
    // exercise. One starter test is included so the runner is wired up.

    [Fact]
    public void Total_with_zero_quantity_is_zero()
    {
        var sut = new PriceCalculator();
        Assert.Equal(0m, sut.Total(unitPriceMinor: 1000m, quantity: 0));
    }
}
