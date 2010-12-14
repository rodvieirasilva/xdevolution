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
    public partial class frmTopFilmes : Form
    {
        public frmTopFilmes()
        {
            InitializeComponent();
        }

        private void frmRelatorio_Load(object sender, EventArgs e)
        {
            
            Classes.clFuncoes.mTraduzirCRV(crvVisualizador);
            this.dvdTableAdapter1.Fill(dataSet_Dados_Do_Banco_All1.DVD);
            crTopAlugados1.SetDataSource(dataSet_Dados_Do_Banco_All1);
        }
    }
}
