using MagicEightBallServiceDefaultEndpointsLib;
using System;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace MagicEightBallServiceDefaultEndpointsHost
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=> Консольный WCF-хост (Использование стандартных конечных точек)");
            using (var serviceHost = new ServiceHost(typeof(MagicEightBallServiceDefaultEndpoints)))
            {
                // Открыть хост и начать прослушивание входящих сообщений.
                serviceHost.Open();
                DisplayHostInfo(serviceHost);
                Console.WriteLine("Служба готова к работе.");
                Console.WriteLine("Нажмите Enter для остановки службы.");
                Console.ReadLine();
            }
        }

        static void DisplayHostInfo(ServiceHost serviceHost)
        {
            Console.WriteLine("-> Информация о хосте");
            string baseAddresses = serviceHost.BaseAddresses.Aggregate("", (accumStr, uri) => accumStr + "\n" + uri.OriginalString);
            Console.WriteLine($"BaseAddresses: {baseAddresses}");
            Console.WriteLine($"State: {serviceHost.State}");
            Console.WriteLine();

            Console.WriteLine("Endpoints");
            foreach (ServiceEndpoint serviceEndpoint in serviceHost.Description.Endpoints)
            {
                Console.WriteLine();
                Console.WriteLine($"Address (aдрес): {serviceEndpoint.Address}");
                Console.WriteLine($"Binding (привязка): {serviceEndpoint.Binding.Name}");
                Console.WriteLine($"OpenTimeout: {serviceEndpoint.Binding.OpenTimeout}");
                Console.WriteLine($"CloseTimeout: {serviceEndpoint.Binding.CloseTimeout}");
                Console.WriteLine($"Contract (контракт): {serviceEndpoint.Contract.Name}");
            }
            Console.WriteLine();
        }
    }
}
