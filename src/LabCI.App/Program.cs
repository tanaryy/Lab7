using LabCI.Library;

var calc = new Calculator();

Console.WriteLine($"2 + 3 = {calc.Add(2, 3)}");
Console.WriteLine($"10 - 4 = {calc.Subtract(10, 4)}");
Console.WriteLine($"6 * 7 = {calc.Multiply(6, 7)}");
Console.WriteLine($"9 / 3 = {calc.Divide(9, 3)}");
Console.WriteLine($"17 простое? {calc.IsPrime(17)}");
