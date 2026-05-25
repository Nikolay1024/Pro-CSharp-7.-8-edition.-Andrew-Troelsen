using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace AutoLotDataAccessLayer.BulkImport
{
    public static class ProcessBulkImport
    {
        static SqlConnection SqlConnection;
        static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["AutoLotSqlProvider"].ConnectionString;

        static void OpenConnection()
        {
            SqlConnection = new SqlConnection(ConnectionString);
            SqlConnection.Open();
        }
        static void CloseConnection()
        {
            if (SqlConnection?.State != ConnectionState.Closed)
                SqlConnection?.Close();
        }
        public static void ExecuteBulkImport<T>(IEnumerable<T> records, string tableName)
        {
            OpenConnection();
            using (SqlConnection sqlConnection = SqlConnection)
            using (var sqlBulkCopy = new SqlBulkCopy(sqlConnection) { DestinationTableName = tableName })
            using (var dataReaderCustom = new DataReaderCustom<T>(records.ToList()))
            {
                try
                {
                    sqlBulkCopy.WriteToServer(dataReaderCustom);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    CloseConnection();
                }
            }
        }
    }
}
