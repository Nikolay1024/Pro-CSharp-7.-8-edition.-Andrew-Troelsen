using MathClient.ServiceReference1;
using System;
using System.Threading;

namespace MathClient
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=> Консольный клиент, обращающийся к Windows-службе MathService");
            using (var basicMathClient = new BasicMathClient())
            {
                basicMathClient.Open();
                //Суммировать числа в асинхронной манере с применением лямбда-выражения.
                IAsyncResult result = basicMathClient.BeginAdd(2, 3, ar =>
                {
                    Console.WriteLine("2 + 3 = {0}", basicMathClient.EndAdd(ar));
                },
                null);
                while (!result.IsCompleted)
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("Клиент работает и ожидает асинхронного завершения метода.");
                }
            }
            Console.ReadLine();
        }
    }
}
