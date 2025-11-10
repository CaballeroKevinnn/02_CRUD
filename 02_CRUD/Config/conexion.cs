

namespace _02_CRUD.Config
{
    using System.Data.SqlClient;    
    public class conexion
    {
        private readonly string cadena_conexion =
                   "server=DESKTOP-4BT9EAP;uid=sa;database=cuarto25m26";
        public SqlConnection obtenerConexion() {  
            SqlConnection sqlconection = new SqlConnection(cadena_conexion);
            return sqlconection;

                

        }   
    }
}
