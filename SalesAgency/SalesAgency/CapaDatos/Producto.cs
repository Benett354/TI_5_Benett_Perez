using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }
        public string NitProveedor { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioActual { get; set; }
        public int Stock { get; set; }

        public Producto()
        {
        }

        public Producto(int idCategoria, string nitProveedor, string nombre, decimal precioActual, int stock)
        {
            this.IdCategoria = idCategoria;
            this.NitProveedor = nitProveedor;
            this.Nombre = nombre;
            this.PrecioActual = precioActual;
            this.Stock = stock;
        }

        public Producto(int idProducto, int idCategoria, string nitProveedor, string nombre, decimal precioActual, int stock)
        {
            this.IdProducto = idProducto;
            this.IdCategoria = idCategoria;
            this.NitProveedor = nitProveedor;
            this.Nombre = nombre;
            this.PrecioActual = precioActual;
            this.Stock = stock;
        }

        public int GuardarProducto()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO Producto (IdCategoria, NitProveedor, Nombre, PrecioActual, Stock) VALUES (@idCategoria, @nitProveedor, @nombre, @precioActual, @stock)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@idCategoria", this.IdCategoria);
            cmd.Parameters.AddWithValue("@nitProveedor", this.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@precioActual", this.PrecioActual);
            cmd.Parameters.AddWithValue("@stock", this.Stock);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarProductos()
        {
            SqlConnection conex = null;
            DataTable dtProducto = new DataTable();

            string consulta = "SELECT p.IdProducto, c.Nombre AS Categoria, pr.Nombre AS Proveedor, p.Nombre, p.PrecioActual, p.Stock, p.IdCategoria, p.NitProveedor FROM Producto p INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria INNER JOIN Proveedor pr ON p.NitProveedor = pr.NitProveedor";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daProducto = new SqlDataAdapter(consulta, conex);
            daProducto.Fill(dtProducto);
            conex.Close();

            return dtProducto;
        }

        public int ActualizarProducto()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE Producto SET IdCategoria = @idCategoria, NitProveedor = @nitProveedor, Nombre = @nombre, PrecioActual = @precioActual, Stock = @stock WHERE IdProducto = @idProducto";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idProducto", this.IdProducto);
            cmd.Parameters.AddWithValue("@idCategoria", this.IdCategoria);
            cmd.Parameters.AddWithValue("@nitProveedor", this.NitProveedor);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@precioActual", this.PrecioActual);
            cmd.Parameters.AddWithValue("@stock", this.Stock);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarProducto(int idProducto)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM Producto WHERE IdProducto = @idProducto";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idProducto", idProducto);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable CargarCategorias()
        {
            SqlConnection conex = null;
            DataTable dtCategoria = new DataTable();

            string consulta = "SELECT IdCategoria, Nombre FROM Categoria";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daCategoria = new SqlDataAdapter(consulta, conex);
            daCategoria.Fill(dtCategoria);
            conex.Close();

            return dtCategoria;
        }

        public DataTable CargarProveedores()
        {
            SqlConnection conex = null;
            DataTable dtProveedor = new DataTable();

            string consulta = "SELECT NitProveedor, Nombre FROM Proveedor";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daProveedor = new SqlDataAdapter(consulta, conex);
            daProveedor.Fill(dtProveedor);
            conex.Close();

            return dtProveedor;
        }
    }
}
