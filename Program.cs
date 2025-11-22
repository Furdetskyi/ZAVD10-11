using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Thread t0 = new Thread(PrintRandomDoubles);
        Thread t1 = new Thread(PrintSlashes);

        t0.Start();
        t1.Start();

        t0.Join();
        t1.Join();

        Console.WriteLine("\nГотово!");
    }

    // Потік Т0
    static void PrintRandomDoubles()
    {
        Random rnd = new Random();
        Console.WriteLine("Потік T0:");
        for (int i = 0; i < 50; i++)
        {
            double num = rnd.NextDouble() * 100; // Випадкове дробове число
            Console.Write($"{num:F3} ");
            Thread.Sleep(10);
        }
        Console.WriteLine();
    }

    // Потік Т1
    static void PrintSlashes()
    {
        Console.WriteLine("Потік T1:");
        for (int i = 0; i < 20; i++)
        {
            Console.Write("\\");
            Thread.Sleep(10);
        }
        Console.WriteLine();
    }
}
