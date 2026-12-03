Console.WriteLine("== Tiny Calculator ==");

int a, b;

while (true)
{
    Console.Write("Linker Operand: ");
    if (!int.TryParse(Console.ReadLine()!, out a))
    {
        Console.WriteLine("input must be a integer");
    }
    else break;
}

while (true)
{
    Console.Write("Rechter Operand: ");
    if (!int.TryParse(Console.ReadLine()!, out b))
    {
        Console.WriteLine("input must be a integer");
    }
    else break;
}

Console.WriteLine($"{a} + {b} = {a + b}");
