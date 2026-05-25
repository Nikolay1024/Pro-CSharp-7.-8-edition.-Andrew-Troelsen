using System.ServiceModel;

namespace MagicEightBallServiceLib
{
    [ServiceContract(Namespace = "http://my-company.com")]
    public interface IEightBall
    {
        // Задайте вопрос, получите ответ!
        [OperationContract(IsInitiating = true)]
        string ObtainAnswerToQuestion(string userQuestion);
    }
}
