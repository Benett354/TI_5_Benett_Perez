using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class DireccionProveedor
    {
        public int IdDireccion { get; set; }
        public string NitProveedor { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string Comuna { get; set; }
        public string Ciudad { get; set; }

        public DireccionProveedor()
        {
        }

        public DireccionProveedor(string nitProveedor, string calle, string numero, string comuna, string ciudad)
        {
            this.NitProveedor = nitProveedor;
            this.Calle = calle;
            this.Numero = numero;
            this.Comuna = comuna;
            this.Ciudad = ciudad;
        }

        public DireccionProveedor(int idDireccion, string nitProveedor, string calle, string numero, string comuna, string ciudad)
        {
            this.IdDireccion = idDireccion;
            this.NitProveedor = nitProveedor;
            this.Calle = calle;
            this.Numero = numero;
            this.Comuna = comuna;
            this.Ciudad = ciudad;
        }

        public int GuardarDireccionProveedor()
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO DireccionProveedor (NitProveedor, Calle, Numero, Comuna, Ciudad) VALUES (@nitProveedor, @calle, @numero, @comuna, @ciudad)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@nitProveedor", this.NitProveedor);
            cmd.Parameters.AddWithValue("@calle", this.Calle);
            cmd.Parameters.AddWithValue("@numero", this.Numero);
            cmd.Parameters.AddWithValue("@comuna", this.Comuna);
            cmd.Parameters.AddWithValue("@ciudad", this.Ciudad);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public DataTable ListarDireccionesProveedor()
        {
            DataTable dt = new DataTable();
            SqlConnection conex = Conexion.GetConexion().CreaConexion();

            string consulta = "SELECT d.IdDireccion, p.Nombre AS Proveedor, d.Calle, d.Numero, d.Comuna, d.Ciudad, d.NitProveedor FROM DireccionProveedor d INNER JOIN Proveedor p ON d.NitProveedor = p.NitProveedor";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt);
            conex.Close();

            return dt;
        }

        public int ActualizarDireccionProveedor()
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE DireccionProveedor SET NitProveedor = @nitProveedor, Calle = @calle, Numero = @numero, Comuna = @comuna, Ciudad = @ciudad WHERE IdDireccion = @idDireccion";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idDireccion", this.IdDireccion);
            cmd.Parameters.AddWithValue("@nitProveedor", this.NitProveedor);
            cmd.Parameters.AddWithValue("@calle", this.Calle);
            cmd.Parameters.AddWithValue("@numero", this.Numero);
            cmd.Parameters.AddWithValue("@comuna", this.Comuna);
            cmd.Parameters.AddWithValue("@ciudad", this.Ciudad);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public int EliminarDireccionProveedor(int idDireccion)
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM DireccionProveedor WHERE IdDireccion = @idDireccion";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idDireccion", idDireccion);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public DataTable CargarProveedores()
        {
            DataTable dt = new DataTable();
            SqlConnection conex = Conexion.GetConexion().CreaConexion();

            string consulta = "SELECT NitProveedor, Nombre FROM Proveedor";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt);
            conex.Close();

            return dt;
        }
    }
}
