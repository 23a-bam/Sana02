Console.WriteLine("Введiть 5 оцiнок студента (0-100):");
int sum = 0;
for (int i = 1; i <= 5; i++)
{
    int a = -1;
    do
    {
        Console.Write($"Оцiнка {i}: ");
        if (!int.TryParse(Console.ReadLine(), out a)) continue;
    } while (a < 0 || a > 100);
    sum += a;
}
// середнє не менше 50, якщо і тільки якщо сума не менше 250
if (sum >= 250) Console.WriteLine("Допущений до екзамену");
else Console.WriteLine("Не допущений до екзамену");
