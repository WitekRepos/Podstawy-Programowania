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

        Console.WriteLine("Tablica:");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.Write(liczby[i] + " ");
        }

        Console.WriteLine();

        long suma = 0;
        int najmniejsza = liczby[0];
        int najwieksza = liczby[0];
        int indeks = 0;

        for (int i = 0; i < liczby.Length; i++)
        {
            suma = suma + liczby[i];

            if (liczby[i] > najwieksza)
            {
                najwieksza = liczby[i];
                indeks = i;
            }

            if (liczby[i] < najmniejsza)
            {
                najmniejsza = liczby[i];
            }
        }

        double srednia = (double)suma / liczby.Length;

        Console.WriteLine("Suma: " + suma);
        Console.WriteLine("Średnia: " + srednia);
        Console.WriteLine("Największa liczba: " + najwieksza);
        Console.WriteLine("Najmniejsza liczba: " + najmniejsza);
        Console.WriteLine("Indeks największej liczby: " + indeks);

        Console.WriteLine("Liczby większe od średniej:");

        for (int i = 0; i < liczby.Length; i++)
        {
            if (liczby[i] > srednia)
            {
                Console.Write(liczby[i] + " ");
            }
        }

        Console.WriteLine();
    }
}