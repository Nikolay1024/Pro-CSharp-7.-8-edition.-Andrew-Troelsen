using System;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;

namespace DataProviderFactoryApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=> Фабрика поставщиков данных");
            // Получить поставщика данных и строку подключения из файла *.config.
            string dataProvider = ConfigurationManager.AppSettings["Provider"];
            string connectionString = ConfigurationManager.ConnectionStrings["AutoLot"].ConnectionString;
            // Получить фабрику поставщика данных.
            DbProviderFactory providerFactory = DbProviderFactories.GetFactory(dataProvider);
            // Получить объект подключения.
            using (DbConnection сonnection = providerFactory.CreateConnection())
            {
                if (сonnection == null)
                {
                    ShowError("Connection");
                    return;
                }
                Console.WriteLine($"Тип объекта подключения: {сonnection.GetType().Name}.");
                сonnection.ConnectionString = connectionString;
                сonnection.Open();
                if (сonnection is SqlConnection sqlConnection)
                    Console.WriteLine($"Версия SQL Server: {sqlConnection.ServerVersion}.");
                // Создать объект команды.
                using (DbCommand command = providerFactory.CreateCommand())
                {
                    if (command == null)
                    {
                        ShowError("Command");
                        return;
                    }
                    Console.WriteLine($"Тип объекта команды: {command.GetType().Name}.");
                    command.Connection = сonnection;
                    command.CommandText = "SELECT * FROM Inventory";
                    // Вывести данные с помощью объекта чтения данных.
                    using (DbDataReader dataReader = command.ExecuteReader())
                    {
                        Console.WriteLine($"Тип объекта чтения данных: {dataReader.GetType().Name}.");
                        Console.WriteLine("***** SELECT * FROM Inventory *****");
                        while (dataReader.Read())
                            Console.WriteLine($"-> Машина с CarId={dataReader["CarId"]} марки Make={dataReader["Make"]}.");
                    }
                }
                Console.ReadKey();
            }
        }

        static void ShowError(string objectName)
        {
            Console.WriteLine($"Возникла проблема с созданием объекта: {objectName}.");
            Console.ReadKey();
        }
    }
}
