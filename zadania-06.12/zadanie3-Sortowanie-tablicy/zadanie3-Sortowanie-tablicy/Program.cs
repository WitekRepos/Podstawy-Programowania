using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj 10 liczb całkowitych:");
        int[] liczby = new int[10];

        for (int i = 0; i < liczby.Length; i++)
        {
            liczby[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Tablica przed sortowaniem:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();

        for (int i = 0; i < liczby.Length - 1; i++)
        {
            for (int j = 0; j < liczby.Length - 1 - i; j++)
            {
                if (liczby[j] > liczby[j + 1])
                {
                    int pomocnicza = liczby[j];
                    liczby[j] = liczby[j + 1];
                    liczby[j + 1] = pomocnicza;
                }
            }
        }

        Console.WriteLine("Tablica po sortowaniu rosnącym:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();

        for (int i = 0; i < liczby.Length - 1; i++)
        {
            for (int j = 0; j < liczby.Length - 1 - i; j++)
            {
                if (liczby[j] < liczby[j + 1])
                {
                    int pomocnicza = liczby[j];
                    liczby[j] = liczby[j + 1];
                    liczby[j + 1] = pomocnicza;
                }
            }
        }

        Console.WriteLine("Tablica po sortowaniu malejącym:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();
    }
}