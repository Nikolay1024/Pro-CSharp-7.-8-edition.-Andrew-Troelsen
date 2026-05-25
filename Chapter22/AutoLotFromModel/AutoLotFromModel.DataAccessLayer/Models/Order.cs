using AutoLotFromModel.DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLotFromModel.DataAccessLayer.Models
{
    public partial class Order : EntityBase
    {
        public int CustomerId { get; set; }

        public int InventoryId { get; set; }


        // Навигационные свойста.
        public virtual Customer Customer { get; set; }

        public virtual Inventory Inventory { get; set; }
    }
}
