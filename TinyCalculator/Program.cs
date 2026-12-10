Console.WriteLine("== Tiny Calculator ==");

string left = "Linker Operand: ";
string right = "Rechter Operand: ";
string opmessage = "Wähle Grundrechenart (+,-,*,/): ";

char op = ReadOperation(opmessage);
int a = ReadWithColor(left);
int b;

while (true)
{
    b = ReadWithColor(right);

    if (op == '/' && b == 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Division durch 0 ist nicht erlaubt!");
        Console.ResetColor();
    }
    else
    {
        break;
    }
}

try
{
    checked
    {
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
    }
}
catch (OverflowException)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Fehler: Das Ergebnis liegt außerhalb des int-Wertebereichs!");
    Console.ResetColor();
}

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

char ReadOperation(string message)
{
    char op;
    while (true)
    {
        Console.Write(message);
        Console.ForegroundColor = ConsoleColor.Cyan;
        op = char.Parse(Console.ReadLine()!);
        if(op != '+' &&  op != '-' &&  op != '*' &&  op != '/')
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("input must be an operation");
            Console.ResetColor();
        }
        else
        {
            Console.ResetColor();
            break;
        }
    }
    return op;
}

