using System;
using System.Configuration;
using System.Data.SqlClient;

namespace AutoLotDataReaderApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=> Полный пример фабрики поставщиков данных");
            string connectionString = ConfigurationManager.ConnectionStrings["AutoLot"].ConnectionString;
            // Создать строку подключения с помощью объекта построителя.
            var sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString)
            {
                DataSource = @"DESKTOP-NIK\SQLEXPRESS",
                InitialCatalog = "AutoLot",
                ConnectTimeout = 30,
                IntegratedSecurity = true,
            };
            // Создать и открыть подключение.
            using (var sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
            {
                sqlConnection.Open();
                ShowConnectionStatus(sqlConnection);
                // Создать объект команды SQL.
                // Получить объект чтения данных с помощью ExecuteReader().
                using (var sqlCommand = new SqlCommand("SELECT * FROM Inventory; SELECT * FROM Customers;", sqlConnection))
                using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                {
                    Console.WriteLine($"*****Запрос: {sqlCommand.CommandText}*****");
                    do
                    {
                        // Перемещает SqlDataReader к следующей записи.
                        while (sqlDataReader.Read())
                        {
                            Console.Write("-> ");
                            for (int i = 0; i < sqlDataReader.FieldCount; i++)
                                Console.Write($"{sqlDataReader.GetName(i)}: {sqlDataReader.GetValue(i)}; ");
                            Console.WriteLine();
                        }
                    }
                    // При чтении результатов пакетных SQL-транзакций перемещает
                    // средство чтения данных на следующий результат.
                    while (sqlDataReader.NextResult());
                }
            }
            Console.ReadLine();
        }

        static void ShowConnectionStatus(SqlConnection sqlConnection)
        {
            Console.WriteLine("*****Сведения о объекте подключения*****");
            Console.WriteLine($"-> Версия SQL Server: {sqlConnection.ServerVersion}");
            Console.WriteLine($"-> Имя экземпляра SQL Server: {sqlConnection.DataSource}");
            Console.WriteLine($"-> Имя базы данных: {sqlConnection.Database}");
            Console.WriteLine($"-> Таймаут: {sqlConnection.ConnectionTimeout}");
            Console.WriteLine($"-> Состояние: {sqlConnection.State}\n");
        }
    }
}
