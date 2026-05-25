using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RenderingWithVisuals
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

        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Создать объект System.Windows.Media.FormattedText.
            var formattedText = new FormattedText("Hello Visual Layer!",
                new CultureInfo("en-us"),
                FlowDirection.LeftToRight,
                new Typeface(FontFamily, FontStyles.Italic, FontWeights.DemiBold, FontStretches.UltraExpanded),
                emSize: 30,
                Brushes.Green,
                null,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);
            // Создать объект DrawingVisual и получить объект DrawingContext.
            var drawingVisual = new DrawingVisual();
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                // Вызвать любой из методов DrawingContext для визуализации данных.
                drawingContext.DrawRoundedRectangle(Brushes.Yellow, new Pen(Brushes.Black, 5), new Rect(5, 5, 450, 100), 20, 20);
                drawingContext.DrawText(formattedText, new Point(20, 20));
            }
            // Динамически создать битовое изображение, используя данные в объекте DrawingVisual.
            var renderTargetBitmap = new RenderTargetBitmap(500, 100, 100, 90, PixelFormats.Pbgra32);
            renderTargetBitmap.Render(drawingVisual);
            // Установить источник для элемента управления Image.
            Image1.Source = renderTargetBitmap;
        }
    }
}
