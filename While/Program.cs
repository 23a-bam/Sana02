
Console.Write("Введiть n: ");
int n = int.Parse(Console.ReadLine());

double a = 0, b = 0;
long c = 0;
int i = 1;

bool minus = true;
while (i <= n)
{
    if (minus) a -= 1.0 / (2 * i + 1);
    else a += 1.0 / (2 * i + 1);
    minus = !minus;
    i++;
}
Console.WriteLine($"a = {a}");
i = 1;
while (i <= n)
{
    b += 1 + 1.0 / (i * i);
    i++;
}
Console.WriteLine($"b = {b}");
i = 1;
while(i <= n)
{
    int m = i;
    long fact = 1;
    while (m > 1)
    {
        fact *= m;
        m--;
    }
    c += fact;
    i++;
}
Console.WriteLine($"c = {c}");
