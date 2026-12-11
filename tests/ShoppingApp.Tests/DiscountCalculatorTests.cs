using ShoppingApp;

namespace ShoppingApp.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void CalculateFinalPrice_WithTenPercentDiscount_ReturnsNineHundred()
    {
        decimal result = _calculator.CalculateFinalPrice(1000m, 10m);

        Assert.Equal(900m, result);
    }

    [Fact]
    public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
    {
        decimal result = _calculator.CalculateFinalPrice(1000m, 0m);

        Assert.Equal(1000m, result);
    }

    [Fact]
    public void CalculateFinalPrice_WithDiscountGreaterThanOneHundred_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateFinalPrice(1000m, 120m));
    }

    [Fact]
    public void CalculateFinalPrice_WithNegativeOriginalPrice_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateFinalPrice(-100m, 10m));
    }
}
