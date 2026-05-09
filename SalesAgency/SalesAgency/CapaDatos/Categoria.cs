using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesAgency.CapaDatos
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public Categoria()
        {
        }

        public Categoria(string nombre, string descripcion)
        {
            this.Nombre = nombre;
            this.Descripcion = descripcion;
        }

        public Categoria(int idCategoria, string nombre, string descripcion)
        {
            this.IdCategoria = idCategoria;
            this.Nombre = nombre;
            this.Descripcion = descripcion;
        }

        public int GuardarCategoria()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryInsert = "INSERT INTO Categoria (Nombre, Descripcion) VALUES (@nombre, @descripcion)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", this.Descripcion);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarCategorias()
        {
            SqlConnection conex = null;
            DataTable dtCategoria = new DataTable();

            string consulta = "SELECT IdCategoria, Nombre, Descripcion FROM Categoria";
            conex = Conexion.GetConexion().CreaConexion();

            SqlDataAdapter daCategoria = new SqlDataAdapter(consulta, conex);
            daCategoria.Fill(dtCategoria);
            conex.Close();

            return dtCategoria;
        }

        public int ActualizarCategoria()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryUpdate = "UPDATE Categoria SET Nombre = @nombre, Descripcion = @descripcion WHERE IdCategoria = @idCategoria";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idCategoria", this.IdCategoria);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", this.Descripcion);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarCategoria(int idCategoria)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().CreaConexion();

            string queryDelete = "DELETE FROM Categoria WHERE IdCategoria = @idCategoria";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idCategoria", idCategoria);

            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }
    }
}
