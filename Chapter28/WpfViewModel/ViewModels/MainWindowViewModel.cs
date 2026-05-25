using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfViewModel.Commands;
using WpfViewModel.Models;

namespace WpfViewModel.ViewModels
{
    public class MainWindowViewModel
    {
        public ICommand ChangeColorCommand { get; } = new ChangeColorCommand();
        public ICommand AddCarCommand { get; } = new AddCarCommand();
        public RelayCommand<Inventory> DeleteCarCommand { get; } = null;

        public IList<Inventory> Cars { get; } = new ObservableCollection<Inventory>();

        public MainWindowViewModel()
        {
            DeleteCarCommand = new RelayCommand<Inventory>(DeleteCar, CanDeleteCar);
            Cars.Add(new Inventory() { CarId = 1, Color = "Blue", Make = "Chevy", PetName = "Kit", IsChanged = false });
            Cars.Add(new Inventory() { CarId = 2, Color = "Red", Make = "Ford", PetName = "Red Rider", IsChanged = false });
        }

        bool CanDeleteCar(Inventory car) => car != null;
        void DeleteCar(Inventory car) => Cars.Remove(car);
    }
}
