using AutoLotCoreMvc.DataAccessLayer.Repos;
using AutoLotCoreMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using System.Collections.Generic;

namespace AutoLotCoreApi.MvcApp.ViewComponents
{
    public class InventoryViewComponent : ViewComponent
    {
        readonly IInventoryRepo InventoryRepo;

        public InventoryViewComponent(IInventoryRepo inventoryRepo)
        {
            InventoryRepo = inventoryRepo;
        }

        public IViewComponentResult Invoke()
        {
            List<Inventory> inventories = InventoryRepo.GetAll(i => i.Make, true);
            if (inventories != null)
                return View("_InventoryPartialView", inventories);

            return new ContentViewComponentResult("Невозможно найти записи.");
        }
    }
}
