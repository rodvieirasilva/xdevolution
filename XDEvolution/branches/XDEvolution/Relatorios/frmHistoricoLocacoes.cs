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
    public partial class frmHistoricoLocacoes : Form
    {
        public frmHistoricoLocacoes()
        {
            InitializeComponent();
        }

        private void frmHistoricoLocacoes_Load(object sender, EventArgs e)
        {
            Classes.clFuncoes.mTraduzirCRV(crvVisualizador);
            
        }
    }
}
