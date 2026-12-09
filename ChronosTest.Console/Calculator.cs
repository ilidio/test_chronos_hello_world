namespace ChronosTest.Console;

public class Calculator
{
    /// <summary>
    /// Adds two integers together.
    /// </summary>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The sum of a and b.</returns>
    public double Add(double a, double b) {
        return a + b;
    }

    public int Add(int a, int b)
    {
        System.Console.WriteLine($"Adding {a} and {b}");
        return a + b;
    }

    public int Subtract(int a, int b)
    {
        return a - b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public double Power(double x, double y)
    {
        return Math.Pow(x, y);
    }
}
