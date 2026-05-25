using MvcAutoLot.DataAccessLayer.Models.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MvcAutoLot.DataAccessLayer.Models
{
    public partial class Inventory : EntityBase
    {
        [StringLength(50, ErrorMessage = "Введите значение длиной менее 50 символов.")]
        public string Make { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
