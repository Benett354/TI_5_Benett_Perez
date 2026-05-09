//frm clientes
//list view selec index changed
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
    public partial class FrmClientes : Form
    {
        int idClienteSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void btnGurdar_Click(object sender, EventArgs e)
        {
            int resultado = 0;
            Cliente cliente = new Cliente(txtNit.Text, txtNombre.Text, txtApellidos.Text);
            resultado = cliente.GuardarCliente();

            if (resultado > 0)
            {
                MessageBox.Show("Datos Almacenados");
                ListarDatos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("OCURRIO UN ERROR");
            }
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            ListarDatos();
        }

        private void ListarDatos()
        {
            DataTable dtCliente = new DataTable();
            Cliente objClinete = new Cliente();
            dtCliente = objClinete.ListarClientes();

            lstClientes.Items.Clear();

            foreach (DataRow fila in dtCliente.Rows)
            {
                ListViewItem listItem = new ListViewItem(fila["IdClientes"].ToString());
                listItem.SubItems.Add(fila["NIT"].ToString());
                listItem.SubItems.Add(fila["Nombre"].ToString());
                listItem.SubItems.Add(fila["Apellidos"].ToString());
                lstClientes.Items.Add(listItem);
            }
        }

        private void LimpiarCampos()
        {
            idClienteSeleccionado = 0;
            txtNit.Text = "";
            txtNombre.Text = "";
            txtApellidos.Text = "";
        }

        private void lstClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstClientes.SelectedItems.Count > 0)
            {
                ListViewItem item = lstClientes.SelectedItems[0];

                idClienteSeleccionado = Convert.ToInt32(item.SubItems[0].Text);
                txtNit.Text = item.SubItems[1].Text;
                txtNombre.Text = item.SubItems[2].Text;
                txtApellidos.Text = item.SubItems[3].Text;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado > 0)
            {
                Cliente cliente = new Cliente(idClienteSeleccionado, txtNit.Text, txtNombre.Text, txtApellidos.Text);
                int resultado = cliente.ActualizarCliente();

                if (resultado > 0)
                {
                    MessageBox.Show("Datos actualizados");
                    ListarDatos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("OCURRIO UN ERROR");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado > 0)
            {
                Cliente cliente = new Cliente();
                int resultado = cliente.EliminarCliente(idClienteSeleccionado);

                if (resultado > 0)
                {
                    MessageBox.Show("Cliente eliminado");
                    ListarDatos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("OCURRIO UN ERROR");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}