using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Podaj pierwszą liczbę: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj drugą liczbę: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("1 - Dodawanie");
        Console.WriteLine("2 - Odejmowanie");
        Console.WriteLine("3 - Mnożenie");
        Console.WriteLine("4 - Dzielenie");
        Console.Write("Wybierz operację: ");
        string wybor = Console.ReadLine();

        if (wybor == "1")
        {
            Console.WriteLine("Wynik: " + (a + b));
        }
        else if (wybor == "2")
        {
            Console.WriteLine("Wynik: " + (a - b));
        }
        else if (wybor == "3")
        {
            Console.WriteLine("Wynik: " + (a * b));
        }
        else if (wybor == "4")
        {
            if (b == 0)
            {
                Console.WriteLine("Nie można dzielić przez zero!");
            }
            else
            {
                Console.WriteLine("Wynik: " + (a / b));
            }
        }
        else
        {
            Console.WriteLine("Nieprawidłowy wybór operacji.");
        }
    }
}
