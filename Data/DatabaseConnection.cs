
using System.Data.SqlClient;

namespace InventoryTrackingSystem.Data
{
    public class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Server=ISABELS;Database=InventoryTrackingDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
