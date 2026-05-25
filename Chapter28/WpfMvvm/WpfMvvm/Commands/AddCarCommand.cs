using System.Collections.ObjectModel;
using System.Linq;
using WpfMvvm.DataAccessLayer.Models;

namespace WpfMvvm.Commands
{
    public class AddCarCommand : CommandBase
    {
        public override bool CanExecute(object parameter) => parameter != null && parameter is ObservableCollection<Inventory>;
        public override void Execute(object parameter)
        {
            var inventories = (ObservableCollection<Inventory>)parameter;
            int id = inventories.Max(i => i.Id) + 1;
            inventories.Add(new Inventory()
            {
                Id = id,
                Color = "Yellow",
                Make = "VW",
                Name = "Birdie"
            });
        }
    }
}
