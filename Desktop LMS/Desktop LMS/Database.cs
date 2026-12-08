using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desktop_LMS
{
    class Database
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                @"Data Source=DESKTOP-MSDRV7L;
                Initial Catalog=LibraryDB;
                Integrated Security=True;
                TrustServerCertificate=True";

            SqlConnection con = new SqlConnection(connectionString);

            return con;
        }
    }
}
