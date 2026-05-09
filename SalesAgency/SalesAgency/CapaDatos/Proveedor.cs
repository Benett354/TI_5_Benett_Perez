using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class Proveedor
    {
        public string NitProveedor { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string PaginaWeb { get; set; }

        public Proveedor()
        {
        }

        public Proveedor(string nitProveedor, string nombre, string apellidos, string telefono, string paginaWeb)
        {
            this.NitProveedor = nitProveedor;
            this.Nombre = nombre;
            this.Apellidos = apellidos;
            this.Telefono = telefono;
            this.PaginaWeb = paginaWeb;
        }

        public int GuardarProveedor()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO Proveedor (NitProveedor, Nombre, Apellidos, Telefono, PaginaWeb) VALUES (@nitProveedor, @nombre, @apellidos, @telefono, @paginaWeb)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@nitProveedor", this.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", this.Apellidos);
            cmd.Parameters.AddWithValue("@telefono", this.Telefono);
            cmd.Parameters.AddWithValue("@paginaWeb", this.PaginaWeb);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarProveedores()
        {
            SqlConnection conex = null;
            DataTable dtProveedor = new DataTable();

            string consulta = "SELECT NitProveedor, Nombre, Apellidos, Telefono, PaginaWeb FROM Proveedor";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daProveedor = new SqlDataAdapter(consulta, conex);
            daProveedor.Fill(dtProveedor);
            conex.Close();

            return dtProveedor;
        }

        public int ActualizarProveedor()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE Proveedor SET Nombre = @nombre, Apellidos = @apellidos, Telefono = @telefono, PaginaWeb = @paginaWeb WHERE NitProveedor = @nitProveedor";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@nitProveedor", this.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", this.Apellidos);
            cmd.Parameters.AddWithValue("@telefono", this.Telefono);
            cmd.Parameters.AddWithValue("@paginaWeb", this.PaginaWeb);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarProveedor(string nitProveedor)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM Proveedor WHERE NitProveedor = @nitProveedor";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@nitProveedor", nitProveedor);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }
    }
}
