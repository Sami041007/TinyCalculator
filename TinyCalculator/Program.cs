Console.WriteLine("== Tiny Calculator ==");

int a, b;

string left = "Linker Operand: ";
string right = "Rechter Operand: ";

a = ReadWithColor(left);
b = ReadWithColor(right);


Console.WriteLine($"{a} + {b} = {a + b}");

int ReadWithColor(string text)
{
    int num;
    while (true)
    {
        Console.Write(text);
        Console.ForegroundColor = ConsoleColor.Cyan;
        if (!int.TryParse(Console.ReadLine()!, out num))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("input must be a integer");
            Console.ResetColor();
        }
        else
        {
            Console.ResetColor();
            break;
        }
    }
    return num;
}