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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Usuarios user= new Usuarios();
            if (user.login(txtUsuario.Text, txtPasword.Text) == true)
            {

                MessageBox.Show("Login Exitosa");
                FrmMenuPrincipal menu = new FrmMenuPrincipal();
                menu.ShowDialog(this);
            }
            else
            {
                MessageBox.Show("error");
            }


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }




    }
}
