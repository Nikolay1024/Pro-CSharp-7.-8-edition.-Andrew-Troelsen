using AutoLotCoreMvc.DataAccessLayer.EntityFrameworkCore;
using AutoLotCoreMvc.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace AutoLotCoreMvc.DataAccessLayer.DataInitialization
{
    public static class MyDataInitializer
    {
        public static void InitializeData(AutoLotContext context)
        {
            var customers = new List<Customer>()
            {
                new Customer() { FirstName = "Dave", LastName = "Brenner" },
                new Customer() { FirstName = "Matt", LastName = "Walton" },
                new Customer() { FirstName = "Steve", LastName = "Hagen" },
                new Customer() { FirstName = "Pat", LastName = "Walton" },
                new Customer() { FirstName = "Bad", LastName = "Customer" },
            };
            customers.ForEach(x => context.Customers.Add(x));
            context.SaveChanges();

            var inventories = new List<Inventory>()
            {
                new Inventory() { Make = "VW", Color = "Black", Name = "Zippy" },
                new Inventory() { Make = "Ford", Color = "Rust", Name = "Rusty" },
                new Inventory() { Make = "Saab", Color = "Black", Name = "Mel" },
                new Inventory() { Make = "Yugo", Color = "Yellow", Name = "Clunker" },
                new Inventory() { Make = "BMW", Color = "Black", Name = "Bimmer" },
                new Inventory() { Make = "BMW", Color = "Green", Name = "Hank" },
                new Inventory() { Make = "BMW", Color = "Pink", Name = "Pinky" },
                new Inventory() { Make = "Pinto", Color = "Black", Name = "Pete" },
                new Inventory() { Make = "Yugo", Color = "Brown", Name = "Brownie" },
            };
            context.Inventories.AddRange(inventories);
            context.SaveChanges();

            var orders = new List<Order>()
            {
                new Order() { Car = inventories[0], Customer = customers[0] },
                new Order() { Car = inventories[1], Customer = customers[1] },
                new Order() { Car = inventories[2], Customer = customers[2] },
                new Order() { Car = inventories[3], Customer = customers[3] },
            };
            orders.ForEach(x => context.Orders.Add(x));
            context.SaveChanges();

            context.CreditRisks.Add(
                new CreditRisk()
                {
                    Id = customers[4].Id,
                    FirstName = customers[4].FirstName,
                    LastName = customers[4].LastName,
                });

            context.Database.OpenConnection();
            try
            {
                string tableName = context.GetTableName(typeof(CreditRisk));
                // В версии EF Core 2.0 интерполяция строк .NET должна выноситься за пределы
                // вызова низкоуровневого SQL метода ExecuteSqlCommand().
                // Т.к. в EF Core 2.0 в методе ExecuteSqlCommand() применяются параметризированные
                // запросы вместо интерполяции строк .NET, что приведет к результату:
                // ExecuteSqlCommand($"SET IDENTITY_INSERT dbo.{tableName} ON;") ==> "SET IDENTITY_INSERT dbo.@p0 ON"
                string rawSqlString = $"SET IDENTITY_INSERT dbo.{tableName} ON;";
                context.Database.ExecuteSqlCommand(rawSqlString);
                context.SaveChanges();
                rawSqlString = $"SET IDENTITY_INSERT dbo.{tableName} OFF";
                context.Database.ExecuteSqlCommand(rawSqlString);
            }
            finally
            {
                context.Database.CloseConnection();
            }
        }
        public static void RecreateDatabase(AutoLotContext context)
        {
            context.Database.EnsureDeleted();
            context.Database.Migrate();
        }
        public static void ClearData(AutoLotContext context)
        {
            ExecuteDeleteSql(context, "Orders");
            ExecuteDeleteSql(context, "Customers");
            ExecuteDeleteSql(context, "Inventory");
            ExecuteDeleteSql(context, "CreditRisks");
            ResetIdentity(context);
        }

        private static void ExecuteDeleteSql(AutoLotContext context, string tableName)
        {
            // В версии EF Core 2.0 интерполяция строк .NET должна выноситься за пределы
            // вызова низкоуровневого SQL метода ExecuteSqlCommand().
            string rawSqlString = $"DELETE FROM dbo.{tableName}";
            context.Database.ExecuteSqlCommand(rawSqlString);
        }
        private static void ResetIdentity(AutoLotContext context)
        {
            var tables = new string[] { "Inventory", "Orders", "Customers", "CreditRisks" };
            foreach (string table in tables)
            {
                // В версии EF Core 2.0 интерполяция строк .NET должна выноситься за пределы
                // вызова низкоуровневого SQL метода ExecuteSqlCommand().
                string rawSqlString = $"DBCC CHECKIDENT (\"dbo.{table}\", RESEED, -1);";
                context.Database.ExecuteSqlCommand(rawSqlString);
            }
        }
    }
}
