Console.Write("Введiть число вiд 0 до 9: ");
int a = int.Parse(Console.ReadLine());
string s = "";
switch (a)
{
    case 0: s = "нуль"; break;
    case 1: s = "один"; break;
    case 2: s = "два"; break;
    case 3: s = "три"; break;
    case 4: s = "чотири"; break;
    case 5: s = "п’ять"; break;
    case 6: s = "шiсть"; break;
    case 7: s = "сiм"; break;
    case 8: s = "вiсiм"; break;
    case 9: s = "дев’ять"; break;
    default: s = "помилка"; break;
}
Console.WriteLine(s);