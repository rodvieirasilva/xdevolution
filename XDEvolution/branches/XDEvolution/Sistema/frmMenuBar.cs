using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms; using XDEvolution.Sistema;using XDEvolution.Extensoes;
using XDEvolution.Locacao;
using XDEvolution.Cliente;
using XDEvolution.DVD.Filme;

namespace XDEvolution.Sistema
{
    public partial class frmMenuBar : Form
    {
        public Point p { get; set; }

        public frmMenuBar(frmMenu frmMenu)
        {
            try
            {
                InitializeComponent();
                frmPai = frmMenu;
                this.Location = p;
            }
            catch{}
        }
        void frmPai_Resize(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmMenuBar_Load(object sender, EventArgs e)
        {
            try
            {
                
                frmPai.Resize+=new EventHandler(frmPai_Resize);
                XDEvolution.Properties.Settings.Default.MenuBar1 = false;
            }
            catch{}
        }

        private void frmMenuBar_LocationChanged(object sender, EventArgs e)
        {
            try
            {
                this.Location = p;
            }
            catch{}
        }

        private void frmMenuBar_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                XDEvolution.Properties.Settings.Default.MenuBar1 = true;
            }
            catch{}
        }
        public frmMenu frmPai { get; set; }

        private void btnLocacao_Click(object sender, EventArgs e)
        {
            try
            {
                frmLoc frmLocacao = new frmLoc(frmPai);
                frmLocacao.ShowDialog();
            }
            catch { }
        }

        private void btnFilmes_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadFilme frmFilme = new frmCadFilme(frmPai);
                frmFilme.Show();
            }
            catch { }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCliente frmCliente = new frmCadCliente(frmPai);
                frmCliente.Show();
            }
            catch { }
        }

    }
}
