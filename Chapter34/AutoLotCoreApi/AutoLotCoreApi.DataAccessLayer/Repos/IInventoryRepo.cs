using AutoLotCoreApi.Models;
using System.Collections.Generic;

namespace AutoLotCoreApi.DataAccessLayer.Repos
{
    public interface IInventoryRepo : IRepo<Inventory>
    {
        List<Inventory> GetPinkCars();
        List<Inventory> Search(string searchStr);
        List<Inventory> GetRelatedData();
    }
}
