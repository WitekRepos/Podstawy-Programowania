using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj 16 liczb całkowitych:");

        int[,] liczby = new int[4, 4];

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                liczby[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        long suma = 0;
        long[] wiersze = new long[4];
        long[] kolumny = new long[4];

        int najwieksza = liczby[0, 0];
        int parzyste = 0;
        int nieparzyste = 0;

        Console.WriteLine("Tablica:");

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                int liczba = liczby[i, j];

                Console.Write(liczba.ToString().PadLeft(12));

                suma = suma + liczba;
                wiersze[i] = wiersze[i] + liczba;
                kolumny[j] = kolumny[j] + liczba;

                if (liczba > najwieksza)
                {
                    najwieksza = liczba;
                }

                if (liczba % 2 == 0)
                {
                    parzyste++;
                }
                else
                {
                    nieparzyste++;
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine("Suma wszystkich elementów: " + suma);

        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine("Suma wiersza " + (i + 1) + ": " + wiersze[i]);
        }

        for (int j = 0; j < 4; j++)
        {
            Console.WriteLine("Suma kolumny " + (j + 1) + ": " + kolumny[j]);
        }

        Console.WriteLine("Największy element: " + najwieksza);
        Console.WriteLine("Liczby parzyste: " + parzyste);
        Console.WriteLine("Liczby nieparzyste: " + nieparzyste);
    }
}