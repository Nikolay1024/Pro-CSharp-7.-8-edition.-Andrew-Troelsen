using WpfCommands.Models;

namespace WpfCommands.Commands
{
    public class ChangeColorCommand : CommandBase
    {
        public override bool CanExecute(object parameter) => parameter != null && parameter is Inventory;
        public override void Execute(object parameter) => ((Inventory)parameter).Color = "Pink";
    }
}
