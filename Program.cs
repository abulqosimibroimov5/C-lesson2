//Zadacha1
int max = int.MinValue;
while (true)
{
    int a = int.Parse(Console.ReadLine());

    if (a == 0)
    {
        break;
    }

    if (a > max)
    {
        max = a;
    }
}
Console.Write(max);

