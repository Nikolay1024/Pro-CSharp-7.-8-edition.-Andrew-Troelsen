using AutoLotDataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace AutoLotDataAccessLayer.DataOperations
{
    public class InventoryDAL
    {
        SqlConnection SqlConnection = null;
        readonly string ConnectionString = string.Empty;

        public InventoryDAL()
            : this(ConfigurationManager.ConnectionStrings["AutoLotSqlProvider"].ConnectionString)
        { }
        public InventoryDAL(string connectionString)
            => ConnectionString = connectionString;

        void OpenConnection()
        {
            SqlConnection = new SqlConnection(ConnectionString);
            SqlConnection.Open();
        }
        void CloseConnection()
        {
            if (SqlConnection?.State != ConnectionState.Closed)
                SqlConnection?.Close();
        }

        public List<Car> ReadAllCars()
        {
            OpenConnection();
            // Здесь будут храниться записи.
            var inventory = new List<Car>();
            // Подготовить объект команды.
            using (var sqlCommand = new SqlCommand("SELECT * FROM Inventory", SqlConnection))
            using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
                while (sqlDataReader.Read())
                    inventory.Add(new Car()
                    {
                        CarId = (int)sqlDataReader["CarId"],
                        Make = (string)sqlDataReader["Make"],
                        Color = (string)sqlDataReader["Color"],
                        Name = (string)sqlDataReader["Name"],
                    });
            return inventory;
        }
        public Car ReadCar(int carId)
        {
            OpenConnection();
            Car car = null;
            string cmdText = "SELECT * FROM Inventory WHERE CarId = @CarId";
            using (var sqlCommand = new SqlCommand(cmdText, SqlConnection))
            {
                sqlCommand.Parameters.Add(new SqlParameter("@CarId", SqlDbType.Int) { Value = carId });
                using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection))
                    if (sqlDataReader.Read())
                        car = new Car()
                        {
                            CarId = (int)sqlDataReader["CarId"],
                            Make = (string)sqlDataReader["Make"],
                            Color = (string)sqlDataReader["Color"],
                            Name = (string)sqlDataReader["Name"],
                        };
            }
            return car;
        }
        public void CreateCar(Car car)
        {
            OpenConnection();
            // Обратите внимание на "@параметры заполнители" в запросе SQL.
            string cmdText = "INSERT Inventory (Make, Color, Name) VALUES (@Make, @Color, @Name)";
            // Эта команда будет иметь внутренние параметры.
            using (var sqlCommand = new SqlCommand(cmdText, SqlConnection))
            {
                // Заполнить коллекцию параметров.
                sqlCommand.Parameters.AddRange(new SqlParameter[]
                {
                    new SqlParameter("@Make", SqlDbType.NVarChar, 50) { Value = car.Make },
                    new SqlParameter("@Color", SqlDbType.NVarChar, 50) { Value = car.Color },
                    new SqlParameter("@Name", SqlDbType.NVarChar, 50) { Value = car.Name },
                });
                sqlCommand.ExecuteNonQuery();
            }
            CloseConnection();
        }
        public void DeleteCar(int carId)
        {
            OpenConnection();
            // Получить идентификатор автомобиля, подлежащего удалению, и удалить запись о нем.
            string cmdText = "DELETE FROM Inventory WHERE CarId = @CarId";
            using (var sqlCommand = new SqlCommand(cmdText, SqlConnection))
            {
                sqlCommand.Parameters.Add(new SqlParameter("@CarId", SqlDbType.Int) { Value = carId });
                try
                {
                    sqlCommand.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    throw new Exception("Этот автомобиль уже заказан!", ex);
                }
                finally
                {
                    CloseConnection();
                }
            }
            CloseConnection();
        }
        public void UpdateCarName(int carId, string newCarName)
        {
            OpenConnection();
            // Получить идентификатор автомобиля для модификации дружественного имени.
            string cmdText = "UPDATE Inventory SET Name = @NewCarName WHERE CarId = @CarId";
            using (var sqlCommand = new SqlCommand(cmdText, SqlConnection))
            {
                sqlCommand.Parameters.AddRange(new SqlParameter[]
                {
                    new SqlParameter("@NewCarName", SqlDbType.NVarChar, 50) { Value = newCarName },
                    new SqlParameter("@CarId", SqlDbType.Int) { Value = carId },
                });
                sqlCommand.ExecuteNonQuery();
            }
            CloseConnection();
        }
        public string ReadCarName(int carId)
        {
            OpenConnection();
            string carName = string.Empty;
            // Установить имя хранимой процедуры.
            using (var sqlCommand = new SqlCommand("ReadCarName", SqlConnection))
            {
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.AddRange(new SqlParameter[]
                {
                    // Входной параметр.
                    new SqlParameter("@CarId", SqlDbType.Int) { Value = carId },
                    // Выходной параметр.
                    new SqlParameter("@CarName", SqlDbType.NVarChar, 50) { Direction = ParameterDirection.Output },
                });

                // Выполнить хранимую процедуру.
                sqlCommand.ExecuteNonQuery();
                // Возвратить выходной параметр.
                carName = (string)sqlCommand.Parameters["@CarName"].Value;
            }
            CloseConnection();
            return carName;
        }
        public void MoveCustomerToCreditRisk(bool throwEx, int customerId)
        {
            OpenConnection();
            // Первым делом найти текущее имя по идентификатору клиента.
            string firstName = string.Empty;
            string lastName = string.Empty;
            using (var sqlCmdSelect = new SqlCommand("SELECT * FROM Customers WHERE CustomerId = @CustomerId", SqlConnection))
            {
                sqlCmdSelect.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = customerId });
                using (SqlDataReader sqlDataReader = sqlCmdSelect.ExecuteReader())
                {
                    if (sqlDataReader.HasRows)
                    {
                        sqlDataReader.Read();
                        firstName = (string)sqlDataReader["FirstName"];
                        lastName = (string)sqlDataReader["LastName"];
                    }
                    else
                    {
                        CloseConnection();
                        return;
                    }
                }
            }

            // Создать объекты команд, которые представляют каждый шаг операции.
            using (SqlCommand sqlCmdDelete = new SqlCommand("DELETE FROM Customers WHERE CustomerId = @CustomerId", SqlConnection),
                sqlCmdInsert = new SqlCommand("INSERT CreditRisks (FirstName, LastName) VALUES (@FirstName, @LastName)", SqlConnection))
            {
                sqlCmdDelete.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = customerId });
                sqlCmdInsert.Parameters.AddRange(new SqlParameter[]
                {
                    new SqlParameter("@FirstName", SqlDbType.NVarChar, 50) { Value = firstName },
                    new SqlParameter("@LastName", SqlDbType.NVarChar, 50) { Value = lastName },
                });
                // Начать транзакцию базы данных с помощью объекта подключения.
                using (SqlTransaction sqlTransaction = SqlConnection.BeginTransaction())
                {
                    // Включить команды в транзакцию.
                    sqlCmdInsert.Transaction = sqlTransaction;
                    sqlCmdDelete.Transaction = sqlTransaction;
                    try
                    {
                        // Выполнить команды.
                        sqlCmdInsert.ExecuteNonQuery();
                        sqlCmdDelete.ExecuteNonQuery();
                        // Эмулировать ошибку.
                        if (throwEx)
                            throw new Exception("Возникла ошибка, связанная с базой данных! Откат транзакции...");
                        // Зафиксировать транзакцию.
                        sqlTransaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        // Любая ошибка приведет к откату транзакции.
                        sqlTransaction.Rollback();
                    }
                    finally
                    {
                        CloseConnection();
                    }
                }
            }
        }
    }
}