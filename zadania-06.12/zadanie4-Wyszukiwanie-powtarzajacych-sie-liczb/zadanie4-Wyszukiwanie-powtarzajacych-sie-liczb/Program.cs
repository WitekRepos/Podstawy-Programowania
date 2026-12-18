using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj 12 liczb całkowitych:");
        int[] liczby = new int[12];

        for (int i = 0; i < liczby.Length; i++)
        {
            liczby[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Tablica:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();

        int rozne = 0;
        int pojedyncze = 0;
        int[] wystapienia = new int[liczby.Length];

        Console.WriteLine("Powtarzające się liczby:");

        for (int i = 0; i < liczby.Length; i++)
        {
            bool pierwsze = true;

            for (int j = 0; j < liczby.Length; j++)
            {
                if (liczby[i] == liczby[j])
                {
                    wystapienia[i]++;

                    if (j < i)
                    {
                        pierwsze = false;
                    }
                }
            }

            if (pierwsze)
            {
                rozne++;

                if (wystapienia[i] > 1)
                {
                    Console.WriteLine(liczby[i] + " - " + wystapienia[i] + " razy");
                }
                else
                {
                    pojedyncze++;
                }
            }
        }

        if (rozne == liczby.Length)
        {
            Console.WriteLine("Brak");
        }

        Console.WriteLine("Liczba różnych wartości: " + rozne);
        Console.WriteLine("Liczba wartości występujących raz: " + pojedyncze);

        int[] unikalne = new int[pojedyncze];
        int indeks = 0;

        for (int i = 0; i < liczby.Length; i++)
        {
            if (wystapienia[i] == 1)
            {
                unikalne[indeks] = liczby[i];
                indeks++;
            }
        }

        Console.WriteLine("Liczby występujące tylko raz:");

        for (int i = 0; i < unikalne.Length; i++)
        {
            Console.Write(unikalne[i] + " ");
        }

        Console.WriteLine();
    }
}