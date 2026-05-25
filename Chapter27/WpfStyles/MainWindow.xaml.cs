using System.Windows;
using System.Windows.Controls;

namespace WpfStyles
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Заполнить окно со списком всеми стилями для элементов Button.
            StylesListBox.Items.Add("BasicControlStyle");
            StylesListBox.Items.Add("BigGreenButtonStyle");
            StylesListBox.Items.Add("RotateBigGreenButtonStyle");
            StylesListBox.Items.Add("GrowingButtonStyle");
        }

        void StylesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Получить имя стиля, выбранное в ListBox.
            Style style = (Style)TryFindResource(StylesListBox.SelectedValue);
            if (style == null)
                return;
            // Установить стиль для кнопки.
            StyleButton.Style = style;
        }
    }
}
