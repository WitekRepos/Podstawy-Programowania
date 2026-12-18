using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj 8 liczb całkowitych:");
        int[] liczby = new int[8];

        for (int i = 0; i < liczby.Length; i++)
        {
            liczby[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Tablica początkowa:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();

        int ostatnia = liczby[liczby.Length - 1];

        for (int i = liczby.Length - 1; i > 0; i--)
        {
            liczby[i] = liczby[i - 1];
        }

        liczby[0] = ostatnia;

        Console.WriteLine("Tablica po przesunięciu:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();
    }
}