using AutoLotCoreApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace AutoLotCoreApi.MvcApp.ViewComponents
{
    public class InventoryViewComponent : ViewComponent
    {
        readonly string BaseUrl;

        public InventoryViewComponent(IConfiguration configuration)
        {
            BaseUrl = configuration.GetSection("ServiceAddress").Value;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var httpClient = new HttpClient();
            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(BaseUrl);
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoryJson = await httpResponseMessage.Content.ReadAsStringAsync();
                List<Inventory> inventories = JsonConvert.DeserializeObject<List<Inventory>>(inventoryJson);
                return View("_InventoryPartialView", inventories);
            }

            return new ContentViewComponentResult("Невозможно найти записи.");
        }
    }
}
