using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;

namespace BinaryResourcesApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Список файлов *.jpg.
        List<BitmapImage> Images = new List<BitmapImage>();
        // Текущая позиция в списке.
        int ImageIndex = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Извлечь из сборки и затем загрузить изображения.
                Images.Add(new BitmapImage(new Uri(@"\Images\Deer.jpg", UriKind.Relative)));
                Images.Add(new BitmapImage(new Uri(@"\Images\Dogs.jpg", UriKind.Relative)));
                Images.Add(new BitmapImage(new Uri(@"\Images\Welcome.jpg", UriKind.Relative)));
                // Показать первое изображение в списке.
                Image1.Source = Images[ImageIndex];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void PreviousImageButton_Click(object sender, RoutedEventArgs e)
        {
            if (--ImageIndex < 0)
                ImageIndex = Images.Count - 1;
            Image1.Source = Images[ImageIndex];
        }
        void NextImageButton_Click(object sender, RoutedEventArgs e)
        {
            if (++ImageIndex >= Images.Count)
                ImageIndex = 0;
            Image1.Source = Images[ImageIndex];
        }
    }
}
