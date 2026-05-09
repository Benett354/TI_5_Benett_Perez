//CONEXION
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class Conexion
    {
        private string BaseDatos;
        private string Servidor;


        private static Conexion con = null;
        private Conexion()
        {
            this.BaseDatos = "SalesAgency";
            this.Servidor = "asus";

        }

        public SqlConnection CreaConexion()
        {
            SqlConnection cadConex = new SqlConnection();
            cadConex.ConnectionString = "Server=" + this.Servidor +
                                        "; Database=" + this.BaseDatos +
                                        "; integrated security=True";
            return cadConex;
        }

        public static Conexion GetConexion()
        {
            if (con == null)
            {
                con = new Conexion();
                
            }
            return con;
        }



    }
}
