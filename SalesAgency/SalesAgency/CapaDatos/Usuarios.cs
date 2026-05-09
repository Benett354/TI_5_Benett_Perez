//usuario login
using System;
using System.Data.SqlClient;

namespace SalesAgency.CapaDatos
{
    public class Usuarios
    {
        public int IdUsuarios { get; set; }
        public string Usuario { get; set; }
        public string Pasword { get; set; }

        public Usuarios(string usuario, string pasword)
        {
            Usuario = usuario;
            Pasword = pasword;
        }

        public Usuarios()
        {
        }

        public bool login(string usuario, string pasword)
        {
            string nombreUsuario = string.Empty;

            using (SqlConnection sqlConnection = Conexion.GetConexion().CreaConexion())
            {
                string querylogin = "select Nombre from Usuario where Nombre = @nombre and Pasword = @pasword";
                SqlCommand cmd = new SqlCommand(querylogin, sqlConnection);
                cmd.Parameters.AddWithValue("@nombre", usuario);
                cmd.Parameters.AddWithValue("@pasword", pasword);

                sqlConnection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    nombreUsuario = reader["Nombre"].ToString();
                }

                reader.Close();
            }

            if (nombreUsuario != string.Empty)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}