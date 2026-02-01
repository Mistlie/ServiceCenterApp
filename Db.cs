using Microsoft.Data.SqlClient;

namespace ServiceCenterApp.Data
{
    public static class Db
    {
        private static string _connectionString = string.Empty;

        public static void SetConnection(string login, string password)
        {
            _connectionString = new SqlConnectionStringBuilder
            {
                DataSource = "localhost",
                InitialCatalog = "ServiceCenter",
                UserID = login,
                Password = password,
                TrustServerCertificate = true,
                ConnectTimeout = 30
            }.ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Строка подключения не установлена");
                
            return new SqlConnection(_connectionString);
        }
    }
}