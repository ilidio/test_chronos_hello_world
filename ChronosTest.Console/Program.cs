using ChronosTest.Console;

var calculator = new Calculator();
var sum = calculator.Add(5, 3);
var diff = calculator.Subtract(10, 4);
Console.WriteLine($"5 + 3 = {sum}");
Console.WriteLine($"10 - 4 = {diff}");
