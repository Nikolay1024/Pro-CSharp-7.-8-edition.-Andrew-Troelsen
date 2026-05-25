using AutoLotFromModel.DataAccessLayer.Repos;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Ink;
using System.Windows.Media;

namespace WpfControlsAndAPIs
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Установить режим Ink в качестве стандартного.
            MyInkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            InkModeRadio.IsChecked = true;
            InkColorsCombo.SelectedIndex = 0;
            SetBindings();
            ConfigureGrid();
        }

        void InkModeRadio_Click(object sender, RoutedEventArgs e)
        {
            // В зависимости от того, какая кнопка отправила событие, поместить InkCanvas в нужный режим оперирования.
            switch ((sender as RadioButton)?.Content.ToString())
            {
                // Эти строки должны совпадать со значениями свойства Content каждого элемента RadioButton.
                case "Ink Mode!":
                    MyInkCanvas.EditingMode = InkCanvasEditingMode.Ink;
                    break;
                case "Erase Mode!":
                    MyInkCanvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
                    break;
                case "Select Mode!":
                    MyInkCanvas.EditingMode = InkCanvasEditingMode.Select;
                    break;
            }
        }
        void InkColorsCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Получить выбранный элемент в раскрывающемся списке.
            string colorToUse = (InkColorsCombo.SelectedItem as StackPanel)?.Tag.ToString();
            // Изменить цвет, используемый для визуализации штрихов.
            MyInkCanvas.DefaultDrawingAttributes.Color = (Color)ColorConverter.ConvertFromString(colorToUse);
        }
        void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Сохранить данные (штрихи) InkCanvas в файл.
            using (var fileStream = new FileStream("InkCanvasData.bin", FileMode.Create))
                MyInkCanvas.Strokes.Save(fileStream);
        }
        void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            // Загрузить данные (штрихи) InkCanvas из файла.
            using (var fileStream = new FileStream("InkCanvasData.bin", FileMode.Open, FileAccess.Read))
            {
                var strokes = new StrokeCollection(fileStream);
                MyInkCanvas.Strokes = strokes;
            }
        }
        void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            // Очистить данные (штрихи) InkCanvas.
            MyInkCanvas.Strokes.Clear();
        }

        void SetBindings()
        {
            var binding = new Binding()
            {
                // Зарегистрировать преобразователь, источник и путь.
                Converter = new MyDoubleConverter(),
                Source = ScrollBar4,
                Path = new PropertyPath("Value"),
            };
            // Вызвать метод SetBinding() объекта Label.
            Label4.SetBinding(ContentProperty, binding);
        }

        void ConfigureGrid()
        {
            using (var inventoryRepo = new InventoryRepo())
            {
                // Построить запрос LINQ, который извлекает некоторые данные из таблицы Inventory.
                InventoryGrid.ItemsSource = inventoryRepo.GetAll().Select(i => new { i.Id, i.Make, i.Color, i.Name });
            }
        }
    }
}
