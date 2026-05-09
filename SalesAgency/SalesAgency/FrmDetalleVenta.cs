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
    public partial class FrmDetalleVenta : Form
    {
        int idDetalleSeleccionado = 0;
        public FrmDetalleVenta()
        {
            InitializeComponent();
        }

        private void FrmDetalleVenta_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            CargarCombos();
            txtTotalDetalle.ReadOnly = true;
            ListarDatos();
        }

        private void ConfigurarLista()
        {
            lstDetalleVenta.View = View.Details;
            lstDetalleVenta.FullRowSelect = true;
            lstDetalleVenta.GridLines = true;

            if (lstDetalleVenta.Columns.Count == 0)
            {
                lstDetalleVenta.Columns.Add("IdDetalle", 70);
                lstDetalleVenta.Columns.Add("IdVenta", 70);
                lstDetalleVenta.Columns.Add("Producto", 140);
                lstDetalleVenta.Columns.Add("Precio", 90);
                lstDetalleVenta.Columns.Add("Cantidad", 80);
                lstDetalleVenta.Columns.Add("Total", 90);
            }
        }

        private void CargarCombos()
        {
            DetalleVenta objDetalle = new DetalleVenta();

            cboVenta.DataSource = objDetalle.CargarVentas();
            cboVenta.DisplayMember = "IdVenta";
            cboVenta.ValueMember = "IdVenta";

            cboProducto.DataSource = objDetalle.CargarProductos();
            cboProducto.DisplayMember = "Nombre";
            cboProducto.ValueMember = "IdProducto";
        }

        private void ListarDatos()
        {
            DataTable dtDetalle = new DataTable();
            DetalleVenta objDetalle = new DetalleVenta();
            dtDetalle = objDetalle.ListarDetalleVenta();

            lstDetalleVenta.Items.Clear();

            foreach (DataRow fila in dtDetalle.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdDetalleVenta"].ToString());
                item.SubItems.Add(fila["IdVenta"].ToString());
                item.SubItems.Add(fila["Producto"].ToString());
                item.SubItems.Add(fila["PrecioVenta"].ToString());
                item.SubItems.Add(fila["Cantidad"].ToString());
                item.SubItems.Add(fila["TotalDetalle"].ToString());
                item.SubItems.Add(fila["IdProducto"].ToString());
                lstDetalleVenta.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idDetalleSeleccionado = 0;
            txtPrecioVenta.Text = "";
            txtCantidad.Text = "";
            txtTotalDetalle.Text = "";

            if (cboVenta.Items.Count > 0)
                cboVenta.SelectedIndex = 0;

            if (cboProducto.Items.Count > 0)
                cboProducto.SelectedIndex = 0;
        }

        private void CalcularTotal()
        {
            decimal precioVenta = 0;
            int cantidad = 0;

            decimal.TryParse(txtPrecioVenta.Text, out precioVenta);
            int.TryParse(txtCantidad.Text, out cantidad);

            txtTotalDetalle.Text = (precioVenta * cantidad).ToString();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal precioVenta;
            int cantidad;
            decimal totalDetalle;

            if (!decimal.TryParse(txtPrecioVenta.Text, out precioVenta))
            {
                MessageBox.Show("Ingrese un precio valido");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Ingrese una cantidad valida");
                return;
            }

            if (!decimal.TryParse(txtTotalDetalle.Text, out totalDetalle))
            {
                MessageBox.Show("Ingrese un total valido");
                return;
            }

            int idVenta = Convert.ToInt32(cboVenta.SelectedValue);

            DetalleVenta detalle = new DetalleVenta(
                idVenta,
                Convert.ToInt32(cboProducto.SelectedValue),
                precioVenta,
                cantidad,
                totalDetalle
            );

            int resultado = detalle.GuardarDetalleVenta();

            if (resultado > 0)
            {
                detalle.ActualizarMontoFinalVenta(idVenta);

                MessageBox.Show("Detalle guardado");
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
            if (idDetalleSeleccionado > 0)
            {
                decimal precioVenta;
                int cantidad;
                decimal totalDetalle;

                if (!decimal.TryParse(txtPrecioVenta.Text, out precioVenta))
                {
                    MessageBox.Show("Ingrese un precio valido");
                    return;
                }

                if (!int.TryParse(txtCantidad.Text, out cantidad))
                {
                    MessageBox.Show("Ingrese una cantidad valida");
                    return;
                }

                if (!decimal.TryParse(txtTotalDetalle.Text, out totalDetalle))
                {
                    MessageBox.Show("Ingrese un total valido");
                    return;
                }

                int idVenta = Convert.ToInt32(cboVenta.SelectedValue);

                DetalleVenta detalle = new DetalleVenta(
                    idDetalleSeleccionado,
                    idVenta,
                    Convert.ToInt32(cboProducto.SelectedValue),
                    precioVenta,
                    cantidad,
                    totalDetalle
                );

                int resultado = detalle.ActualizarDetalleVenta();

                if (resultado > 0)
                {
                    detalle.ActualizarMontoFinalVenta(idVenta);

                    MessageBox.Show("Detalle actualizado");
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
                MessageBox.Show("Seleccione un detalle");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idDetalleSeleccionado > 0)
            {
                int idVenta = Convert.ToInt32(lstDetalleVenta.SelectedItems[0].SubItems[1].Text);

                DetalleVenta detalle = new DetalleVenta();
                int resultado = detalle.EliminarDetalleVenta(idDetalleSeleccionado);

                if (resultado > 0)
                {
                    detalle.ActualizarMontoFinalVenta(idVenta);

                    MessageBox.Show("Detalle eliminado");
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
                MessageBox.Show("Seleccione un detalle");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void lstDetalleVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDetalleVenta.SelectedItems.Count > 0)
            {
                ListViewItem item = lstDetalleVenta.SelectedItems[0];

                idDetalleSeleccionado = Convert.ToInt32(item.SubItems[0].Text);
                cboVenta.SelectedValue = Convert.ToInt32(item.SubItems[1].Text);
                txtPrecioVenta.Text = item.SubItems[3].Text;
                txtCantidad.Text = item.SubItems[4].Text;
                txtTotalDetalle.Text = item.SubItems[5].Text;
                cboProducto.SelectedValue = Convert.ToInt32(item.SubItems[6].Text);
            }
        }

        private void txtPrecioVenta_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }
    }
}
