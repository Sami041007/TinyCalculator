Console.WriteLine("== Tiny Calculator ==");

int a, b;

while (true)
{
    Console.Write("Linker Operand: ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    if (!int.TryParse(Console.ReadLine()!, out a))
    {
        Console.WriteLine("input must be a integer");
    }
    else
    {
        Console.ResetColor();
        break;
    }
}

while (true)
{
    Console.Write("Rechter Operand: ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    if (!int.TryParse(Console.ReadLine()!, out b))
    {
        Console.ResetColor();
        Console.WriteLine("input must be a integer");
    }
    else 
    {
        Console.ResetColor();
        break; 
    }
}

Console.WriteLine($"{a} + {b} = {a + b}");
