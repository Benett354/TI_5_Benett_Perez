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
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void nuevoClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmClientes clie = new FrmClientes();
            clie.ShowDialog(this);
        }

        private void direccionClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDireccionCliente frm = new FrmDireccionCliente();
            frm.ShowDialog(this);
        }

        private void telefonoClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTelefonoCliente frm = new FrmTelefonoCliente();
            frm.ShowDialog(this);
        }

        private void pROVEEDORToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void proveedorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmProveedor pro = new FrmProveedor();
            pro.ShowDialog(this);
        }

        private void direccionProveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDireccionProveedor frm = new FrmDireccionProveedor();
            frm.ShowDialog(this);
        }

        private void categoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategoria cat = new FrmCategoria();
            cat.ShowDialog(this);
        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProducto prod = new FrmProducto();
            prod.ShowDialog(this);
        }

        private void ventaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmVenta ven = new FrmVenta();
            ven.ShowDialog(this);
        }

        private void detalleVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDetalleVenta det = new FrmDetalleVenta();
            det.ShowDialog(this);
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
