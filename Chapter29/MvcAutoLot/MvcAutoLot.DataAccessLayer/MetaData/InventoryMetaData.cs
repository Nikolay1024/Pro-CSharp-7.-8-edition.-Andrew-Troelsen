using System.ComponentModel.DataAnnotations;

namespace MvcAutoLot.DataAccessLayer.MetaData
{
    public class InventoryMetaData
    {
        [Display(Name = "Имя машины")]
        public string Name;
    }
}
