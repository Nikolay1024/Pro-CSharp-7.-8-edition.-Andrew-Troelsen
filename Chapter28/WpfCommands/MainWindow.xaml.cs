using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfCommands.Commands;
using WpfCommands.Models;

namespace WpfCommands
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ICommand ChangeColorCommand { get; } = new ChangeColorCommand();
        public ICommand AddCarCommand { get; } = new AddCarCommand();
        public RelayCommand<Inventory> DeleteCarCommand { get; } = null;

        IList<Inventory> Cars { get; } = new ObservableCollection<Inventory>();

        public MainWindow()
        {
            InitializeComponent();
            DeleteCarCommand = new RelayCommand<Inventory>(DeleteCar, CanDeleteCar);
            Cars.Add(new Inventory() { CarId = 1, Color = "Blue", Make = "Chevy", PetName = "Kit", IsChanged = false });
            Cars.Add(new Inventory() { CarId = 2, Color = "Red", Make = "Ford", PetName = "Red Rider", IsChanged = false });
            CarsComboBox.ItemsSource = Cars;
        }

        bool CanDeleteCar(Inventory car) => car != null;
        void DeleteCar(Inventory car) => Cars.Remove(car);
    }
}
