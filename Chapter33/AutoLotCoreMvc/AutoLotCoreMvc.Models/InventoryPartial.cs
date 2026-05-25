using AutoLotCoreMvc.Models.MetaData;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLotCoreMvc.Models
{
    [ModelMetadataType(typeof(InventoryMetaData))]
    public partial class Inventory
    {
        [NotMapped]
        public string MakeColor => $"Make:{Make}; Color:{Color};";

        public override string ToString()
        {
            // Поскольку столбец Name может быть пустым, предоставить стандартное имя NoName.
            return $"InventoryId:{Id}; Name:{Name ?? "NoName"}; Color:{Color}; Make:{Make};";
        }
    }
}
