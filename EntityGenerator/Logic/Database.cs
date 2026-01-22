using EntityGenerator.DataModel;
using EntityGenerator.Exceptions;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EntityGenerator.Logic
{
    public class Database : IDisposable
    {
        public OracleConnection connection;

        public void Connect(UserCredentials credentials)
        {
            if (string.IsNullOrEmpty(credentials.UserName) || string.IsNullOrEmpty(credentials.Password))
            {
                throw new UserException("Nie określono nazwy użytkownika lub hasła");
            }

            string connectionString = $"Data Source=dev_pulpit;User Id={credentials.UserName};Password={credentials.Password};";
            try
            {
                connection = new OracleConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                throw new UserException(ex.Message);
            }
        }

        public IEnumerable<string> LoadTables()
        {
            if (!IsOpen())
            {
                throw new UserException("Połączenie z bazą danych nie istnieje");
            }

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "select TABLE_NAME from USER_TABLES order by TABLE_NAME";
                var reader = cmd.ExecuteReader();
                if (!reader.HasRows)
                {
                    return Enumerable.Empty<string>();
                }

                List<string> tables = new List<string>() { string.Empty };
                while (reader.Read())
                {
                    tables.Add(reader.GetString(0));
                }
                
                return tables;
            }
        }

        public bool IsOpen()
        {
            return connection != null;
        }

        public void Dispose()
        {
            if (IsOpen())
            {
                connection.Dispose();
            }
        }
    }
}
