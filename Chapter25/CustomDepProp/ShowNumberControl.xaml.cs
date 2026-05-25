using System;
using System.Windows;
using System.Windows.Controls;

namespace CustomDepProp
{
    /// <summary>
    /// Логика взаимодействия для ShowNumberControl.xaml
    /// </summary>
    public partial class ShowNumberControl : UserControl
    {
        public ShowNumberControl()
        {
            InitializeComponent();
        }

        //// Обычное свойство .NET.
        //int _currNumber = 0;
        //public int CurrentNumber
        //{
        //    get => _currNumber;
        //    set
        //    {
        //        _currNumber = value;
        //        NumberDisplayLabel.Content = CurrentNumber.ToString();
        //    }
        //}

        public int CurrentNumber
        {
            get { return (int)GetValue(CurrentNumberProperty); }
            set { SetValue(CurrentNumberProperty, value); }
        }

        // Использовать DependencyProperty в качестве поддерживающего хранилища для MyProperty.
        // Это сделает возможной анимацию, применение стилей, привязку и т.д.
        public static readonly DependencyProperty CurrentNumberProperty =
            DependencyProperty.Register("CurrentNumber", typeof(int), typeof(ShowNumberControl),
                new UIPropertyMetadata(100, new PropertyChangedCallback(CurrentNumberChanged)),
                new ValidateValueCallback(ValidateCurrentNumber));

        public static void CurrentNumberChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Привести DependencyObject к ShowNumberControl.
            ShowNumberControl showNumberControl = d as ShowNumberControl;

            // Получить элемент управления Label в ShowNumberControl.
            Label label = showNumberControl.NumberDisplayLabel;

            // Установить для Label новое значение.
            label.Content = e.NewValue.ToString();
        }

        public static bool ValidateCurrentNumber(object value)
        {
            // Простое бизнес-правило: значение должно находиться в диапазоне между 0 и 500.
            int valueInt = Convert.ToInt32(value);
            bool isValid = valueInt > 0 && valueInt <= 500;
            return isValid;
        }
    }
}
