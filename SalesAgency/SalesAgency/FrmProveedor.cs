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
    public partial class FrmProveedor : Form
    {
        string nitProveedorSeleccionado = "";
        public FrmProveedor()
        {
            InitializeComponent();
        }



        private void ConfigurarLista()
        {
            lstProveedores.View = View.Details;
            lstProveedores.FullRowSelect = true;
            lstProveedores.GridLines = true;

            if (lstProveedores.Columns.Count == 0)
            {
                lstProveedores.Columns.Add("NIT", 100);
                lstProveedores.Columns.Add("Nombre", 120);
                lstProveedores.Columns.Add("Apellidos", 120);
                lstProveedores.Columns.Add("Telefono", 100);
                lstProveedores.Columns.Add("Pagina Web", 150);
            }
        }

        private void ListarDatos()
        {
            DataTable dtProveedor = new DataTable();
            Proveedor objProveedor = new Proveedor();
            dtProveedor = objProveedor.ListarProveedores();

            lstProveedores.Items.Clear();

            foreach (DataRow fila in dtProveedor.Rows)
            {
                ListViewItem item = new ListViewItem(fila["NitProveedor"].ToString());
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Apellidos"].ToString());
                item.SubItems.Add(fila["Telefono"].ToString());
                item.SubItems.Add(fila["PaginaWeb"].ToString());
                lstProveedores.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            nitProveedorSeleccionado = "";
            txtNitProveedor.Text = "";
            txtNombreProveedor.Text = "";
            txtApellidosProveedor.Text = "";
            txtTelefonoProveedor.Text = "";
            txtPaginaWeb.Text = "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Proveedor proveedor = new Proveedor(
                txtNitProveedor.Text,
                txtNombreProveedor.Text,
                txtApellidosProveedor.Text,
                txtTelefonoProveedor.Text,
                txtPaginaWeb.Text
            );

            int resultado = proveedor.GuardarProveedor();

            if (resultado > 0)
            {
                MessageBox.Show("Proveedor guardado");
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
            if (nitProveedorSeleccionado != "")
            {
                Proveedor proveedor = new Proveedor(
                    txtNitProveedor.Text,
                    txtNombreProveedor.Text,
                    txtApellidosProveedor.Text,
                    txtTelefonoProveedor.Text,
                    txtPaginaWeb.Text
                );

                int resultado = proveedor.ActualizarProveedor();

                if (resultado > 0)
                {
                    MessageBox.Show("Proveedor actualizado");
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
                MessageBox.Show("Seleccione un proveedor");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (nitProveedorSeleccionado != "")
            {
                Proveedor proveedor = new Proveedor();
                int resultado = proveedor.EliminarProveedor(nitProveedorSeleccionado);

                if (resultado > 0)
                {
                    MessageBox.Show("Proveedor eliminado");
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
                MessageBox.Show("Seleccione un proveedor");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lstProveedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstProveedores.SelectedItems.Count > 0)
            {
                ListViewItem item = lstProveedores.SelectedItems[0];

                nitProveedorSeleccionado = item.SubItems[0].Text;
                txtNitProveedor.Text = item.SubItems[0].Text;
                txtNombreProveedor.Text = item.SubItems[1].Text;
                txtApellidosProveedor.Text = item.SubItems[2].Text;
                txtTelefonoProveedor.Text = item.SubItems[3].Text;
                txtPaginaWeb.Text = item.SubItems[4].Text;
            }
        }

        private void FrmProveedor_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            ListarDatos();
        }
    }
}
