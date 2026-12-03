Console.WriteLine("== Tiny Calculator ==");

Console.Write("Linker Operand: ");
int a = int.Parse(Console.ReadLine()!);
Console.Write("Rechter Operand: ");
int b = int.Parse(Console.ReadLine()!);

Console.WriteLine($"{a} + {b} = {a + b}");
