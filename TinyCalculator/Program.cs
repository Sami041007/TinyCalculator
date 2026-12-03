Console.WriteLine("== Tiny Calculator ==");

int a, b;

Console.Write("Linker Operand: ");
a = ReadWithColor();
Console.Write("Rechter Operand: ");
b = ReadWithColor();


Console.WriteLine($"{a} + {b} = {a + b}");

int ReadWithColor()
{
    int num;
    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        if (!int.TryParse(Console.ReadLine()!, out num))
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
    return num;
}