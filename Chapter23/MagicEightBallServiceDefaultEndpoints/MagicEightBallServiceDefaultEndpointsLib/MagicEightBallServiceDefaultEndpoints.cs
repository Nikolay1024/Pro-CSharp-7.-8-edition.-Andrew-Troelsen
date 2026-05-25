using System;

namespace MagicEightBallServiceDefaultEndpointsLib
{
    public class MagicEightBallServiceDefaultEndpoints : IEightBall
    {
        // Просто для отображения на хосте.
        public MagicEightBallServiceDefaultEndpoints()
        {
            Console.WriteLine("8-Ball ожидает твоего вопроса...");
        }
        public string ObtainAnswerToQuestion(string userQuestion)
        {
            string[] answers = { "Будущее неопределенно", "Да", "Нет", "Туманно", "Спросите позже", "Определенно" };
            // Возвратить случайный ответ.
            var random = new Random();
            return answers[random.Next(answers.Length)];
        }
    }
}
