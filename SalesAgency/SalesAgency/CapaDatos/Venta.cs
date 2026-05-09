using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{

    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdClientes { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Descuento { get; set; }
        public decimal MontoFinal { get; set; }

        public Venta()
        {
        }

        public Venta(int idClientes, DateTime fecha, decimal descuento, decimal montoFinal)
        {
            this.IdClientes = idClientes;
            this.Fecha = fecha;
            this.Descuento = descuento;
            this.MontoFinal = montoFinal;
        }

        public Venta(int idVenta, int idClientes, DateTime fecha, decimal descuento, decimal montoFinal)
        {
            this.IdVenta = idVenta;
            this.IdClientes = idClientes;
            this.Fecha = fecha;
            this.Descuento = descuento;
            this.MontoFinal = montoFinal;
        }

        public int GuardarVenta()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO Venta (IdClientes, Fecha, Descuento, MontoFinal) VALUES (@idClientes, @fecha, @descuento, @montoFinal)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@idClientes", this.IdClientes);
            cmd.Parameters.AddWithValue("@fecha", this.Fecha);
            cmd.Parameters.AddWithValue("@descuento", this.Descuento);
            cmd.Parameters.AddWithValue("@montoFinal", this.MontoFinal);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarVentas()
        {
            SqlConnection conex = null;
            DataTable dtVenta = new DataTable();

            string consulta = "SELECT v.IdVenta, c.Nombre AS Cliente, v.Fecha, v.Descuento, v.MontoFinal, v.IdClientes FROM Venta v INNER JOIN Clientes c ON v.IdClientes = c.IdClientes";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daVenta = new SqlDataAdapter(consulta, conex);
            daVenta.Fill(dtVenta);
            conex.Close();

            return dtVenta;
        }

        public int ActualizarVenta()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE Venta SET IdClientes = @idClientes, Fecha = @fecha, Descuento = @descuento, MontoFinal = @montoFinal WHERE IdVenta = @idVenta";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idVenta", this.IdVenta);
            cmd.Parameters.AddWithValue("@idClientes", this.IdClientes);
            cmd.Parameters.AddWithValue("@fecha", this.Fecha);
            cmd.Parameters.AddWithValue("@descuento", this.Descuento);
            cmd.Parameters.AddWithValue("@montoFinal", this.MontoFinal);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarVenta(int idVenta)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM Venta WHERE IdVenta = @idVenta";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idVenta", idVenta);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable CargarClientes()
        {
            SqlConnection conex = null;
            DataTable dtCliente = new DataTable();

            string consulta = "SELECT IdClientes, Nombre FROM Clientes";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daCliente = new SqlDataAdapter(consulta, conex);
            daCliente.Fill(dtCliente);
            conex.Close();

            return dtCliente;
        }
    }

}
