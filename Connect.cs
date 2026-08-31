using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Aplikasi_Parkir
{
    internal class Connect
    {
        public SqlConnection GetConn()
        {
            SqlConnection Conn = new SqlConnection();
            Conn.ConnectionString =
                "Data source = DESKTOP-PEMFA9Q\\SQLEXPRESS; " +
                "initial catalog = DB_Parkir; " +
                "integrated security = true";
            return Conn;
        }
    }
}
