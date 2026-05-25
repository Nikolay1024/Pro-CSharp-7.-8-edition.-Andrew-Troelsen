using MvcAutoLot.DataAccessLayer.MetaData;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcAutoLot.DataAccessLayer.Models
{
    [MetadataType(typeof(InventoryMetaData))]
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
            return $"Id:{Id}; Name:{Name ?? "NoName"}; Color:{Color}; Make:{Make};";
        }
    }
}
