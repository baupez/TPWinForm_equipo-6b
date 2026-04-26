using System.Data.SqlClient;

namespace CatalogoApp.Data
{
    public static class DatabaseHelper
    {
        public static string ConnectionString = "Server=localhost\\SQLEXPRESS01;Database=CATALOGO_P3_DB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}