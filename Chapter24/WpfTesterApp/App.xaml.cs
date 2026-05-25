using System;
using System.Windows;

namespace WpfTesterApp
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            Current.Properties["GodMode"] = false;
            // Проверить входные аргументы командной строки на предмет наличия флага /GodMode.
            foreach (string arg in e.Args)
            {
                if (arg.Equals("/GodMode", StringComparison.OrdinalIgnoreCase))
                {
                    Current.Properties["GodMode"] = true;
                    break;
                }
            }
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {

        }
    }
}
