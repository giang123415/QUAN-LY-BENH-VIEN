using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;


namespace QuanLyBV
{
    internal class Global
    {
        public static String getConnectionString()
        {

            String getstr = ConfigurationManager.ConnectionStrings["QLBenhVien"].ConnectionString;
            return getstr;
        }

        public static SqlConnection GetConnection()
        {
            String conn_str = getConnectionString();
            SqlConnection conn = new SqlConnection(conn_str);
            if (conn.State != System.Data.ConnectionState.Open)
                conn.Open();

            return conn;
        }

    }
}
