using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using WpfMvvm.DataAccessLayer.Models.Base;

namespace WpfMvvm.DataAccessLayer.Models
{
    public partial class Inventory : EntityBase, IDataErrorInfo
    {
        [NotMapped]
        public string MakeColor => $"Make:{Make}; Color:{Color};";
        public string Error { get; }

        public Inventory() { }
        public Inventory(string make, string color, string name) : base()
        {
            Make = make;
            Color = color;
            Name = name;
        }

        public string this[string columnName]
        {
            get
            {
                bool hasError;
                switch (columnName)
                {
                    case nameof(Id):
                        AddErrors(nameof(Id), GetErrorsFromAnnotations(nameof(Id), Id));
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
                    case nameof(Name):
                        AddErrors(nameof(Name), GetErrorsFromAnnotations(nameof(Name), Name));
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

        public override string ToString()
        {
            // Поскольку столбец Name может быть пустым, предоставить стандартное имя NoName.
            return $"InventoryId:{Id}; Name:{Name ?? "NoName"}; Color:{Color}; Make:{Make};";
        }
    }
}
