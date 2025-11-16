double a, b, c;
Console.Write("a = ");
a = double.Parse(Console.ReadLine());
Console.Write("b = ");
b = double.Parse(Console.ReadLine());
Console.Write("c = ");
c = double.Parse(Console.ReadLine());

if (a == 0) Console.WriteLine("Рiвняння не квадратне!");
else
{
    double d = b * b - 4 * a * c;
    Console.WriteLine($"D = {d}");
    if (d > 0)
    {
        double x1 = (-b - Math.Sqrt(d)) / (2 * a);
        double x2 = (-b + Math.Sqrt(d)) / (2 * a);
        Console.WriteLine($"x1 = {x1}, x2 = {x2}");
    }
    if (d == 0)
    {
        double x = -b / (2 * a);
        Console.WriteLine($"x = {x}");
    }
    if (d < 0)
    {
        Console.WriteLine("Коренiв нема");
    }
}