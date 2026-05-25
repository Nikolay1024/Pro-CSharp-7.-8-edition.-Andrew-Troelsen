using System.Windows;

namespace WpfPanelsApp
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

        private void btnOpenCanvasWindow_Click(object sender, RoutedEventArgs e)
        {
            var canvasWindow = new CanvasWindow() { Owner = this };
            canvasWindow.Show();
        }

        private void btnOpenWrapPanelWindow_Click(object sender, RoutedEventArgs e)
        {
            var wrapPanelWindow = new WrapPanelWindow() { Owner = this };
            wrapPanelWindow.Show();
        }

        private void btnOpenStackPanelWindow_Click(object sender, RoutedEventArgs e)
        {
            var stackPanelWindow = new StackPanelWindow() { Owner = this };
            stackPanelWindow.Show();
        }

        private void btnOpenGridWindow_Click(object sender, RoutedEventArgs e)
        {
            var gridWindow = new GridWindow() { Owner = this };
            gridWindow.Show();
        }

        private void btnOpenDockPanelWindow_Click(object sender, RoutedEventArgs e)
        {
            var dockPanelWindow = new DockPanelWindow() { Owner = this };
            dockPanelWindow.Show();
        }
    }
}
