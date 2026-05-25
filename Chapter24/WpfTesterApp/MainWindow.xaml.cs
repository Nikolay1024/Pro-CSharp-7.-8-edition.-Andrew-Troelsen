using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfTesterApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            KeyDown += Window_KeyDown;
            Closing += Window_Closing;
            Closed += Window_Closed;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вы нажали на кнопку!");
            // Указал ли пользователь /GodMode?
            bool isCheater = (bool)Application.Current.Properties["GodMode"];
            if (isCheater)
                MessageBox.Show("Читер!");
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            // Отобразить в заголовке окна текущую позицию (х, у) курсора мыши.
            Title = e.GetPosition(this).ToString();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Отобразить на кнопке информацию о нажатой клавише.
            MyButton.Content = e.Key.ToString();
        }

        private void MyCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            string msg = "Вы действительно хотите выйти?";
            MessageBoxResult result = MessageBox.Show(msg, "My App", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                // Если пользователь не желает закрывать окно, то отменить закрытие.
                e.Cancel = true;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            MessageBox.Show("Пока!");
        }
    }
}
