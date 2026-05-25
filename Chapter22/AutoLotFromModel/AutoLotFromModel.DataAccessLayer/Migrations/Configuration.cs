using AutoLotFromModel.DataAccessLayer.EntityFramework;
using AutoLotFromModel.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Data.Entity.Migrations;

namespace AutoLotFromModel.DataAccessLayer.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<AutoLotEntities>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(AutoLotEntities context)
        {
            var customers = new List<Customer>()
            {
                new Customer() { FirstName = "Dave", LastName = "Brenner" },
                new Customer() { FirstName = "Matt", LastName = "Walton" },
                new Customer() { FirstName = "Steve", LastName = "Hagen" },
                new Customer() { FirstName = "Pat", LastName = "Walton" },
                new Customer() { FirstName = "Bad", LastName = "Customer" },
            };
            foreach (Customer customer in customers)
                context.Customers.AddOrUpdate(c => new { c.FirstName, c.LastName }, customer);

            var inventories = new List<Inventory>()
            {
                new Inventory("VW", "Black", "Zippy"),
                new Inventory("Ford", "Rust", "Rusty"),
                new Inventory("Saab", "Black", "Mel"),
                new Inventory("Yugo", "Yellow", "Clunker"),
                new Inventory("BMW", "Black", "Bimmer"),
                new Inventory("BMW", "Green", "Hank"),
                new Inventory("BMW", "Pink", "Pinky"),
                new Inventory("Pinto", "Black", "Pete"),
                new Inventory("Yugo", "Brown", "Brownie"),
            };
            inventories.ForEach(inventory => context.Inventories.AddOrUpdate(i => new { i.Make, i.Color }, inventory));

            var orders = new List<Order>()
            {
                new Order() { Inventory = inventories[0], Customer = customers[0] },
                new Order() { Inventory = inventories[1], Customer = customers[1] },
                new Order() { Inventory = inventories[2], Customer = customers[2] },
                new Order() { Inventory = inventories[3], Customer = customers[3] },
            };
            context.Orders.AddOrUpdate(o => new { o.InventoryId, o.CustomerId }, orders.ToArray());

            context.CreditRisks.AddOrUpdate(x => new { x.FirstName, x.LastName },
                new CreditRisk()
                {
                    Id = customers[4].Id,
                    FirstName = customers[4].FirstName,
                    LastName = customers[4].LastName,
                });
        }
    }
}
