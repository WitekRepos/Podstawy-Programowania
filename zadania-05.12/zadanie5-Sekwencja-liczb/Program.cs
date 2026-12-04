using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Podaj N: ");
        int n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();

        for (int i = 1; i <= n; i++)
        {
            int kwadrat = i * i;
            Console.WriteLine(i + " - kwadrat: " + kwadrat);
        }
    }
}
