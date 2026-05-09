using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class TelefonoCliente
    {
        public int IdTelefono { get; set; }
        public int IdClientes { get; set; }
        public string NumeroTelefono { get; set; }

        public TelefonoCliente()
        {
        }

        public TelefonoCliente(int idClientes, string numeroTelefono)
        {
            this.IdClientes = idClientes;
            this.NumeroTelefono = numeroTelefono;
        }

        public TelefonoCliente(int idTelefono, int idClientes, string numeroTelefono)
        {
            this.IdTelefono = idTelefono;
            this.IdClientes = idClientes;
            this.NumeroTelefono = numeroTelefono;
        }

        public int GuardarTelefonoCliente()
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO TelefonoCliente (IdClientes, NumeroTelefono) VALUES (@idClientes, @numeroTelefono)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@idClientes", this.IdClientes);
            cmd.Parameters.AddWithValue("@numeroTelefono", this.NumeroTelefono);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public DataTable ListarTelefonosCliente()
        {
            DataTable dt = new DataTable();
            SqlConnection conex = Conexion.GetConexion().CreaConexion();

            string consulta = "SELECT t.IdTelefono, c.Nombre AS Cliente, t.NumeroTelefono, t.IdClientes FROM TelefonoCliente t INNER JOIN Clientes c ON t.IdClientes = c.IdClientes";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);
            da.Fill(dt);
            conex.Close();

            return dt;
        }

        public int ActualizarTelefonoCliente()
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE TelefonoCliente SET IdClientes = @idClientes, NumeroTelefono = @numeroTelefono WHERE IdTelefono = @idTelefono";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idTelefono", this.IdTelefono);
            cmd.Parameters.AddWithValue("@idClientes", this.IdClientes);
            cmd.Parameters.AddWithValue("@numeroTelefono", this.NumeroTelefono);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public int EliminarTelefonoCliente(int idTelefono)
        {
            int resultado = 0;
            SqlConnection conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM TelefonoCliente WHERE IdTelefono = @idTelefono";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idTelefono", idTelefono);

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
