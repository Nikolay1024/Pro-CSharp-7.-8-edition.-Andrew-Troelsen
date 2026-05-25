using AutoLotConsoleApp.EntityFramework;
using AutoLotConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace AutoLotConsoleApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=> ADO.NET Entity Framework 6 Code First (from Database)");
            CreateCar();
            CreateCars();
            ReadCars();
            UpdateCar();
            DeleteCar();
            DeleteCarWithEntityState();
            DeleteCars();

            ReadCarsMakeBMWWithSQL();
            ReadShortCarsWithSQL();

            ReadCarsMakeBMWWithLINQ();
            ReadCarsColorBlackWithLINQ();
            ReadCarsColorAndMakeWithLINQ();

            FindCarById();
            ChainingLINQQueries();

            // Lazy loading (Ленивая, отложенная загрузка)
            LazyLoading();
            // Eager loading (Энергичная, жадная, безотложная загрузка)
            EagerLoading();
            // Explicit loading (Явная загрузка)
            ExplicitLoading();
        }

        static void CreateCar()
        {
            Console.WriteLine("--> void CreateCar(Car car)");
            using (var context = new AutoLotEntities())
                try
                {
                    var car = new Car() { Make = "Yugo", Color = "Brown", Name = "Brownie" };
                    context.Cars.Add(car);
                    EntityState entityState = context.Entry(car).State;
                    Console.WriteLine($"{car} - EntityState:{entityState};");
                    context.SaveChanges();
                    Console.WriteLine($"EF заполняет поле Id значением, сгенерированным базой данных: {car.CarId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.InnerException?.Message);
                }
            Console.ReadLine();
        }
        static void CreateCars()
        {
            Console.WriteLine("--> void CreateCars(IEnumerable<Car>)");
            var cars = new List<Car>()
            {
                new Car("Lamborghini", "Yellow", "Aventador"),
                new Car("Ferrari", "Red", "812 GTS"),
                new Car("Porsche", "White", "911"),
            };
            using (var context = new AutoLotEntities())
            {
                context.Cars.AddRange(cars);
                foreach (Car car in cars)
                {
                    EntityState entityState = context.Entry(car).State;
                    Console.WriteLine($"{car} - EntityState:{entityState}");
                }
                int affectedRows = context.SaveChanges();
                Console.WriteLine($"Добавлено {affectedRows} записей.");
            }
            Console.ReadLine();
        }
        static void ReadCars()
        {
            Console.WriteLine("--> void ReadCars()");
            using (var context = new AutoLotEntities())
                foreach (Car car in context.Cars)
                    Console.WriteLine(car);
            Console.ReadLine();
        }
        static void UpdateCar()
        {
            Console.WriteLine("--> void UpdateCar(int carId)");
            using (var context = new AutoLotEntities())
            {
                // Найти запись об автомобиле, подлежащую обновлению, по первичному ключу.
                Car car = context.Cars.Find(1);
                if (car != null)
                {
                    EntityState entityState = context.Entry(car).State;
                    Console.WriteLine($"{car} - EntityState:{entityState};");
                    car.Color = car.Color == "Grey" ? "Blue" : "Grey";
                    entityState = context.Entry(car).State;
                    Console.WriteLine($"{car} - EntityState:{entityState};");
                    int affectedRows = context.SaveChanges();
                    Console.WriteLine($"Обновлена {affectedRows} запись.");
                }
            }
            Console.ReadLine();
        }
        static void DeleteCar()
        {
            Console.WriteLine("--> void DeleteCar(int carId)");
            using (var context = new AutoLotEntities())
            {
                int carId = context.Cars.FirstOrDefault(c => c.Name == "Brownie").CarId;
                // Найти запись об автомобиле, подлежащую удалению, по первичному ключу.
                Car car = context.Cars.Find(carId);
                if (car != null)
                {
                    context.Cars.Remove(car);
                    EntityState entityState = context.Entry(car).State;
                    Console.WriteLine($"{car} - EntityState:{entityState};");
                    int affectedRows = context.SaveChanges();
                    Console.WriteLine($"Удалена {affectedRows} запись.");
                }
            }
            Console.ReadLine();
        }
        static void DeleteCarWithEntityState()
        {
            Console.WriteLine("void DeleteCarWithEntityState(int carId)");
            //  Здесь достигается выигрыш в производительности (т.к. не производится
            //  дополнительное обращение к базе данных за объектом Car), но
            //  утрачивается возможность проверки, существует ли объект в базе данныx.
            //  В случае если запись с указанным значением CarId в базе данных
            //  отсутствует, EF сгенерирует исключение DbUpdateConcurrencyException.
            //  Если элемент с таким же первичным ключом CarId уже отслежен, тогда метод
            //  DeleteCarWithEntityState() потерпит неудачу, потому что отслеживание с
            //  помощью DbChangeTracker не допускает наличие сущностей с одинаковыми
            //  первичными ключами.
            using (var context = new AutoLotEntities())
            {
                int carId = context.Cars.AsNoTracking().Where(c => c.Make == "Porsche").FirstOrDefault().CarId;
                var car = new Car() { CarId = carId };
                context.Entry(car).State = EntityState.Deleted;
                try
                {
                    EntityState entityState = context.Entry(car).State;
                    Console.WriteLine($"{car} - EntityState:{entityState};");
                    int affectedRows = context.SaveChanges();
                    Console.WriteLine($"Удалена {affectedRows} запись.");
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    Console.WriteLine(ex);
                }
            }
            Console.ReadLine();
        }
        static void DeleteCars()
        {
            Console.WriteLine("--> void DeleteCars(IEnumerable<Car> cars)");
            using (var context = new AutoLotEntities())
            {
                IQueryable<Car> cars = context.Cars.Where(car => car.Make == "Lamborghini" || car.Make == "Ferrari");
                // Каждая запись должна быть загружена в DbChangeTracker.
                context.Cars.RemoveRange(cars);
                foreach (Car car in cars)
                {
                    EntityState entityState = context.Entry(car).State;
                    Console.WriteLine($"{car,57} - EntityState:{entityState,-57}");
                }
                int affectedRows = context.SaveChanges();
                Console.WriteLine($"Удалено {affectedRows} записей.");
            }
            Console.ReadLine();
        }

        static void ReadCarsMakeBMWWithSQL()
        {
            Console.WriteLine("--> void ReadCarsMakeBMWWithSQL()");
            // При вызове SqlQuery() на объекте DbSet<Car> объект DbSqlQuery<Car> заполняется отслеживаемыми сущностями,
            // т.е. после вызова SaveChanges() любые изменения или удаления будут переданы в базу данных.
            using (var context = new AutoLotEntities())
            {
                DbSqlQuery<Car> cars = context.Cars.SqlQuery(
                    @"SELECT CarId, Make, Color, Name FROM Inventory
                    WHERE Make=@p0", "BMW");
                foreach (Car car in cars)
                    Console.WriteLine(car);
            }
            Console.ReadLine();
        }
        static void ReadShortCarsWithSQL()
        {
            Console.WriteLine("--> void ReadShortCarsWithSQL()");
            // При вызове SqlQuery() на объекте Database объект DbRawSqlQuery заполняется НЕ отслеживаемыми сущностями.
            using (var context = new AutoLotEntities())
            {
                DbRawSqlQuery cars = context.Database.SqlQuery(typeof(ShortCar), @"SELECT CarId, Make FROM Inventory");
                foreach (ShortCar car in cars)
                    Console.WriteLine(car);
            }
            Console.ReadLine();
        }

        static void ReadCarsMakeBMWWithLINQ()
        {
            Console.WriteLine("--> void ReadCarsMakeBMWWithLINQ()");
            using (var context = new AutoLotEntities())
            {
                IQueryable<Car> cars = context.Cars.Where(car => car.Make == "BMW");
                foreach (Car car in cars)
                    Console.WriteLine(car);
            }
            Console.ReadLine();
        }
        static void ReadCarsColorBlackWithLINQ()
        {
            Console.WriteLine("--> void ReadCarsColorBlackWithLINQ()");
            using (var context = new AutoLotEntities())
            {
                IQueryable<Car> cars = context.Cars.Where(car => car.Color == "Black");
                foreach (Car car in cars)
                    Console.WriteLine(car);
            }
            Console.ReadLine();
        }
        static void ReadCarsColorAndMakeWithLINQ()
        {
            Console.WriteLine("--> void ReadCarsColorAndMakeWithLINQ()");
            using (var context = new AutoLotEntities())
            {
                // Получить проекцию новых данных.
                var carsColorAndMakeQuery = context.Cars.Select(car => new { car.Color, car.Make });
                foreach (var car in carsColorAndMakeQuery)
                    Console.WriteLine(car);
            }
            Console.ReadLine();
        }

        static void FindCarById()
        {
            Console.WriteLine("--> void FindCarById()");
            using (var context = new AutoLotEntities())
            {
                // Найти запись об автомобиле по первичному ключу.
                Car car = context.Cars.Find(5);
                Console.WriteLine(car);
            }
            Console.ReadLine();
        }
        static void ChainingLINQQueries()
        {
            Console.WriteLine("--> void ChainingLINQQueries()");
            using (var context = new AutoLotEntities())
            {
                // Запрос НЕ выполняется.
                DbSet<Car> cars = context.Cars;
                // Запрос НЕ выполняется.
                var carsColorAndMakeQuery = cars.Select(car => new { car.Color, car.Make });
                // Запрос выполняется.
                foreach (var car in carsColorAndMakeQuery)
                    Console.WriteLine(car);
            }
            Console.ReadLine();
        }

        static void LazyLoading()
        {
            Console.WriteLine("--> void LazyLoading()");
            //  По умолчанию в EF используется ленивая загрузка. При выполнении следующего
            //  кода будет запускаться один запрос, чтобы получить все объекты Саг, и затем
            //  для каждого объекта Саг выполняться другой запрос, чтобы получить все объекты
            //  Order.
            using (var context = new AutoLotEntities())
                foreach (Car car in context.Cars)
                    foreach (Order order in car.Orders)
                        Console.WriteLine(order);
            Console.ReadLine();
        }
        static void EagerLoading()
        {
            Console.WriteLine("--> void EagerLoading()");
            // Когда для объекта желательно загрузить связанные записи, написание множества
            // запросов к базе данных будет неэффективным. Чтобы получить связанные данные
            // за один запрос используется энергичная загрузка. Все объекты Саг и связанные
            // с ними объекты Order извлекаются за одно обращение к базе данных с Include().
            using (var context = new AutoLotEntities())
                foreach (Car car in context.Cars.Include(c => c.Orders))
                    foreach (Order order in car.Orders)
                        Console.WriteLine(order);
            Console.ReadLine();
        }
        static void ExplicitLoading()
        {
            Console.WriteLine("--> void ExplicitLoading()");
            // Если оставить ленивую загрузку включенной, то придется соблюдать осторожность,
            // чтобы приложение оставалось производительным. В случае отключения ленивой
            // загрузки понадобится явно загружать связанных данных перед их потреблением.
            using (var context = new AutoLotEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                foreach (Car car in context.Cars)
                {
                    DbEntityEntry<Car> carEntry = context.Entry(car);
                    // Явная загрузка связанной коллекции Orders с текущим объектом Car.
                    carEntry.Collection(x => x.Orders).Load();
                }
                foreach (Car car in context.Cars)
                    foreach (Order order in car.Orders)
                        Console.WriteLine($"{car,57} - {order,-57}");
            }
            using (var context = new AutoLotEntities())
            {
                context.Configuration.LazyLoadingEnabled = false;
                foreach (Order order in context.Orders)
                {
                    DbEntityEntry<Order> orderEntry = context.Entry(order);
                    // Явная загрузка связанного объекта Car с текущим объектом Order.
                    orderEntry.Reference(x => x.Car).Load();
                }
                foreach (Order order in context.Orders)
                    Console.WriteLine($"{order,57} - {order.Car,-57}");
            }
            Console.ReadLine();
        }
    }
}
