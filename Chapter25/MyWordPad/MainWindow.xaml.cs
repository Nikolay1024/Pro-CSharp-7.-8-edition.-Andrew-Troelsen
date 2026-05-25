using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyWordPad
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetF1CommandBinding();
        }

        private void SetF1CommandBinding()
        {
            var helpBinding = new CommandBinding(ApplicationCommands.Help);
            helpBinding.CanExecute += CanHelpExecute;
            helpBinding.Executed += HelpExecuted;
            CommandBindings.Add(helpBinding);
        }
        private void CanHelpExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            // Если нужно предотвратить выполнение команды, то можно установить CanExecute в false.
            e.CanExecute = true;
        }
        private void HelpExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Смотрите, это не так уж и сложно. Просто напечатайте что-нибудь!", "Help!");
        }

        private void OpenCmdCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }
        private void OpenCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            // Создать диалоговое окно открытия файла и показать в нем только текстовые файлы.
            var openFileDialog = new OpenFileDialog { Filter = "Text Files |*.txt" };

            // Был ли совершен щелчок на кнопке ОК?
            if (openFileDialog.ShowDialog() == true)
            {
                // Загрузить содержимое выбранного файла.
                string str = File.ReadAllText(openFileDialog.FileName);

                // Отобразить строку в TextBox.
                txtData.Text = str;
            }
        }

        private void SaveCmdCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }
        private void SaveCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog { Filter = "Text Files |*.txt" };

            // Был ли совершен щелчок на кнопке ОК?
            if (saveFileDialog.ShowDialog() == true)
            {
                // Сохранить данные из TextBox в указанном файле.
                File.WriteAllText(saveFileDialog.FileName, txtData.Text);
            }
        }

        protected void FileExit_Click(object sender, RoutedEventArgs args)
        {
            // Закрыть это окно.
            Close();
        }
        protected void ToolsSpellingHints_Click(object sender, RoutedEventArgs args)
        {
            string spellingSuggestion = string.Empty;

            // Попробовать получить ошибку правописания в текущем положении курсора ввода.
            SpellingError spellingError = txtData.GetSpellingError(txtData.CaretIndex);
            if (spellingError != null)
            {
                // Построить строку с предполагаемыми вариантами правописания.
                foreach (string str in spellingError.Suggestions)
                    spellingSuggestion += $"{str}\n";

                // Отобразить предполагаемые варианты и раскрыть элемент Expander.
                lblSpellingHints.Content = spellingSuggestion;
                expanderSpelling.IsExpanded = true;
            }
        }

        protected void MouseEnterExitArea(object sender, RoutedEventArgs args)
        {
            statBarText.Text = "Exit the Application";
        }
        protected void MouseEnterToolsHintsArea(object sender, RoutedEventArgs args)
        {
            statBarText.Text = "Show Spelling Suggestions";
        }
        protected void MouseLeaveArea(object sender, RoutedEventArgs args)
        {
            statBarText.Text = "Ready";
        }
    }
}
