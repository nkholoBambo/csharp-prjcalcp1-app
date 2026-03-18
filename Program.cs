using System.IO.Compression;

Console.WriteLine("Welcome to the Calculator P1 project\n Use the following signs to calculate two different digits of any value");
Console.WriteLine("Multiplication\t Division\t Addition\t Subtraction");
Console.WriteLine("*\t\t /\t\t +\t\t -\t\t");

Console.WriteLine("Enter 1st number:");
double x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter 2nd Number");
double y = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Choose operator sign");
string? opr8r = Console.ReadLine();
double result = 0;

if (opr8r == "*")
{
    result = x * y;
}

else if (opr8r == "/")
{
    result = x / y;
}

else if (opr8r == "+")
{
    result = x + y;
}

else if (opr8r == "-")
{
    result = x - y;
}

else
{
    Console.WriteLine("Invalid operator has been used");
    return;
}

Console.WriteLine("");
Console.WriteLine($"Answer: {result}");