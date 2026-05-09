using SalesAgency.CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesAgency
{
    public partial class FrmCategoria : Form
    {
        int idCategoriaSeleccionada = 0;
        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            ListarDatos();
        }

        private void ConfigurarLista()
        {
            lstCategorias.View = View.Details;
            lstCategorias.FullRowSelect = true;
            lstCategorias.GridLines = true;

            if (lstCategorias.Columns.Count == 0)
            {
                lstCategorias.Columns.Add("Id", 70);
                lstCategorias.Columns.Add("Nombre", 150);
                lstCategorias.Columns.Add("Descripcion", 220);
            }
        }

        private void ListarDatos()
        {
            DataTable dtCategoria = new DataTable();
            Categoria objCategoria = new Categoria();
            dtCategoria = objCategoria.ListarCategorias();

            lstCategorias.Items.Clear();

            foreach (DataRow fila in dtCategoria.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdCategoria"].ToString());
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Descripcion"].ToString());
                lstCategorias.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idCategoriaSeleccionada = 0;
            txtNombreCategoria.Text = "";
            txtDescripcion.Text = "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Categoria categoria = new Categoria(txtNombreCategoria.Text, txtDescripcion.Text);
            int resultado = categoria.GuardarCategoria();

            if (resultado > 0)
            {
                MessageBox.Show("Categoria guardada");
                ListarDatos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Ocurrio un error");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCategoriaSeleccionada > 0)
            {
                Categoria categoria = new Categoria(idCategoriaSeleccionada, txtNombreCategoria.Text, txtDescripcion.Text);
                int resultado = categoria.ActualizarCategoria();

                if (resultado > 0)
                {
                    MessageBox.Show("Categoria actualizada");
                    ListarDatos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Ocurrio un error");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una categoria");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCategoriaSeleccionada > 0)
            {
                Categoria categoria = new Categoria();
                int resultado = categoria.EliminarCategoria(idCategoriaSeleccionada);

                if (resultado > 0)
                {
                    MessageBox.Show("Categoria eliminada");
                    ListarDatos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Ocurrio un error");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una categoria");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lstCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCategorias.SelectedItems.Count > 0)
            {
                ListViewItem item = lstCategorias.SelectedItems[0];

                idCategoriaSeleccionada = Convert.ToInt32(item.SubItems[0].Text);
                txtNombreCategoria.Text = item.SubItems[1].Text;
                txtDescripcion.Text = item.SubItems[2].Text;
            }
        }
    }
}
