using System.Collections.ObjectModel;
using System.Linq;
using WpfViewModel.Models;

namespace WpfViewModel.Commands
{
    public class AddCarCommand : CommandBase
    {
        public override bool CanExecute(object parameter) => parameter != null && parameter is ObservableCollection<Inventory>;
        public override void Execute(object parameter)
        {
            var inventories = (ObservableCollection<Inventory>)parameter;
            int carId = inventories.Max(i => i.CarId) + 1;
            inventories.Add(new Inventory()
            {
                CarId = carId,
                Color = "Yellow",
                Make = "VW",
                PetName = "Birdie"
            });
        }
    }
}
