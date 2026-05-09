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
    public partial class FrmDireccionProveedor : Form
    {
        int idDireccionSeleccionada = 0;
        public FrmDireccionProveedor()
        {
            InitializeComponent();
        }

        private void FrmDireccionProveedor_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            CargarProveedores();
            ListarDatos();
        }


        private void ConfigurarLista()
        {
            lstDireccionProveedor.View = View.Details;
            lstDireccionProveedor.FullRowSelect = true;
            lstDireccionProveedor.GridLines = true;

            if (lstDireccionProveedor.Columns.Count == 0)
            {
                lstDireccionProveedor.Columns.Add("Id", 60);
                lstDireccionProveedor.Columns.Add("Proveedor", 120);
                lstDireccionProveedor.Columns.Add("Calle", 120);
                lstDireccionProveedor.Columns.Add("Numero", 80);
                lstDireccionProveedor.Columns.Add("Comuna", 120);
                lstDireccionProveedor.Columns.Add("Ciudad", 120);
            }
        }

        private void CargarProveedores()
        {
            DireccionProveedor obj = new DireccionProveedor();
            cboProveedor.DataSource = obj.CargarProveedores();
            cboProveedor.DisplayMember = "Nombre";
            cboProveedor.ValueMember = "NitProveedor";
        }

        private void ListarDatos()
        {
            DataTable dt = new DataTable();
            DireccionProveedor obj = new DireccionProveedor();
            dt = obj.ListarDireccionesProveedor();

            lstDireccionProveedor.Items.Clear();

            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdDireccion"].ToString());
                item.SubItems.Add(fila["Proveedor"].ToString());
                item.SubItems.Add(fila["Calle"].ToString());
                item.SubItems.Add(fila["Numero"].ToString());
                item.SubItems.Add(fila["Comuna"].ToString());
                item.SubItems.Add(fila["Ciudad"].ToString());
                item.SubItems.Add(fila["NitProveedor"].ToString());
                lstDireccionProveedor.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idDireccionSeleccionada = 0;
            txtCalle.Text = "";
            txtNumero.Text = "";
            txtComuna.Text = "";
            txtCiudad.Text = "";

            if (cboProveedor.Items.Count > 0)
                cboProveedor.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            DireccionProveedor obj = new DireccionProveedor(
                cboProveedor.SelectedValue.ToString(),
                txtCalle.Text,
                txtNumero.Text,
                txtComuna.Text,
                txtCiudad.Text
            );

            int resultado = obj.GuardarDireccionProveedor();

            if (resultado > 0)
            {
                MessageBox.Show("Direccion guardada");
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
            if (idDireccionSeleccionada > 0)
            {
                DireccionProveedor obj = new DireccionProveedor(
                    idDireccionSeleccionada,
                    cboProveedor.SelectedValue.ToString(),
                    txtCalle.Text,
                    txtNumero.Text,
                    txtComuna.Text,
                    txtCiudad.Text
                );

                int resultado = obj.ActualizarDireccionProveedor();

                if (resultado > 0)
                {
                    MessageBox.Show("Direccion actualizada");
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
                MessageBox.Show("Seleccione una direccion");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idDireccionSeleccionada > 0)
            {
                DireccionProveedor obj = new DireccionProveedor();
                int resultado = obj.EliminarDireccionProveedor(idDireccionSeleccionada);

                if (resultado > 0)
                {
                    MessageBox.Show("Direccion eliminada");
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
                MessageBox.Show("Seleccione una direccion");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lstDireccionProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDireccionProveedor.SelectedItems.Count > 0)
            {
                ListViewItem item = lstDireccionProveedor.SelectedItems[0];

                idDireccionSeleccionada = Convert.ToInt32(item.SubItems[0].Text);
                txtCalle.Text = item.SubItems[2].Text;
                txtNumero.Text = item.SubItems[3].Text;
                txtComuna.Text = item.SubItems[4].Text;
                txtCiudad.Text = item.SubItems[5].Text;
                cboProveedor.SelectedValue = item.SubItems[6].Text;
            }
        }
    }
}
