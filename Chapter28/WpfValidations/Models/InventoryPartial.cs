using System.ComponentModel;

namespace WpfValidations.Models
{
    public partial class Inventory : IDataErrorInfo
    {
        string error;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(CarId):
                        break;
                    case nameof(Make):
                        if (Make == "ModelT")
                            return $"Модель {Make} устарела.";
                        return CheckMakeAndColor();
                    case nameof(Color):
                        return CheckMakeAndColor();
                    case nameof(PetName):
                        break;
                }
                return string.Empty;
            }
        }

        public string Error => error;

        internal string CheckMakeAndColor()
        {
            if (Make == "Chevy" && Color == "Pink")
                return $"Модель {Make} не поставляется в цвете {Color}.";
            return string.Empty;
        }
    }
}
