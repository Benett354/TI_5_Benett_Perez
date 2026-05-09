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
    public partial class FrmVenta : Form
    {
        int idVentaSeleccionada = 0;
        public FrmVenta()
        {
            InitializeComponent();
        }

        private void FrmVenta_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            CargarClientes();
            txtMontoFinal.ReadOnly = true;
            txtMontoFinal.Text = "0";
            ListarDatos();
        }


        private void ConfigurarLista()
        {
            lstVentas.View = View.Details;
            lstVentas.FullRowSelect = true;
            lstVentas.GridLines = true;

            if (lstVentas.Columns.Count == 0)
            {
                lstVentas.Columns.Add("Id", 60);
                lstVentas.Columns.Add("Cliente", 130);
                lstVentas.Columns.Add("Fecha", 120);
                lstVentas.Columns.Add("Descuento", 90);
                lstVentas.Columns.Add("Monto Final", 100);
            }
        }

        private void CargarClientes()
        {
            Venta objVenta = new Venta();
            cboCliente.DataSource = objVenta.CargarClientes();
            cboCliente.DisplayMember = "Nombre";
            cboCliente.ValueMember = "IdClientes";
        }

        private void ListarDatos()
        {
            DataTable dtVenta = new DataTable();
            Venta objVenta = new Venta();
            dtVenta = objVenta.ListarVentas();

            lstVentas.Items.Clear();

            foreach (DataRow fila in dtVenta.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdVenta"].ToString());
                item.SubItems.Add(fila["Cliente"].ToString());
                item.SubItems.Add(Convert.ToDateTime(fila["Fecha"]).ToShortDateString());
                item.SubItems.Add(fila["Descuento"].ToString());
                item.SubItems.Add(fila["MontoFinal"].ToString());
                item.SubItems.Add(fila["IdClientes"].ToString());
                lstVentas.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idVentaSeleccionada = 0;
            txtDescuento.Text = "";
            txtMontoFinal.Text = "0";
            dtpFecha.Value = DateTime.Now;

            if (cboCliente.Items.Count > 0)
                cboCliente.SelectedIndex = 0;
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal descuento = 0;

            if (txtDescuento.Text.Trim() != "")
            {
                if (!decimal.TryParse(txtDescuento.Text, out descuento))
                {
                    MessageBox.Show("Ingrese un descuento valido");
                    return;
                }
            }

            Venta venta = new Venta(
                Convert.ToInt32(cboCliente.SelectedValue),
                dtpFecha.Value,
                descuento,
                0
            );

            int resultado = venta.GuardarVenta();

            if (resultado > 0)
            {
                MessageBox.Show("Venta guardada. Ahora puede agregar detalles.");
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
            if (idVentaSeleccionada > 0)
            {
                decimal descuento = 0;
                decimal montoFinal = 0;

                if (txtDescuento.Text.Trim() != "")
                {
                    if (!decimal.TryParse(txtDescuento.Text, out descuento))
                    {
                        MessageBox.Show("Ingrese un descuento valido");
                        return;
                    }
                }

                decimal.TryParse(txtMontoFinal.Text, out montoFinal);

                Venta venta = new Venta(
                    idVentaSeleccionada,
                    Convert.ToInt32(cboCliente.SelectedValue),
                    dtpFecha.Value,
                    descuento,
                    montoFinal
                );

                int resultado = venta.ActualizarVenta();

                if (resultado > 0)
                {
                    DetalleVenta det = new DetalleVenta();
                    det.ActualizarMontoFinalVenta(idVentaSeleccionada);

                    MessageBox.Show("Venta actualizada");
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
                MessageBox.Show("Seleccione una venta");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idVentaSeleccionada > 0)
            {
                Venta venta = new Venta();
                int resultado = venta.EliminarVenta(idVentaSeleccionada);

                if (resultado > 0)
                {
                    MessageBox.Show("Venta eliminada");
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
                MessageBox.Show("Seleccione una venta");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lstVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstVentas.SelectedItems.Count > 0)
            {
                ListViewItem item = lstVentas.SelectedItems[0];

                idVentaSeleccionada = Convert.ToInt32(item.SubItems[0].Text);
                dtpFecha.Value = Convert.ToDateTime(item.SubItems[2].Text);
                txtDescuento.Text = item.SubItems[3].Text;
                txtMontoFinal.Text = item.SubItems[4].Text;
                cboCliente.SelectedValue = Convert.ToInt32(item.SubItems[5].Text);
            }
        }
    }
}
