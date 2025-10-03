using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Thread clockThread = new Thread(() =>
        {
            while (true)
            {
                Console.WriteLine($"Saat: {DateTime.Now:T}");
                Thread.Sleep(1000);
            }
        });

        Thread loadingThread = new Thread(() =>
        {
            string[] dots = { ".", "..", "...", "...." };
            int i = 0;
            while (true)
            {
                Console.WriteLine("Loading" + dots[i % dots.Length]);
                i++;
                Thread.Sleep(500);
            }
        });

        Thread inputThread = new Thread(() =>
        {
            while (true)
            {
                Console.Write("Input: ");
                string? input = Console.ReadLine();
                Console.WriteLine($"Your input: {input}");
            }
        });

        clockThread.Start();
        loadingThread.Start();
        inputThread.Start();

        clockThread.Join();
        loadingThread.Join();
        inputThread.Join();
    }
}