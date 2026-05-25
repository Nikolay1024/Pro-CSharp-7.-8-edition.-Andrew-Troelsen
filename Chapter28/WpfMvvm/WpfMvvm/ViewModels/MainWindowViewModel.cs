using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfMvvm.Commands;
using WpfMvvm.DataAccessLayer.Models;
using WpfMvvm.DataAccessLayer.Repos;

namespace WpfMvvm.ViewModels
{
    public class MainWindowViewModel
    {
        public ICommand ChangeColorCommand { get; } = new ChangeColorCommand();
        public ICommand AddCarCommand { get; } = new AddCarCommand();
        public RelayCommand<Inventory> DeleteCarCommand { get; } = null;

        public IList<Inventory> Cars { get; }

        public MainWindowViewModel()
        {
            DeleteCarCommand = new RelayCommand<Inventory>(DeleteCar, CanDeleteCar);
            Cars = new ObservableCollection<Inventory>(new InventoryRepo().GetAll());
        }

        bool CanDeleteCar(Inventory car) => car != null;
        void DeleteCar(Inventory car) => Cars.Remove(car);
    }
}
