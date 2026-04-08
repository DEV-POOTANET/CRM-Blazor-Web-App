namespace CRM;
using Npgsql;

public class MyConnection
{
        public NpgsqlConnection GetConnection()
        {
                string strConn = "Host=localhost;Username=admin;Password=admin123;Database=crmdb";
                var conn = new NpgsqlConnection(strConn);
                conn.Open();
                return conn;
        }
}