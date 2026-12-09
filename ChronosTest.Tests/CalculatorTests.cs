using ChronosTest.Console;

namespace ChronosTest.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-4, 4, 0)]
    [InlineData(0, 0, 0)]
    public void Add_Integers_ReturnsSum(int a, int b, int expected)
    {
        Assert.Equal(expected, _calculator.Add(a, b));
    }

    [Theory]
    [InlineData(1.5, 2.5, 4.0)]
    [InlineData(-0.5, 0.25, -0.25)]
    [InlineData(0.0, 0.0, 0.0)]
    public void Add_Doubles_ReturnsSum(double a, double b, double expected)
    {
        Assert.Equal(expected, _calculator.Add(a, b), 10);
    }

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(0, 5, -5)]
    [InlineData(-3, -3, 0)]
    public void Subtract_ReturnsDifference(int a, int b, int expected)
    {
        Assert.Equal(expected, _calculator.Subtract(a, b));
    }

    [Theory]
    [InlineData(4, 5, 20)]
    [InlineData(-2, 3, -6)]
    [InlineData(7, 0, 0)]
    public void Multiply_ReturnsProduct(int a, int b, int expected)
    {
        Assert.Equal(expected, _calculator.Multiply(a, b));
    }

    [Theory]
    [InlineData(2.0, 3.0, 8.0)]
    [InlineData(5.0, 0.0, 1.0)]
    [InlineData(9.0, 0.5, 3.0)]
    [InlineData(2.0, -1.0, 0.5)]
    public void Power_ReturnsXRaisedToY(double x, double y, double expected)
    {
        Assert.Equal(expected, _calculator.Power(x, y), 10);
    }
}
