using System.Reflection;
using System.Text;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml;
using System.Windows.Markup;

namespace TreesAndTemplatesApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string DataToShow = string.Empty;
        Control CtrlToExamine = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        void ShowLogicalTreeButton_Click(object sender, RoutedEventArgs e)
        {
            DataToShow = "";
            BuildLogicalTree(0, this);
            DisplayAreaTextBox.Text = DataToShow;
        }
        void BuildLogicalTree(int depth, object obj)
        {
            // Добавить имя типа к переменной-члену DataToShow.
            DataToShow += new string(' ', depth) + obj.GetType().Name + "\n";
            // Если элемент - не DependencyObject, тогда пропустить его.
            if (!(obj is DependencyObject))
                return;
            // Выполнить рекурсивный вызов для каждого логического дочернего элемента.
            foreach (object child in LogicalTreeHelper.GetChildren((DependencyObject)obj))
                BuildLogicalTree(depth + 5, child);
        }
        void ShowVisualTreeButton_Click(object sender, RoutedEventArgs e)
        {
            DataToShow = "";
            BuildVisualTree(0, this);
            DisplayAreaTextBox.Text = DataToShow;
        }
        void BuildVisualTree(int depth, DependencyObject obj)
        {
            // Добавить имя типа к переменной-члену DataToShow.
            DataToShow += new string(' ', depth) + obj.GetType().Name + "\n";
            // Выполнить рекурсивный вызов для каждого визуально дочернего элемента.
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
                BuildVisualTree(depth + 3, VisualTreeHelper.GetChild(obj, i));
        }
        void TemplateButton_Click(object sender, RoutedEventArgs e)
        {
            DataToShow = "";
            ShowTemplate();
            DisplayAreaTextBox.Text = DataToShow;
        }
        void ShowTemplate()
        {
            // Удалить элемент, который в текущий момент находится в области предварительного просмотра, 
            if (CtrlToExamine != null)
                TemplateStackPanel.Children.Remove(CtrlToExamine);
            try
            {
                // Загрузить сборку PresentationFramework.dll и создать экземпляр указанного элемента управления.
                // Установить размеры для отображения элемента управления, а затем добавить в пустой контейнер StackPanel.
                Assembly asm = Assembly.Load("PresentationFramework, Version=4.0.0.0," +
                                             "Culture=neutral, PublicKeyToken=31bf3856ad364e35");
                CtrlToExamine = (Control)asm.CreateInstance(FullNameTextBox.Text);
                CtrlToExamine.Height = 200;
                CtrlToExamine.Width = 200;
                CtrlToExamine.Margin = new Thickness(5);
                TemplateStackPanel.Children.Add(CtrlToExamine);

                // Определить настройки XML для предохранения отступов.
                var xmlWriterSettings = new XmlWriterSettings { Indent = true };

                // Создать объект StringBuilder для хранения разметки XAML.
                var stringBuilder = new StringBuilder();

                // Создать объект XmlWriter на основе имеющихся настроек.
                XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);

                // Сохранить разметку XAML в объекте XmlWriter на основе ControlTemplate.
                ControlTemplate controlTemplate = CtrlToExamine.Template;
                XamlWriter.Save(controlTemplate, xmlWriter);

                // Отобразить разметку XAML в текстовом поле.
                DataToShow = stringBuilder.ToString();
            }
            catch (Exception ex)
            {
                DataToShow = ex.Message;
            }
        }
    }
}
