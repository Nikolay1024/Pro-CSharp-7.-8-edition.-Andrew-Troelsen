using AutoLotDataAccessLayer.BulkImport;
using AutoLotDataAccessLayer.DataOperations;
using AutoLotDataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoLotClient
{
    class Program
    {
        static readonly InventoryDAL DAL = new InventoryDAL();
        static void Main()
        {
            Console.WriteLine("=> Работа с запросами создания, обновления и удаления");
            ReadAllCars();
            ReadCar();
            DeleteCar();
            CreateCar();
            UpdateCarName();
            ReadCarName();

            Console.WriteLine("=> Понятие транзакции базы данных");
            MoveCustomerToCreditRisk();

            Console.WriteLine("=> Массовое копирование данных");
            DoBulkCopy();
        }

        static void ReadAllCars()
        {
            Console.WriteLine("-> List<Car> ReadAllCars()");
            foreach (Car car in DAL.ReadAllCars())
                Console.WriteLine(car);
            Console.ReadLine();
        }
        static void ReadCar()
        {
            Console.WriteLine("-> Car ReadCar(int carId)");
            Console.WriteLine(DAL.ReadCar(1));
            Console.ReadLine();
        }
        static void DeleteCar()
        {
            try
            {
                Console.WriteLine("-> void DeleteCar(int carId)");
                int carRustyId = DAL.ReadAllCars().First(c => c.Name == "Rusty").CarId;
                DAL.DeleteCar(carRustyId);
                Console.WriteLine("Запись об автомобиле удалена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Возникло исключение: {ex.Message}");
            }
            ReadAllCars();
        }
        static void CreateCar()
        {
            Console.WriteLine("-> void CreateCar(Car car)");
            DAL.CreateCar(new Car("Ford", "Rust", "Rusty"));
            ReadAllCars();
        }
        static void UpdateCarName()
        {
            Console.WriteLine("-> void UpdateCarName(int carId, string newCarName)");
            string newCarName = DAL.ReadCarName(1) == "Zippy" ? "NewZippy" : "Zippy";
            DAL.UpdateCarName(1, newCarName);
            ReadAllCars();
        }
        static void ReadCarName()
        {
            Console.WriteLine("-> string ReadCarName(int carId)");
            Console.WriteLine(DAL.ReadCarName(1));
            Console.ReadLine();
        }
        static void MoveCustomerToCreditRisk()
        {
            Console.Write("Хотите ли вы сгенерировать исключение во время выполнения транзакции? (Y или N): ");
            bool throwEx = Console.ReadLine()?.ToUpper() == "Y";
            // Переместить клиента (customerId = 1), в таблицу ненадежных заемщиков кредита.
            DAL.MoveCustomerToCreditRisk(throwEx, customerId: 1);
            Console.WriteLine("Результаты ищите в таблице CreditRisk.");
            Console.ReadLine();
        }
        static void DoBulkCopy()
        {
            var cars = new List<Car>()
            {
                new Car("Honda", "Blue", "MyCar1"),
                new Car("Volvo", "Red", "MyCar2"),
                new Car("VW", "White", "МуСагЗ"),
                new Car("Toyota", "Yellow", "MyCar4"),
            };
            ProcessBulkImport.ExecuteBulkImport<Car>(cars, "Inventory");
            ReadAllCars();
        }
    }
}