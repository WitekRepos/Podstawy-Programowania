using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Podaj N: ");
        int n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();

        Console.Write("Podzielne przez 3: ");
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();

        Console.Write("Podzielne przez 5: ");
        for (int i = 1; i <= n; i++)
        {
            if (i % 5 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();

        Console.Write("Podzielne przez 3 i 5: ");
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }
}
