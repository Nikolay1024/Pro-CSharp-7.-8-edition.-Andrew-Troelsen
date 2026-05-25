using AutoLotFromModel.DataAccessLayer.Models;
using AutoLotFromModel.DataAccessLayer.Repos;
using AutoMapper;
using System.Collections.Generic;

// ПРИМЕЧАНИЕ. Команду "Переименовать" в меню "Реструктуризация" можно использовать для одновременного изменения имени класса "Service" в коде, SVC-файле и файле конфигурации.
public class AutoLotService : IAutoLotService
{
    public AutoLotService()
    {
        Mapper.Initialize(cfg => cfg.CreateMap<Inventory, InventoryRecord>());
    }

    public void AddInventory(string make, string color, string name)
    {
        using (var repo = new InventoryRepo())
            repo.Add(new Inventory(make, color, name));
    }

    public void AddInventory(InventoryRecord inventory)
    {
        using (var repo = new InventoryRepo())
            repo.Add(new Inventory(inventory.Make, inventory.Color, inventory.Name));
    }

    public List<InventoryRecord> GetInventories()
    {
        using (var repo = new InventoryRepo())
        {
            List<Inventory> inventories = repo.GetAll();
            List<InventoryRecord> inventoryRecords = Mapper.Map<List<InventoryRecord>>(inventories);
            return inventoryRecords;
        }
    }
}
