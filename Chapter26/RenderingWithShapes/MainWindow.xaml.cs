using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace RenderingWithShapes
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        enum SelectedShape { Circle, Rectangle, Line }
        SelectedShape _currentShape;

        public MainWindow()
        {
            InitializeComponent();
        }

        void CircleRadio_Click(object sender, RoutedEventArgs e)
        {
            _currentShape = SelectedShape.Circle;
        }
        void RectRadio_Click(object sender, RoutedEventArgs e)
        {
            _currentShape = SelectedShape.Rectangle;
        }
        void LineRadio_Click(object sender, RoutedEventArgs e)
        {
            _currentShape = SelectedShape.Line;
        }
        void Canvas1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Shape shapeToRender = null;
            // Сконфигурировать корректную фигуру для рисования.
            switch (_currentShape)
            {
                case SelectedShape.Circle:
                    shapeToRender = new Ellipse() { Height = 35, Width = 35 };
                    // Создать кисть RadialGradientBrush в коде.
                    var radialGradientBrush = new RadialGradientBrush();
                    radialGradientBrush.GradientStops.Add(new GradientStop(Colors.White, 0));
                    radialGradientBrush.GradientStops.Add(new GradientStop(Colors.Blue, 0.5));
                    radialGradientBrush.GradientStops.Add(new GradientStop(Colors.Red, 1));
                    shapeToRender.Fill = radialGradientBrush;
                    break;
                case SelectedShape.Rectangle:
                    shapeToRender = new Rectangle() { Fill = Brushes.Red, Height = 35, Width = 35, RadiusX = 10, RadiusY = 10 };
                    break;
                case SelectedShape.Line:
                    shapeToRender = new Line()
                    {
                        Stroke = Brushes.Blue,
                        StrokeThickness = 10,
                        X1 = 0,
                        X2 = 50,
                        Y1 = 0,
                        Y2 = 50,
                        StrokeStartLineCap = PenLineCap.Triangle,
                        StrokeEndLineCap = PenLineCap.Round,
                    };
                    break;
                default:
                    return;
            }

            // Перевернуть фигуру при рисовании, если холст перевернут.
            if (FlipToggle.IsChecked == true)
                shapeToRender.RenderTransform = new RotateTransform(-180);
            // Установить верхний левый угол для рисования на холсте.
            Canvas.SetLeft(shapeToRender, e.GetPosition(Canvas1).X);
            Canvas.SetTop(shapeToRender, e.GetPosition(Canvas1).Y);
            // Нарисовать фигуру.
            Canvas1.Children.Add(shapeToRender);
        }
        void Canvas1_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Сначала получить координаты X,Y позиции, где пользователь выполнил щелчок.
            Point point = e.GetPosition(sender as Canvas);
            // Использовать метод HitTest() класса VisualTreeHelper, чтобы выяснить, щелкнул ли пользователь на элементе внутри Canvas.
            HitTestResult hitTestResult = VisualTreeHelper.HitTest(Canvas1, point);
            // Если переменная hitTestResult не равна null, то щелчок произведен на фигуре,
            if (hitTestResult != null)
            {
                // Получить фигуру, на которой совершен щелчок, и удалить ее из Canvas.
                DependencyObject dependencyObject = hitTestResult.VisualHit;
                Canvas1.Children.Remove(dependencyObject as Shape);
            }
        }

        void FlipToggle_Click(object sender, RoutedEventArgs e)
        {
            if (FlipToggle.IsChecked == true)
                Canvas1.LayoutTransform = new RotateTransform(-180);
            else
                Canvas1.LayoutTransform = null;
        }
    }
}
