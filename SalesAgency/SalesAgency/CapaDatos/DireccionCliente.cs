using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class DireccionCliente
    {
        public int IdDireccion { get; set; }
        public int IdClientes { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string Comuna { get; set; }
        public string Ciudad { get; set; }

        public DireccionCliente()
        {
        }

        public DireccionCliente(int idClientes, string calle, string numero, string comuna, string ciudad)
        {
            this.IdClientes = idClientes;
            this.Calle = calle;
            this.Numero = numero;
            this.Comuna = comuna;
            this.Ciudad = ciudad;
        }

        public DireccionCliente(int idDireccion, int idClientes, string calle, string numero, string comuna, string ciudad)
        {
            this.IdDireccion = idDireccion;
            this.IdClientes = idClientes;
            this.Calle = calle;
            this.Numero = numero;
            this.Comuna = comuna;
            this.Ciudad = ciudad;
        }

        public int GuardarDireccionCliente()
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO DireccionCliente (IdClientes, Calle, Numero, Comuna, Ciudad) VALUES (@idClientes, @calle, @numero, @comuna, @ciudad)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@idClientes", this.IdClientes);
            cmd.Parameters.AddWithValue("@calle", this.Calle);
            cmd.Parameters.AddWithValue("@numero", this.Numero);
            cmd.Parameters.AddWithValue("@comuna", this.Comuna);
            cmd.Parameters.AddWithValue("@ciudad", this.Ciudad);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public DataTable ListarDireccionesCliente()
        {
            DataTable dt = new DataTable();
            SqlConnection conex = Conexion.GetConexion().CreaConexion();

            string consulta = "SELECT d.IdDireccion, c.Nombre AS Cliente, d.Calle, d.Numero, d.Comuna, d.Ciudad, d.IdClientes FROM DireccionCliente d INNER JOIN Clientes c ON d.IdClientes = c.IdClientes";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt);
            conex.Close();

            return dt;
        }

        public int ActualizarDireccionCliente()
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE DireccionCliente SET IdClientes = @idClientes, Calle = @calle, Numero = @numero, Comuna = @comuna, Ciudad = @ciudad WHERE IdDireccion = @idDireccion";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idDireccion", this.IdDireccion);
            cmd.Parameters.AddWithValue("@idClientes", this.IdClientes);
            cmd.Parameters.AddWithValue("@calle", this.Calle);
            cmd.Parameters.AddWithValue("@numero", this.Numero);
            cmd.Parameters.AddWithValue("@comuna", this.Comuna);
            cmd.Parameters.AddWithValue("@ciudad", this.Ciudad);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public int EliminarDireccionCliente(int idDireccion)
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM DireccionCliente WHERE IdDireccion = @idDireccion";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idDireccion", idDireccion);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public DataTable CargarClientes()
        {
            DataTable dt = new DataTable();
            SqlConnection conex = Conexion.GetConexion().CreaConexion();

            string consulta = "SELECT IdClientes, Nombre FROM Clientes";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt);
            conex.Close();

            return dt;
        }
    }
}
