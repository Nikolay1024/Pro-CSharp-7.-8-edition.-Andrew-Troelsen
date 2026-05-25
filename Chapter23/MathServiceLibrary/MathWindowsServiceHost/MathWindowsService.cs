using MathServiceLibrary;
using System;
using System.ServiceModel;
using System.ServiceProcess;

namespace MathWindowsServiceHost
{
    public partial class MathWindowsService : ServiceBase
    {
        ServiceHost myHost;

        public MathWindowsService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            myHost?.Close();
            // Создать хост и указать URL для привязки HTTP.
            myHost = new ServiceHost(typeof(MathService), new Uri("http://localhost:8083/MathService"));

            // Указать ABC в коде.
            //var address = new Uri("http://localhost:8083/MathService");
            //var binding = new WSHttpBinding();
            //Type contract = typeof(IBasicMath);
            // Добавить эту конечную точку.
            //myHost.AddServiceEndpoint(contract, binding, address);

            // Выбрать стандартные конечные точки.
            myHost.AddDefaultEndpoints();
            
            // Открыть хост.
            myHost.Open();
        }

        protected override void OnStop()
        {
            // Остановить хост.
            myHost?.Close();
        }
    }
}
