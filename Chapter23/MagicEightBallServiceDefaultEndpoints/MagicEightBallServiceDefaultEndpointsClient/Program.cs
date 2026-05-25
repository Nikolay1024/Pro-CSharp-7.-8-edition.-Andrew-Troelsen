using System;

namespace MagicEightBallServiceDefaultEndpointsClient
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=> Задайте вопрос 8-Ball");

            using (var eightBallClient = new ServiceReference1.EightBallClient("BasicHttpBinding_IEightBall"))
            {
                Console.WriteLine($"Используемая привязка {eightBallClient.Endpoint.Binding.Name}");
                Console.Write("Твой вопрос: ");
                string question = Console.ReadLine();
                string answer = eightBallClient.ObtainAnswerToQuestion(question);
                Console.WriteLine("8-Ball говорит: {0}", answer);
            }

            using (var eightBallClient = new ServiceReference1.EightBallClient("NetTcpBinding_IEightBall"))
            {
                Console.WriteLine($"Используемая привязка {eightBallClient.Endpoint.Binding.Name}");
                Console.Write("Твой вопрос: ");
                string question = Console.ReadLine();
                string answer = eightBallClient.ObtainAnswerToQuestion(question);
                Console.WriteLine("8-Ball говорит: {0}", answer);
            }

            Console.ReadLine();
        }
    }
}
