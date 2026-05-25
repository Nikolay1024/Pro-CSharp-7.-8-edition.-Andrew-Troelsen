using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using WpfNotifications.Models;

namespace WpfNotifications
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        readonly IList<Inventory> Cars = new ObservableCollection<Inventory>();

        public MainWindow()
        {
            InitializeComponent();
            Cars.Add(new Inventory() { CarId = 1, Color = "Blue", Make = "Chevy", PetName = "Kit", IsChanged = false });
            Cars.Add(new Inventory() { CarId = 2, Color = "Red", Make = "Ford", PetName = "Red Rider", IsChanged = false });
            CarsComboBox.ItemsSource = Cars;
        }

        void ChangeColorButton_Click(object sender, RoutedEventArgs e)
        {
            Cars.First(x => x.CarId == ((Inventory)CarsComboBox.SelectedItem)?.CarId).Color = "Pink";
        }

        void AddCarButton_Click(object sender, RoutedEventArgs e)
        {
            int maxCount = Cars?.Max(x => x.CarId) ?? 0;
            Cars?.Add(new Inventory() { CarId = ++maxCount, Color = "Yellow", Make = "VW", PetName = "Birdie" });
        }
    }
}
