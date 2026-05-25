using AutoLotCoreMvc.DataAccessLayer.Repos;
using AutoLotCoreMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace AutoLotCoreMvc.MvcApp.Controllers
{
    public class InventoryController : Controller
    {
        readonly IInventoryRepo InventoryRepo;

        public InventoryController(IInventoryRepo inventoryRepo)
        {
            InventoryRepo = inventoryRepo;
        }

        // GET: Inventory
        public IActionResult Index()
        {
            return View(InventoryRepo.GetAll());
            //return View("IndexWithViewComponent");
        }

        // GET: Inventory/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            Inventory inventory = InventoryRepo.GetOne(id);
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
        public IActionResult Create([Bind("Make, Color, Name")] Inventory inventory)
        {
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

            return RedirectToAction(nameof(Index));
        }

        // GET: Inventory/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Make, Color, Name, Id, Timestamp")] Inventory inventory)
        {
            if (id != inventory.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(inventory);

            try
            {
                InventoryRepo.Update(inventory);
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

            return RedirectToAction(nameof(Index));
        }

        // GET: Inventory/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // POST: Inventory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([Bind("Id, Timestamp")] Inventory inventory)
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

            return RedirectToAction(nameof(Index));
        }
    }
}
