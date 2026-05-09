//clientes
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class Cliente
    {
        public int IdClientes { get; set; }
        public string Nit { get; set; }
        public string Nombre { get; set; }
        public string Apelliodos { get; set; }

        public Cliente()
        {
        }

        public Cliente(string nit, string nombre, string apellidos)
        {
            this.Nit = nit;
            this.Nombre = nombre;
            this.Apelliodos = apellidos;
        }

        public Cliente(int idClientes, string nit, string nombre, string apellidos)
        {
            this.IdClientes = idClientes;
            this.Nit = nit;
            this.Nombre = nombre;
            this.Apelliodos = apellidos;
        }

        public int GuardarCliente()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO Clientes (NIT, Nombre, Apellidos) VALUES (@nit, @nombre, @apellidos)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@nit", this.Nit);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", this.Apelliodos);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarClientes()
        {
            SqlConnection conex = null;
            DataTable dtClientes = new DataTable();

            string consulta = "SELECT IdClientes, NIT, Nombre, Apellidos FROM Clientes";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daCliente = new SqlDataAdapter(consulta, conex);
            daCliente.Fill(dtClientes);
            conex.Close();

            return dtClientes;
        }

        public int ActualizarCliente()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE Clientes SET NIT = @nit, Nombre = @nombre, Apellidos = @apellidos WHERE IdClientes = @id";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@id", this.IdClientes);
            cmd.Parameters.AddWithValue("@nit", this.Nit);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", this.Apelliodos);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarCliente(int IdCliente)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM Clientes WHERE IdClientes = @ID";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@ID", IdCliente);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }
    }
}