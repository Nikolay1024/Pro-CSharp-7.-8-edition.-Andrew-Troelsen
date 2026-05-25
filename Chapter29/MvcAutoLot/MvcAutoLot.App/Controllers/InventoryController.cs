using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MvcAutoLot.DataAccessLayer.EntityFramework;
using MvcAutoLot.DataAccessLayer.Models;
using MvcAutoLot.DataAccessLayer.Repos;

namespace MvcAutoLot.App.Controllers
{
    public class InventoryController : Controller
    {
        readonly InventoryRepo InventoryRepo = new InventoryRepo();

        // GET: Inventory
        public ActionResult Index()
        {
            return View(InventoryRepo.GetAll());
        }

        // GET: Inventory/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return HttpNotFound();

            return View(inventory);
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
        public ActionResult Create([Bind(Include = "Make, Color, Name")] Inventory inventory)
        {
            // Явная привязка модели выполняется при вызове метода TryUpdateModel().
            // Явная привязка также заполняет свойство ModelState ошибками при привязке.
            //bool isUpdated = TryUpdateModel(inventory);
            if (!ModelState.IsValid)
                return View(inventory);

            try
            {
                InventoryRepo.Add(inventory);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается создать запись: {ex.Message}");
                return View(inventory);
            }

            return RedirectToAction("Index");
        }

        // GET: Inventory/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return HttpNotFound();

            return View(inventory);
        }

        // POST: Inventory/Edit/5
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. 
        // Дополнительные сведения см. в статье https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id, Make, Color, Name, Timestamp")] Inventory inventory)
        {
            if (!ModelState.IsValid)
                return View(inventory);

            try
            {
                InventoryRepo.Save(inventory);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается сохранить запись. Другой пользователь обновил ее. {ex.Message}");
                return View(inventory);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается сохранить запись: {ex.Message}");
                return View(inventory);
            }

            return RedirectToAction("Index");
        }

        // GET: Inventory/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return HttpNotFound();

            return View(inventory);
        }

        // POST: Inventory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete([Bind(Include = "Id, Timestamp")] Inventory inventory)
        {
            try
            {
                InventoryRepo.Delete(inventory);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается удалить запись. Другой пользователь обновил ее. {ex.Message}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"He удается удалить запись: {ex.Message}");
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                InventoryRepo.Dispose();
            base.Dispose(disposing);
        }
    }
}
