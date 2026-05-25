using System.ComponentModel;

namespace WpfViewModel.Models
{
    public partial class Inventory : EntityBase, IDataErrorInfo
    {
        string error = null;
        public string Error => error;

        public string this[string columnName]
        {
            get
            {
                bool hasError;
                switch (columnName)
                {
                    case nameof(CarId):
                        AddErrors(nameof(CarId), GetErrorsFromAnnotations(nameof(CarId), CarId));
                        break;
                    case nameof(Make):
                        hasError = CheckMake() || CheckMakeAndColor();
                        if (!hasError)
                        {
                            ClearErrors(nameof(Make));
                            ClearErrors(nameof(Color));
                        }
                        AddErrors(nameof(Make), GetErrorsFromAnnotations(nameof(Make), Make));
                        break;
                    case nameof(Color):
                        hasError = CheckMakeAndColor();
                        if (!hasError)
                        {
                            ClearErrors(nameof(Make));
                            ClearErrors(nameof(Color));
                        }
                        AddErrors(nameof(Color), GetErrorsFromAnnotations(nameof(Color), Color));
                        break;
                    case nameof(PetName):
                        AddErrors(nameof(PetName), GetErrorsFromAnnotations(nameof(PetName), PetName));
                        break;
                }
                return string.Empty;
            }
        }

        bool CheckMake()
        {
            bool hasError = false;
            if (Make == "ModelT")
            {
                AddError(nameof(Make), $"Модель {Make} устарела.");
                hasError = true;
            }
            return hasError;
        }
        bool CheckMakeAndColor()
        {
            bool hasError = false;
            if (Make == "Chevy" && Color == "Pink")
            {
                AddError(nameof(Make), $"Модель {Make} не поставляется в цвете {Color}.");
                AddError(nameof(Color), $"Модель {Make} не поставляется в цвете {Color}.");
                hasError = true;
            }
            return hasError;
        }
    }
}
