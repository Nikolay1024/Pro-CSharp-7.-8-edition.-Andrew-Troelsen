using System.Windows;
using System.Windows.Media;

namespace ObjectResourcesApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Получить кисть и внести изменение.
            // var radialGradientBrush = (RadialGradientBrush)Resources["ButtonBackground"];
            object buttonBackground = TryFindResource("ButtonBackground");
            if (buttonBackground == null || !(buttonBackground is RadialGradientBrush))
                return;
            var radialGradientBrush = (RadialGradientBrush)buttonBackground;
            radialGradientBrush.GradientStops[1] = new GradientStop(Colors.Black, 0.0);
        }

        void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Поместить в ячейку ButtonBackground совершенно новую кисть.
            Resources["ButtonBackground"] = new SolidColorBrush(Colors.Red);
        }
    }
}
