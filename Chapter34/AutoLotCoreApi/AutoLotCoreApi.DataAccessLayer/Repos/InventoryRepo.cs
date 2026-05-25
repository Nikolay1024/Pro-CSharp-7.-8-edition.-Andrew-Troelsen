using AutoLotCoreApi.DataAccessLayer.EntityFrameworkCore;
using AutoLotCoreApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AutoLotCoreApi.DataAccessLayer.Repos
{
    public class InventoryRepo : BaseRepo<Inventory>, IInventoryRepo
    {
        public InventoryRepo() { }
        public InventoryRepo(AutoLotContext context) : base(context) { }

        public override List<Inventory> GetAll() => GetAll(i => i.Name, true).ToList();

        public List<Inventory> GetPinkCars() => GetSome(i => i.Color == "Pink");
        // SELECT * FROM Inventory WHERE Name LIKE '%SomeName%';
        public List<Inventory> Search(string searchStr)
            => Context.Inventories.Where(i => EF.Functions.Like(i.Name, $"%{searchStr}%")).ToList();
        // SELECT * FROM Inventory
        // LEFT JOIN Order ON Inventory.Id = Order.Id
        // LEFT JOIN Customer ON Order.Id = Customer.Id;
        public List<Inventory> GetRelatedData()
            => Context.Inventories.FromSql("SELECT * FROM Inventory").Include(i => i.Orders).ThenInclude(o => o.Customer).ToList();

    }
}
