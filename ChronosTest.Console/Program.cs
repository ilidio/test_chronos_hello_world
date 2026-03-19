using ChronosTest.Console;

var calculator = new Calculator();
var sum = calculator.Add(5, 3);
var diff = calculator.Subtract(10, 4);
Console.WriteLine($"5 + 3 = {sum}");
Console.WriteLine($"10 - 4 = {diff}");
var product = calculator.Multiply(4, 5);
Console.WriteLine($"4 * 5 = {product}");
var quotient = calculator.Divide(20, 4);
Console.WriteLine($"20 / 4 = {quotient}");
