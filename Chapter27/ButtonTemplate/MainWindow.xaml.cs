using System.Windows;

namespace ButtonTemplate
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

        void Button1_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Нажата кнопка!");
        }
    }
}
