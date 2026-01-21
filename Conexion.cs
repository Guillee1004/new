using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Conexion
    {
        public static SqlConnection getConexion()
        {
            //Cadena de conexion: ruta
            //LC212\SQLEXPRESS
            string cadenaConexion = "Data Source=LC227\\SQLEXPRESS; Initial Catalog=DB_Clubs; " +
                "Integrated Security=true; TrustServerCertificate=True";

            //string cadenaConexion = "data source = 192.168.216.223; Initial catalog=DB_Clubs;" +
            //    "user id=BD_VALDIVIA; password=12345; TrustServerCertificate=True";


            return new SqlConnection(cadenaConexion);
        }
    }
}
