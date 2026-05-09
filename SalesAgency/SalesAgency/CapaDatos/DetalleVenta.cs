using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{

    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Cantidad { get; set; }
        public decimal TotalDetalle { get; set; }

        public DetalleVenta()
        {
        }

        public DetalleVenta(int idVenta, int idProducto, decimal precioVenta, int cantidad, decimal totalDetalle)
        {
            this.IdVenta = idVenta;
            this.IdProducto = idProducto;
            this.PrecioVenta = precioVenta;
            this.Cantidad = cantidad;
            this.TotalDetalle = totalDetalle;
        }

        public DetalleVenta(int idDetalleVenta, int idVenta, int idProducto, decimal precioVenta, int cantidad, decimal totalDetalle)
        {
            this.IdDetalleVenta = idDetalleVenta;
            this.IdVenta = idVenta;
            this.IdProducto = idProducto;
            this.PrecioVenta = precioVenta;
            this.Cantidad = cantidad;
            this.TotalDetalle = totalDetalle;
        }

        public int GuardarDetalleVenta()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO DetalleVenta (IdVenta, IdProducto, PrecioVenta, Cantidad, TotalDetalle) VALUES (@idVenta, @idProducto, @precioVenta, @cantidad, @totalDetalle)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@idVenta", this.IdVenta);
            cmd.Parameters.AddWithValue("@idProducto", this.IdProducto);
            cmd.Parameters.AddWithValue("@precioVenta", this.PrecioVenta);
            cmd.Parameters.AddWithValue("@cantidad", this.Cantidad);
            cmd.Parameters.AddWithValue("@totalDetalle", this.TotalDetalle);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarDetalleVenta()
        {
            SqlConnection conex = null;
            DataTable dtDetalle = new DataTable();

            string consulta = "SELECT d.IdDetalleVenta, d.IdVenta, p.Nombre AS Producto, d.PrecioVenta, d.Cantidad, d.TotalDetalle, d.IdProducto FROM DetalleVenta d INNER JOIN Producto p ON d.IdProducto = p.IdProducto";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daDetalle = new SqlDataAdapter(consulta, conex);
            daDetalle.Fill(dtDetalle);
            conex.Close();

            return dtDetalle;
        }

        public int ActualizarDetalleVenta()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE DetalleVenta SET IdVenta = @idVenta, IdProducto = @idProducto, PrecioVenta = @precioVenta, Cantidad = @cantidad, TotalDetalle = @totalDetalle WHERE IdDetalleVenta = @idDetalleVenta";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idDetalleVenta", this.IdDetalleVenta);
            cmd.Parameters.AddWithValue("@idVenta", this.IdVenta);
            cmd.Parameters.AddWithValue("@idProducto", this.IdProducto);
            cmd.Parameters.AddWithValue("@precioVenta", this.PrecioVenta);
            cmd.Parameters.AddWithValue("@cantidad", this.Cantidad);
            cmd.Parameters.AddWithValue("@totalDetalle", this.TotalDetalle);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarDetalleVenta(int idDetalleVenta)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM DetalleVenta WHERE IdDetalleVenta = @idDetalleVenta";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idDetalleVenta", idDetalleVenta);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable CargarVentas()
        {
            SqlConnection conex = null;
            DataTable dtVenta = new DataTable();

            string consulta = "SELECT IdVenta FROM Venta";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daVenta = new SqlDataAdapter(consulta, conex);
            daVenta.Fill(dtVenta);
            conex.Close();

            return dtVenta;
        }

        public DataTable CargarProductos()
        {
            SqlConnection conex = null;
            DataTable dtProducto = new DataTable();

            string consulta = "SELECT IdProducto, Nombre FROM Producto";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daProducto = new SqlDataAdapter(consulta, conex);
            daProducto.Fill(dtProducto);
            conex.Close();

            return dtProducto;
        }

        public int ActualizarMontoFinalVenta(int idVenta)
        {
            int resultado = 0;
            decimal subtotal = 0;
            decimal descuento = 0;
            decimal montoFinal = 0;

            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string querySubtotal = "SELECT ISNULL(SUM(TotalDetalle), 0) FROM DetalleVenta WHERE IdVenta = @idVenta";
            SqlCommand cmdSubtotal = new SqlCommand(querySubtotal, conexSQL);
            cmdSubtotal.Parameters.AddWithValue("@idVenta", idVenta);

            conexSQL.Open();
            subtotal = Convert.ToDecimal(cmdSubtotal.ExecuteScalar());
            conexSQL.Close();

            conexSQL = Conexion.GetConexion().CreaConexion();
            string queryDescuento = "SELECT ISNULL(Descuento, 0) FROM Venta WHERE IdVenta = @idVenta";
            SqlCommand cmdDescuento = new SqlCommand(queryDescuento, conexSQL);
            cmdDescuento.Parameters.AddWithValue("@idVenta", idVenta);

            conexSQL.Open();
            descuento = Convert.ToDecimal(cmdDescuento.ExecuteScalar());
            conexSQL.Close();

            montoFinal = subtotal - descuento;

            if (montoFinal < 0)
            {
                montoFinal = 0;
            }

            conexSQL = Conexion.GetConexion().CreaConexion();
            string queryUpdate = "UPDATE Venta SET MontoFinal = @montoFinal WHERE IdVenta = @idVenta";
            SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conexSQL);
            cmdUpdate.Parameters.AddWithValue("@idVenta", idVenta);
            cmdUpdate.Parameters.AddWithValue("@montoFinal", montoFinal);

            conexSQL.Open();
            resultado = cmdUpdate.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }


    }

}
