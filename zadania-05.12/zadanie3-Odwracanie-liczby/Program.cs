using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Podaj liczbę: ");
        int liczba = Convert.ToInt32(Console.ReadLine());

        if (liczba <= 0)
        {
            Console.WriteLine("Podaj liczbę dodatnią.");
            return;
        }

        Console.WriteLine();
        Console.Write("Liczba odwrotna: ");
        while (liczba > 0)
        {
            int cyfra = liczba % 10;
            Console.Write(cyfra);
            liczba = liczba / 10;
        }
        Console.WriteLine();
    }
}
