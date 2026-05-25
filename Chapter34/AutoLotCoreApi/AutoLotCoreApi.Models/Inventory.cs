using AutoLotCoreApi.Models.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoLotCoreApi.Models
{
    public partial class Inventory : EntityBase
    {
        [StringLength(50)]
        public string Make { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
