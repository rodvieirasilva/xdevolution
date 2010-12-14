using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace XDEvolution.Relatorios
{
    public partial class frmTopClientes : Form
    {
        public frmTopClientes()
        {
            InitializeComponent();
        }

        private void frmTopClientes_Load(object sender, EventArgs e)
        {
            Classes.clFuncoes.mTraduzirCRV(crvTopClientes);
        }
    }
}
