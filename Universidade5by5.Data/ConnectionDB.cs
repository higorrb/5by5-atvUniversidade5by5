using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string ConnectionString = null;

        public static SqlConnection CreatreConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
