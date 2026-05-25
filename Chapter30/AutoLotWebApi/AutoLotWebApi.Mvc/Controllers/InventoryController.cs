using AutoLotWebApi.DataAccessLayer.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace AutoLotWebApi.Mvc.Controllers
{
    public class InventoryController : Controller
    {
        string BaseUrl = "https://localhost:44358/api/Inventory";

        // GET: Inventory
        public async Task<ActionResult> Index()
        {
            var httpClient = new HttpClient();
            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(BaseUrl);
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoriesJson = await httpResponseMessage.Content.ReadAsStringAsync();
                List<Inventory> inventories = JsonConvert.DeserializeObject<List<Inventory>>(inventoriesJson);
                return View(inventories);
            }

            return HttpNotFound();
        }

        // GET: Inventory/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var httpClient = new HttpClient();
            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync($"{BaseUrl}/{id.Value}");
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoryJson = await httpResponseMessage.Content.ReadAsStringAsync();
                Inventory inventory = JsonConvert.DeserializeObject<Inventory>(inventoryJson);
                return View(inventory);
            }

            return HttpNotFound();
        }

        // GET: Inventory/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Inventory/Create
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. 
        // Дополнительные сведения см. в статье https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Неявная привязка модели выполняется при передаче в метод параметра типа модели.
        // Неявная привязка "под капотом" выполняет метод TryUpdateModel() и заполняет свойство ModelState ошибками при привязке.
        public async Task<ActionResult> Create([Bind(Include = "Make, Color, Name")] Inventory inventory)
        {
            // Явная привязка модели выполняется при вызове метода TryUpdateModel().
            // Явная привязка также заполняет свойство ModelState ошибками при привязке.
            //bool isUpdated = TryUpdateModel(inventory);
            if (!ModelState.IsValid)
                return View(inventory);

            try
            {
                var httpClient = new HttpClient();
                string inventoryJson = JsonConvert.SerializeObject(inventory);
                HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(BaseUrl,
                    new StringContent(inventoryJson, Encoding.UTF8, "application/json"));
                if (httpResponseMessage.IsSuccessStatusCode)
                    return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается создать запись: {ex.Message}");
            }

            return View(inventory);
        }

        // GET: Inventory/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var httpClient = new HttpClient();
            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync($"{BaseUrl}/{id.Value}");
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoryJson = await httpResponseMessage.Content.ReadAsStringAsync();
                Inventory inventory = JsonConvert.DeserializeObject<Inventory>(inventoryJson);
                return View(inventory);
            }

            return new HttpNotFoundResult();

        }

        // POST: Inventory/Edit/5
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. 
        // Дополнительные сведения см. в статье https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id, Make, Color, Name, Timestamp")] Inventory inventory)
        {
            if (!ModelState.IsValid)
                return View(inventory);

            var httpClient = new HttpClient();
            string inventoryJson = JsonConvert.SerializeObject(inventory);
            HttpResponseMessage httpResponseMessage = await httpClient.PutAsync($"{BaseUrl}/{inventory.Id}",
                new StringContent(inventoryJson, Encoding.UTF8, "application/json"));
            if (httpResponseMessage.IsSuccessStatusCode)
                return RedirectToAction("Index");

            return View(inventory);
        }

        // GET: Inventory/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var httpClient = new HttpClient();
            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync($"{BaseUrl}/{id.Value}");
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                string inventoryJson = await httpResponseMessage.Content.ReadAsStringAsync();
                Inventory inventory = JsonConvert.DeserializeObject<Inventory>(inventoryJson);
                return View(inventory);
            }

            return new HttpNotFoundResult();
        }

        // POST: Inventory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete([Bind(Include = "Id, Timestamp")] Inventory inventory)
        {
            try
            {
                var httpClient = new HttpClient();
                string inventoryJson = JsonConvert.SerializeObject(inventory);
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, $"{BaseUrl}/{inventory.Id}");
                httpRequestMessage.Content = new StringContent(inventoryJson, Encoding.UTF8, "application/json");
                HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается удалить запись: {ex.Message}");
            }

            return View(inventory);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
            }
            base.Dispose(disposing);
        }
    }
}
