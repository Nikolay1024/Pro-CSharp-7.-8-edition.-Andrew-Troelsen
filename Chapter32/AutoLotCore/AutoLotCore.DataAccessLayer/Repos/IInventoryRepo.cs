using AutoLotCore.Models;
using System.Collections.Generic;

namespace AutoLotCore.DataAccessLayer.Repos
{
    public interface IInventoryRepo : IRepo<Inventory>
    {
        List<Inventory> GetPinkCars();
        List<Inventory> Search(string searchStr);
        List<Inventory> GetRelatedData();
    }
}
