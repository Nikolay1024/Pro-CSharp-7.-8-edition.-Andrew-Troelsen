using AutoLotCoreApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AutoLotCoreApi.MvcApp.Controllers
{
    public class InventoryController : Controller
    {
        readonly string BaseUrl;

        public InventoryController(IConfiguration configuration)
        {
            BaseUrl = configuration.GetSection("ServiceAddress").Value;
        }

        async Task<Inventory> GetInventoryRecord(int id)
        {
            var httpClient = new HttpClient();
            var httpResponseMessage = await httpClient.GetAsync($"{BaseUrl}/{id}");
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoryJson = await httpResponseMessage.Content.ReadAsStringAsync();
                Inventory inventory = JsonConvert.DeserializeObject<Inventory>(inventoryJson);
                return inventory;
            }

            return null;
        }

        // GET: Inventory
        public async Task<IActionResult> Index()
        {
            var httpClient = new HttpClient();
            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(BaseUrl);
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoriesJson = await httpResponseMessage.Content.ReadAsStringAsync();
                List<Inventory> inventories = JsonConvert.DeserializeObject<List<Inventory>>(inventoriesJson);
                return View(inventories);
            }

            return NotFound();

            //return View("IndexWithViewComponent");
        }

        // GET: Inventory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return BadRequest();

            Inventory inventory = await GetInventoryRecord(id.Value);
            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // GET: Inventory/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Make, Color, Name")] Inventory inventory)
        {
            if (!ModelState.IsValid)
                return View(inventory);

            try
            {
                var httpClient = new HttpClient();
                string inventoryJson = JsonConvert.SerializeObject(inventory);
                HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(BaseUrl,
                    new StringContent(inventoryJson, Encoding.UTF8, "application/json"));
                if (httpResponseMessage.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается создать запись: {ex.Message}");
            }

            return View(inventory);
        }

        // GET: Inventory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            Inventory inventory = await GetInventoryRecord(id.Value);
            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id, Make, Color, Name, Timestamp")] Inventory inventory)
        {
            if (id != inventory.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(inventory);

            var httpClient = new HttpClient();
            string inventoryJson = JsonConvert.SerializeObject(inventory);
            HttpResponseMessage httpResponseMessage = await httpClient.PutAsync($"{BaseUrl}/{inventory.Id}",
                new StringContent(inventoryJson, Encoding.UTF8, "application/json"));
            if (httpResponseMessage.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(inventory);
        }

        // GET: Inventory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            Inventory inventory = await GetInventoryRecord(id.Value);
            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // POST: Inventory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([Bind("Id, Timestamp")] Inventory inventory)
        {
            var httpClient = new HttpClient();
            string timestamp = JsonConvert.SerializeObject(inventory.Timestamp);
            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, $"{BaseUrl}/{inventory.Id}/{timestamp}");
            await httpClient.SendAsync(httpRequestMessage);
            return RedirectToAction(nameof(Index));
        }
    }
}
