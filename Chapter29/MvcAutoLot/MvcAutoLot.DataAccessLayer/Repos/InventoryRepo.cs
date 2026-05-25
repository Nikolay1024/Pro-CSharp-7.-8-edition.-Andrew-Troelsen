using MvcAutoLot.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcAutoLot.DataAccessLayer.Repos
{
    public class InventoryRepo : BaseRepo<Inventory>
    {
        public override List<Inventory> GetAll()
            => Context.Inventories.OrderBy(i => i.Name).ToList();
    }
}
