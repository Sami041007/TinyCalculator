Console.WriteLine("== Tiny Calculator ==");

Console.Write("Linker Operand: ");
int.TryParse(Console.ReadLine()!, out int a);
Console.Write("Rechter Operand: ");
int.TryParse(Console.ReadLine()!, out int b);

Console.WriteLine($"{a} + {b} = {a + b}");
