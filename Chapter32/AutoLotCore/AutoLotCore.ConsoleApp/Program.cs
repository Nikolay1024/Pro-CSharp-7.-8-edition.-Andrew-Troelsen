using AutoLotCore.DataAccessLayer.DataInitialization;
using AutoLotCore.DataAccessLayer.EntityFrameworkCore;
using AutoLotCore.DataAccessLayer.Repos;
using AutoLotCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Linq;

namespace AutoLotCore.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=> ADO.NET Entity Framework Core 2 | Code First | From Model");
            using (var dbContext = new AutoLotContext())
            {
                MyDataInitializer.RecreateDatabase(dbContext);
                MyDataInitializer.InitializeData(dbContext);
            }

            ReadInventories();
            AddInventory();
            UpdateInventory();
            DeleteInventory();
            TestConcurrency();
        }

        static void ReadInventories()
        {
            Console.WriteLine("-> Чтение записей из таблицы Inventory с использованием репозитория");
            using (var inventoryRepo = new InventoryRepo())
                foreach (Inventory inventory in inventoryRepo.GetAll())
                    Console.WriteLine(inventory);
            Console.ReadLine();
        }
        static void AddInventory()
        {
            Console.WriteLine("-> Добавление записи в таблицу Inventory с использованием репозитория");
            var inventory = new Inventory() { Make = "Ferrari", Color = "Black", Name = "Enzo" };
            using (var inventoryRepo = new InventoryRepo())
                inventoryRepo.Add(inventory);
            ReadInventories();
        }
        static void UpdateInventory()
        {
            Console.WriteLine("-> Обновление записи в таблице Inventory с использованием репозитория");
            using (var inventoryRepo = new InventoryRepo())
            {
                Inventory inventory = inventoryRepo.GetAll().OrderBy(i => i.Id).Last();
                if (inventory == null)
                    return;
                inventory.Color = inventory.Color == "Black" ? "Yellow" : "Black";
                inventoryRepo.Update(inventory);
            }
            ReadInventories();
        }
        static void DeleteInventory()
        {
            Console.WriteLine("-> Удаление записи в таблице Inventory с использованием репозитория");
            using (var inventoryRepo = new InventoryRepo())
            {
                Inventory inventory = inventoryRepo.GetAll().OrderBy(i => i.Id).Last();
                inventoryRepo.Delete(inventory);
            }
            ReadInventories();
        }
        static void DeleteInventoryById(int inventoryId, byte[] timestamp)
        {
            using (var inventoryRepo = new InventoryRepo())
                inventoryRepo.Delete(inventoryId, timestamp);
            ReadInventories();
        }

        static void TestConcurrency()
        {
            Console.WriteLine("-> Исключение параллельного обновления БД (DbUpdateConcurrencyException)");
            // Использовать второе хранилище, чтобы гарантировать применение отличающегося контекста.
            var repo1 = new InventoryRepo();
            var repo2 = new InventoryRepo();
            Inventory inventory1 = repo1.GetOne(1);
            Inventory inventory2 = repo2.GetOne(1);
            inventory1.Name = "NewName";
            repo1.Update(inventory1);
            inventory2.Name = "OtherName";

            try
            {
                repo2.Update(inventory2);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                EntityEntry dbEntityEntry = ex.Entries.Single();
                PropertyValues originalValues = dbEntityEntry.OriginalValues;
                PropertyValues currentValues = dbEntityEntry.CurrentValues;
                PropertyValues databaseValues = dbEntityEntry.GetDatabaseValues();
                Console.WriteLine("|{0,65}| |{1,-49}|", "Этапы", "Значение свойства \"Name\" и \"Timestamp\"");
                Console.WriteLine("|{0,65}| |{1,-49}|", "", "отслеживаемой сущности");
                Console.WriteLine("|{0,65}| |{1,-23}| {2,-24}|", "Original (Исходный, При последнем обновлении контекста из БД)",
                    originalValues["Name"], ((byte[])originalValues["Timestamp"]).Last());
                Console.WriteLine("|{0,65}| |{1,-23}| {2,-24}|", "Current (Текущий, Исходное или измененное)",
                    currentValues["Name"], ((byte[])currentValues["Timestamp"]).Last());
                Console.WriteLine("|{0,65}| |{1,-23}| {2,-24}|", "Database (В БД, В БД в момент возникновения исключения)",
                    databaseValues["Name"], ((byte[])databaseValues["Timestamp"]).Last());
            }
            Console.ReadLine();
        }
    }
}