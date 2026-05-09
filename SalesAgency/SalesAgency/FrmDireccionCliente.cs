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
    public partial class FrmDireccionCliente : Form
    {
        int idDireccionSeleccionada = 0;
        public FrmDireccionCliente()
        {
            InitializeComponent();
        }

        private void FrmDireccionCliente_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            CargarClientes();
            ListarDatos();
        }

        private void ConfigurarLista()
        {
            lstDireccionCliente.View = View.Details;
            lstDireccionCliente.FullRowSelect = true;
            lstDireccionCliente.GridLines = true;

            if (lstDireccionCliente.Columns.Count == 0)
            {
                lstDireccionCliente.Columns.Add("Id", 60);
                lstDireccionCliente.Columns.Add("Cliente", 120);
                lstDireccionCliente.Columns.Add("Calle", 120);
                lstDireccionCliente.Columns.Add("Numero", 80);
                lstDireccionCliente.Columns.Add("Comuna", 120);
                lstDireccionCliente.Columns.Add("Ciudad", 120);
            }
        }

        private void CargarClientes()
        {
            DireccionCliente obj = new DireccionCliente();
            cboCliente.DataSource = obj.CargarClientes();
            cboCliente.DisplayMember = "Nombre";
            cboCliente.ValueMember = "IdClientes";
        }

        private void ListarDatos()
        {
            DataTable dt = new DataTable();
            DireccionCliente obj = new DireccionCliente();
            dt = obj.ListarDireccionesCliente();

            lstDireccionCliente.Items.Clear();

            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdDireccion"].ToString());
                item.SubItems.Add(fila["Cliente"].ToString());
                item.SubItems.Add(fila["Calle"].ToString());
                item.SubItems.Add(fila["Numero"].ToString());
                item.SubItems.Add(fila["Comuna"].ToString());
                item.SubItems.Add(fila["Ciudad"].ToString());
                item.SubItems.Add(fila["IdClientes"].ToString());
                lstDireccionCliente.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idDireccionSeleccionada = 0;
            txtCalle.Text = "";
            txtNumero.Text = "";
            txtComuna.Text = "";
            txtCiudad.Text = "";

            if (cboCliente.Items.Count > 0)
                cboCliente.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            DireccionCliente obj = new DireccionCliente(
                Convert.ToInt32(cboCliente.SelectedValue),
                txtCalle.Text,
                txtNumero.Text,
                txtComuna.Text,
                txtCiudad.Text
            );

            int resultado = obj.GuardarDireccionCliente();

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
                DireccionCliente obj = new DireccionCliente(
                    idDireccionSeleccionada,
                    Convert.ToInt32(cboCliente.SelectedValue),
                    txtCalle.Text,
                    txtNumero.Text,
                    txtComuna.Text,
                    txtCiudad.Text
                );

                int resultado = obj.ActualizarDireccionCliente();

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
                DireccionCliente obj = new DireccionCliente();
                int resultado = obj.EliminarDireccionCliente(idDireccionSeleccionada);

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

        private void lstDireccionCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDireccionCliente.SelectedItems.Count > 0)
            {
                ListViewItem item = lstDireccionCliente.SelectedItems[0];

                idDireccionSeleccionada = Convert.ToInt32(item.SubItems[0].Text);
                txtCalle.Text = item.SubItems[2].Text;
                txtNumero.Text = item.SubItems[3].Text;
                txtComuna.Text = item.SubItems[4].Text;
                txtCiudad.Text = item.SubItems[5].Text;
                cboCliente.SelectedValue = Convert.ToInt32(item.SubItems[6].Text);
            }
        }
    }
}
