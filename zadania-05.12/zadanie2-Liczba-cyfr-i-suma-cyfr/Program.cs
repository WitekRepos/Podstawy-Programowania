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

        int liczbacyfr = 0;
        int sumacyfr = 0;

        while (liczba > 0)
        {
            int cyfra = liczba % 10;
            sumacyfr = sumacyfr + cyfra;
            liczbacyfr++;
            liczba = liczba / 10;
        }

        Console.WriteLine();
        Console.WriteLine("Liczba cyfr: " + liczbacyfr);
        Console.WriteLine("Suma cyfr: " + sumacyfr);
    }
}
