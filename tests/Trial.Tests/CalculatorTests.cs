using Trial.App;
using Trial.Payments;

namespace Trial.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_returns_the_sum() => Assert.Equal(5, Calculator.Add(2, 3));

    [Fact]
    public void Subtract_returns_the_difference() => Assert.Equal(-1, Calculator.Subtract(2, 3));

    [Fact]
    public void Multiply_returns_the_product() => Assert.Equal(-6, Calculator.Multiply(-2, 3));

    [Fact]
    public void Card_fee_is_2_9_percent_plus_30_cents() => Assert.Equal(320L, Fees.CardFeeCents(10_000));
}
