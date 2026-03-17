using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace projekat_2026_Milos_Pusic
{
    class Konekcija
    {
        static public SqlConnection Connect()
        {
            string CS;

            CS = ConfigurationManager.ConnectionStrings["skola"].ConnectionString;
            SqlConnection conn = new SqlConnection(CS);
            return conn; 
        }
    }
}
