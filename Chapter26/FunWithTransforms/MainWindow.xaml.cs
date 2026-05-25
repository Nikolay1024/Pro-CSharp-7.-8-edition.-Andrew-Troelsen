using System.Windows;
using System.Windows.Media;

namespace FunWithTransforms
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

        void SkewButton_Click(object sender, RoutedEventArgs e)
        {
            Canvas1.LayoutTransform = new SkewTransform(40, -20);
        }

        void RotateButton_Click(object sender, RoutedEventArgs e)
        {
            Canvas1.LayoutTransform = new RotateTransform(180);
        }

        void FlipButton_Click(object sender, RoutedEventArgs e)
        {
            Canvas1.LayoutTransform = new ScaleTransform(-1, 1);
        }
    }
}
