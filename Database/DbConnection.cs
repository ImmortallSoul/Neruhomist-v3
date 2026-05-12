using Microsoft.Data.SqlClient;

namespace RealEstateARM.Database
{
    public static class DbConnection
    {
        public static string ConnectionString { get; set; }

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}