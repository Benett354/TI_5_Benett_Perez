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
    public partial class FrmProducto : Form
    {
        int idProductoSeleccionado = 0;
        public FrmProducto()
        {
            InitializeComponent();
        }

        private void lstProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstProductos.SelectedItems.Count > 0)
            {
                ListViewItem item = lstProductos.SelectedItems[0];

                idProductoSeleccionado = Convert.ToInt32(item.SubItems[0].Text);
                txtNombreProducto.Text = item.SubItems[3].Text;
                txtPrecio.Text = item.SubItems[4].Text;
                txtStock.Text = item.SubItems[5].Text;

                cboCategoria.SelectedValue = Convert.ToInt32(item.SubItems[6].Text);
                cboProveedor.SelectedValue = item.SubItems[7].Text;
            }
        }

        private void FrmProducto_Load(object sender, EventArgs e)
        {
            ConfigurarLista();
            CargarCombos();
            ListarDatos();
        }

        private void ConfigurarLista()
        {
            lstProductos.View = View.Details;
            lstProductos.FullRowSelect = true;
            lstProductos.GridLines = true;

            if (lstProductos.Columns.Count == 0)
            {
                lstProductos.Columns.Add("Id", 60);
                lstProductos.Columns.Add("Categoria", 120);
                lstProductos.Columns.Add("Proveedor", 120);
                lstProductos.Columns.Add("Nombre", 150);
                lstProductos.Columns.Add("Precio", 90);
                lstProductos.Columns.Add("Stock", 80);
            }
        }

        private void CargarCombos()
        {
            Producto objProducto = new Producto();

            cboCategoria.DataSource = objProducto.CargarCategorias();
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "IdCategoria";

            cboProveedor.DataSource = objProducto.CargarProveedores();
            cboProveedor.DisplayMember = "Nombre";
            cboProveedor.ValueMember = "NitProveedor";
        }

        private void ListarDatos()
        {
            DataTable dtProducto = new DataTable();
            Producto objProducto = new Producto();
            dtProducto = objProducto.ListarProductos();

            lstProductos.Items.Clear();

            foreach (DataRow fila in dtProducto.Rows)
            {
                ListViewItem item = new ListViewItem(fila["IdProducto"].ToString());
                item.SubItems.Add(fila["Categoria"].ToString());
                item.SubItems.Add(fila["Proveedor"].ToString());
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["PrecioActual"].ToString());
                item.SubItems.Add(fila["Stock"].ToString());

                item.SubItems.Add(fila["IdCategoria"].ToString());
                item.SubItems.Add(fila["NitProveedor"].ToString());

                lstProductos.Items.Add(item);
            }
        }

        private void LimpiarCampos()
        {
            idProductoSeleccionado = 0;
            txtNombreProducto.Text = "";
            txtPrecio.Text = "";
            txtStock.Text = "";

            if (cboCategoria.Items.Count > 0)
                cboCategoria.SelectedIndex = 0;

            if (cboProveedor.Items.Count > 0)
                cboProveedor.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio valido");
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Ingrese un stock valido");
                return;
            }

            Producto producto = new Producto(
                Convert.ToInt32(cboCategoria.SelectedValue),
                cboProveedor.SelectedValue.ToString(),
                txtNombreProducto.Text,
                precio,
                stock
            );

            int resultado = producto.GuardarProducto();

            if (resultado > 0)
            {
                MessageBox.Show("Producto guardado");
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
            if (idProductoSeleccionado > 0)
            {
                decimal precio;
                int stock;

                if (!decimal.TryParse(txtPrecio.Text, out precio))
                {
                    MessageBox.Show("Ingrese un precio valido");
                    return;
                }

                if (!int.TryParse(txtStock.Text, out stock))
                {
                    MessageBox.Show("Ingrese un stock valido");
                    return;
                }

                Producto producto = new Producto(
                    idProductoSeleccionado,
                    Convert.ToInt32(cboCategoria.SelectedValue),
                    cboProveedor.SelectedValue.ToString(),
                    txtNombreProducto.Text,
                    precio,
                    stock
                );

                int resultado = producto.ActualizarProducto();

                if (resultado > 0)
                {
                    MessageBox.Show("Producto actualizado");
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
                MessageBox.Show("Seleccione un producto");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado > 0)
            {
                Producto producto = new Producto();
                int resultado = producto.EliminarProducto(idProductoSeleccionado);

                if (resultado > 0)
                {
                    MessageBox.Show("Producto eliminado");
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
                MessageBox.Show("Seleccione un producto");
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
