using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FutGestorCurso.Database
{
    internal class Db
    {

        public static MySqlConnection GetConnection()
        {
            string connection = System.Configuration.ConfigurationManager.ConnectionStrings["futdb"].ConnectionString;
            return new MySqlConnection(connection);
        }

    }
}
