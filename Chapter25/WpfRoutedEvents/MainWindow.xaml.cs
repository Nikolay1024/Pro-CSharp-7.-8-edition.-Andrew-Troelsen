using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfRoutedEvents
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

        void btnRoutedBubblingEvent_Click(object sender, RoutedEventArgs e)
        {
            // Инициировалось МАРШРУТИЗИРУЕМОЕ событие Click типа делегата RoutedEventHandler<RoutedEventArgs>,
            // которое всплыло (распространилось) от нажатого элемента (Ellipse => Canvas => StackPanel)
            // до элемента с обработчиком (Button).
            // Такое событие, которое высплывает вверх по дереву объектов XAML, называют ПУЗЫРЬКОВЫМ.
            MessageBox.Show($"Нажата кнопка {(sender as Button).Name}!");
        }

        void btnContinueBubbling_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Нажата кнопка {(sender as Button).Name}!");
        }
        void outerEllipse2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (innerEllipse2.Fill == Brushes.Yellow)
                innerEllipse2.Fill = Brushes.Red;
            else
                innerEllipse2.Fill = Brushes.Yellow;
        }

        void btnHaltBubbling_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Нажата кнопка {(sender as Button).Name}!");
        }
        void outerEllipse3_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (innerEllipse3.Fill == Brushes.Yellow)
                innerEllipse3.Fill = Brushes.Red;
            else
                innerEllipse3.Fill = Brushes.Yellow;
            // Остановить пузырьковое распространение.
            e.Handled = true;
        }

        void btnHaltTunneling_PreviewMouseDown(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Нажата кнопка {(sender as Button).Name}!");
            // Остановить туннельное распространение.
            e.Handled = true;
        }
        void outerEllipse4_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (innerEllipse3.Fill == Brushes.Yellow)
                innerEllipse3.Fill = Brushes.Red;
            else
                innerEllipse3.Fill = Brushes.Yellow;
        }

        void AddEventInfo(object sender, RoutedEventArgs e)
        {
            tbxRoutedTunnelingEvent.Text += string.Format("Объект {0} событие {1} вид {2}.\n",
                (sender as FrameworkElement).Name, e.RoutedEvent.Name, e.RoutedEvent.RoutingStrategy);
        }
        void btnRoutedTunnelingEvent_PreviewMouseDown(object sender, RoutedEventArgs e)
        {
            AddEventInfo(sender, e);
        }
        void btnRoutedTunnelingEvent_Click(object sender, RoutedEventArgs e)
        {
            AddEventInfo(sender, e);
        }
        void outerEllipse5_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            AddEventInfo(sender, e);
        }
        void outerEllipse5_MouseDown(object sender, MouseButtonEventArgs e)
        {
            AddEventInfo(sender, e);
        }
    }
}
