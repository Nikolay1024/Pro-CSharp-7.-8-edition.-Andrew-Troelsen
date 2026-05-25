using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SpinningButtonAnimationApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool IsSpinning = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        void SpinnerButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!IsSpinning)
            {
                IsSpinning = true;
                // Создать объект DoubleAnimation и зарегистрировать его с событием Completed.
                var doubleAnimation = new DoubleAnimation();
                doubleAnimation.Completed += (o, s) => IsSpinning = false;
                
                // Установить начальное и конечное значения.
                doubleAnimation.From = 0;
                doubleAnimation.To = 360;
                
                // Время ожидания перед запуском анимации.
                doubleAnimation.BeginTime = TimeSpan.FromSeconds(1);
                
                // На завершение поворота кнопке отводится четыре секунды.
                doubleAnimation.Duration = new Duration(TimeSpan.FromSeconds(4));
                
                // Создать объект RotateTransform и присвоить его свойству RenderTransform кнопки.
                SpinnerButton.RenderTransform = new RotateTransform();
                
                // Выполнить анимацию объекта RotateTransform.
                SpinnerButton.RenderTransform.BeginAnimation(RotateTransform.AngleProperty, doubleAnimation);
            }
        }

        void SpinnerButton_Click(object sender, RoutedEventArgs e)
        {
            // После завершения запустить в обратном порядке.
            var doubleAnimation = new DoubleAnimation() { From = 1, To = 0, AutoReverse = true, };
            
            // Повторять бесконечно.
            //doubleAnimation.RepeatBehavior = RepeatBehavior.Forever;
            
            // Повторять три раза.
            //doubleAnimation.RepeatBehavior = new RepeatBehavior(3);
            
            // Повторять в течение 10 секунд.
            doubleAnimation.RepeatBehavior = new RepeatBehavior(TimeSpan.FromSeconds(10));
            
            SpinnerButton.BeginAnimation(OpacityProperty, doubleAnimation);
        }
    }
}
