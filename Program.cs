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

  // TASK 2
        Console.WriteLine("Task 2: Enter a and n");

        double a2 = double.Parse(Console.ReadLine()!);
        int n2 = int.Parse(Console.ReadLine()!);

        double sum2 = 1;
        double b2 = 1;

        for (int i2 = 1; i2 <= n2; i2++)
        {
            b2 = b2 * a2;
            sum2 = sum2 + b2;
        }

        Console.WriteLine("Sum = " + sum2);


        // TASK 3
        Console.WriteLine("Task 3: Enter numbers");

        int sum3 = 0;
        int num3;
        int old3 = -1;

        while (true)
        {
            num3 = int.Parse(Console.ReadLine()!);

            if (num3 == 0 && old3 == 0)
            {
                break;
            }

            sum3 = sum3 + num3;
            old3 = num3;
        }

        Console.WriteLine("Sum = " + sum3);


        // TASK 4
        Console.WriteLine("Task 4: Enter array size");

        int n4 = int.Parse(Console.ReadLine()!);

        int[] arr4 = new int[n4];

        for (int i4 = 0; i4 < n4; i4++)
        {
            arr4[i4] = int.Parse(Console.ReadLine()!);
        }

        bool check4 = false;

        for (int i4 = 0; i4 < n4 - 1; i4++)
        {
            if ((arr4[i4] > 0 && arr4[i4 + 1] > 0) ||
                (arr4[i4] < 0 && arr4[i4 + 1] < 0))
            {
                check4 = true;
            }
        }

        if (check4)
        {
            Console.WriteLine("YES");
        }
        else
        {
            Console.WriteLine("NO");
        }
    

