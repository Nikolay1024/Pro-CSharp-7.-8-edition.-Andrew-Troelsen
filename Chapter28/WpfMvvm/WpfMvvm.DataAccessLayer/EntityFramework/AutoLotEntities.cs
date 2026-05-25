using System;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Infrastructure.Interception;
using System.Runtime.Remoting.Contexts;
using WpfMvvm.DataAccessLayer.Interception;
using WpfMvvm.DataAccessLayer.Models;
using WpfMvvm.DataAccessLayer.Models.Base;

namespace WpfMvvm.DataAccessLayer.EntityFramework
{
    public partial class AutoLotEntities : DbContext
    {
        static readonly DatabaseLogger DatabaseLogger = new DatabaseLogger("SqlLogger.txt", false);
        public AutoLotEntities() : base("name=AutoLotFromModelConnection")
        {
            // Добавление перехватчика IDbCommandInterceptor
            //DbInterception.Add(new ConsoleWriterInterceptor());

            // Добавление перехватчика DatabaseLogger
            DatabaseLogger.StartLogging();
            DbInterception.Add(DatabaseLogger);

            // Добавление перехватчика с помощью событий ObjectMaterialized и SavingChanges.
            ObjectContext objectContext = (this as IObjectContextAdapter).ObjectContext;
            objectContext.SavingChanges += OnSavingChanges;
            objectContext.ObjectMaterialized += OnObjectMaterialized;
        }

        public virtual DbSet<CreditRisk> CreditRisks { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Inventory> Inventories { get; set; }
        public virtual DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inventory>()
                .HasMany(e => e.Orders)
                .WithRequired(e => e.Inventory)
                .WillCascadeOnDelete(false);
        }

        protected override void Dispose(bool disposing)
        {
            DbInterception.Remove(DatabaseLogger);
            DatabaseLogger.StopLogging();
            base.Dispose(disposing);
        }

        void OnSavingChanges(object sender, EventArgs e)
        {
            if (sender is ObjectContext objectContext)
                foreach (ObjectStateEntry objectStateEntry in objectContext.ObjectStateManager
                    .GetObjectStateEntries(EntityState.Added | EntityState.Modified))
                {
                    if (objectStateEntry.Entity is Inventory inventory)
                        if (inventory.Color == "Red")
                        {
                            objectStateEntry.RejectPropertyChanges(nameof(inventory.Color));
                            Console.WriteLine($"SavingChanges: Для объекта {inventory} " +
                                $"установка свойста {nameof(inventory.Color)} в значение Red отклонена.");
                        }
                }
        }
        void OnObjectMaterialized(object sender, ObjectMaterializedEventArgs e)
        {
            EntityBase entityBase = e.Entity as EntityBase;
            if (entityBase != null)
                entityBase.IsChanged = false;
        }
    }
}
