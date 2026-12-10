Console.WriteLine("== Tiny Calculator ==");

int a, b;

Console.Write("Wähle Grundrechenart (+,-,*,\\): ");
char op = ReadOperation();
Console.Write("Linker Operand: ");
a = ReadWithColor();
Console.Write("Rechter Operand: ");
b = ReadWithColor();

switch (op)
{
    case '+':
        Console.WriteLine($"{a} + {b} = {a + b}");
        break;
    case '-':
        Console.WriteLine($"{a} - {b} = {a - b}");
        break;
    case '*':
        Console.WriteLine($"{a} * {b} = {a * b}");
        break;
    case '/':
        Console.WriteLine($"{a} / {b} = {a / b}");
        break;
}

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

char ReadOperation()
{
    char op;
    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        op = char.Parse(Console.ReadLine()!);
        if(op != '+' &&  op != '-' &&  op != '*' &&  op != '/')
        {
            Console.WriteLine("input must be an operation");
        }
        else
        {
            Console.ResetColor();
            break;
        }
    }
    return op;
}

