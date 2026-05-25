using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLotFromModel.DataAccessLayer.Models
{
    public partial class Inventory
    {
        [NotMapped]
        public string MakeColor => $"Make:{Make}; Color:{Color};";

        public Inventory() { }
        public Inventory(string make, string color, string name) : base()
        {
            Make = make;
            Color = color;
            Name = name;
        }

        public override string ToString()
        {
            // Поскольку столбец Name может быть пустым, предоставить стандартное имя NoName.
            return $"InventoryId:{Id}; Name:{Name ?? "NoName"}; Color:{Color}; Make:{Make};";
        }
    }
}
