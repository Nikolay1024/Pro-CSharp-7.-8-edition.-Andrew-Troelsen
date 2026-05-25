using System.ServiceProcess;

namespace MathWindowsServiceHost
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        static void Main()
        {
            var servicesToRun = new ServiceBase[] { new MathWindowsService() };
            ServiceBase.Run(servicesToRun);
        }
    }
}
