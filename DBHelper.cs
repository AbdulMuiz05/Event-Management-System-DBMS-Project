using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsApp4
{
    public static class DBHelper
    {
        private static string connStr =
     "User Id=SYSTEM1;Password=oracle123;Data Source=localhost:1521/XE;";

        public static OracleConnection GetConnection()
        {
            OracleConnection conn = new OracleConnection(connStr);
            conn.Open();
            return conn;
        }
    }
}