using System.Data.SqlClient;

namespace StayEase.Helpers
{
    public static class DBHelper
    {
        private static string connStr =
            @"Server=DESKTOP-KKG9A46\SQLEXPRESS;Database=StayEaseDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}