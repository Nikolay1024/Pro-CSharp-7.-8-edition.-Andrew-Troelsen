using AutoLotWebApi.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace AutoLotWebApi.DataAccessLayer.Repos
{
    public class InventoryRepo : BaseRepo<Inventory>
    {
        public override List<Inventory> GetAll()
            => Context.Inventories.OrderBy(i => i.Name).ToList();
    }
}
