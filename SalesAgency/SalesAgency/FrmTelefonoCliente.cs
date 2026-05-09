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
    public partial class FrmTelefonoCliente : Form
    {
        int idTelefonoSeleccionado = 0;
        public FrmTelefonoCliente()
        {
            InitializeComponent();
        }

        private void FrmTelefonoCliente_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            CargarClientes();
            ListarDatos();
        }


        private void ConfigurarLista()
        {
            lstTelefonoCliente.View = View.Details;
            lstTelefonoCliente.FullRowSelect = true;
            lstTelefonoCliente.GridLines = true;

            if (lstTelefonoCliente.Columns.Count == 0)
            {
                lstTelefonoCliente.Columns.Add("Id", 60);
                lstTelefonoCliente.Columns.Add("Cliente", 120);
                lstTelefonoCliente.Columns.Add("Telefono", 120);
            }
        }

        private void CargarClientes()
        {
            TelefonoCliente obj = new TelefonoCliente();
            cboCliente.DataSource = obj.CargarClientes();
            cboCliente.DisplayMember = "Nombre";
            cboCliente.ValueMember = "IdClientes";
        }

        private void ListarDatos()
        {
            DataTable dt = new DataTable();
            TelefonoCliente obj = new TelefonoCliente();
            dt = obj.ListarTelefonosCliente();

            lstTelefonoCliente.Items.Clear();

            foreach (DataRow fila in dt.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdTelefono"].ToString());
                item.SubItems.Add(fila["Cliente"].ToString());
                item.SubItems.Add(fila["NumeroTelefono"].ToString());
                item.SubItems.Add(fila["IdClientes"].ToString());
                lstTelefonoCliente.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idTelefonoSeleccionado = 0;
            txtNumeroTelefono.Text = "";

            if (cboCliente.Items.Count > 0)
                cboCliente.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            TelefonoCliente obj = new TelefonoCliente(
                Convert.ToInt32(cboCliente.SelectedValue),
                txtNumeroTelefono.Text
            );

            int resultado = obj.GuardarTelefonoCliente();

            if (resultado > 0)
            {
                MessageBox.Show("Telefono guardado");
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
            if (idTelefonoSeleccionado > 0)
            {
                TelefonoCliente obj = new TelefonoCliente(
                    idTelefonoSeleccionado,
                    Convert.ToInt32(cboCliente.SelectedValue),
                    txtNumeroTelefono.Text
                );

                int resultado = obj.ActualizarTelefonoCliente();

                if (resultado > 0)
                {
                    MessageBox.Show("Telefono actualizado");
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
                MessageBox.Show("Seleccione un telefono");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idTelefonoSeleccionado > 0)
            {
                TelefonoCliente obj = new TelefonoCliente();
                int resultado = obj.EliminarTelefonoCliente(idTelefonoSeleccionado);

                if (resultado > 0)
                {
                    MessageBox.Show("Telefono eliminado");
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
                MessageBox.Show("Seleccione un telefono");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lstTelefonoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTelefonoCliente.SelectedItems.Count > 0)
            {
                ListViewItem item = lstTelefonoCliente.SelectedItems[0];

                idTelefonoSeleccionado = Convert.ToInt32(item.SubItems[0].Text);
                txtNumeroTelefono.Text = item.SubItems[2].Text;
                cboCliente.SelectedValue = Convert.ToInt32(item.SubItems[3].Text);
            }
        }
    }
}
