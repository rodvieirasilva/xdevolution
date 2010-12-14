using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms; 
using XDEvolution.Sistema;
using XDEvolution.Extensoes;

using System.Xml;

namespace XDEvolution.Locacao
{
    public partial class frmDev : Form
    {   //METODOS *********************************************************

        public void mLerAsConfs()
        {
         ///  try
            {
                    XDEvolution.Properties.Settings.Default.LoadFrmDev = true;
                  //  tsmlocdvdCodigo.Checked = itemLocacaoDataGridView.Columns["Codigo"].Visible =
                  //  XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0;

                    tsmlocDVDNome.Checked = itemLocacaoDataGridView.Columns["DVD"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locDVD0;

                    tsmlociteValor.Checked = itemLocacaoDataGridView.Columns["ite_Valor"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locite_Valor0;

               //     tsmlociteStatus.Checked = itemLocacaoDataGridView.Columns["Pago"].Visible =
                //    XDEvolution.Properties.Settings.Default.t0locite_Status0;

                    devoluçãoToolStripMenuItem.Checked = itemLocacaoDataGridView.Columns["DataLocacao"].Visible =
                  XDEvolution.Properties.Settings.Default.t0locDtDevolucao0;
					
					
					
				//	
				//	itemLocacaoDataGridView.Columns["Codigo"].DisplayIndex =
              //      XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0I;

                    itemLocacaoDataGridView.Columns["DVD"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0locDVD0I;

                    itemLocacaoDataGridView.Columns["ite_Valor"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0locite_Valor0I;

               //     itemLocacaoDataGridView.Columns["Pago"].DisplayIndex =
               //     XDEvolution.Properties.Settings.Default.t0locite_Status0I;
//
                    itemLocacaoDataGridView.Columns["DataLocacao"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao0I;
            

            }
       //     catch (Exception e) { MessageBox.Show(e.ToString()); }

        }
        private void mConstelacao(Control estrelaAtual)
        {
            try
            {
                foreach (Control estrela in this.panStars.Controls)
                    if (estrela.TabIndex <= estrelaAtual.TabIndex)
                        estrela.BackgroundImage = Properties.Resources.StarOn;
                    else
                        estrela.BackgroundImage = Properties.Resources.StarOff;
            }
            catch{}
        }
        private void mDevolver()
        {
            try
            {
                if (itemLocacaoDataGridView.RowCount == 0)
                {
                    this.locacaoTableAdapter.DesativaLocacao
                           ((decimal)nudTotal.Value,
                           vCodigoLocacao);
                    this.Close();
                }
                else if (itemLocacaoDataGridView.RowCount <= 1)
                {
                    this.itemLocacaoTableAdapter.DevolveItem((int)this.itemLocacaoDataGridView.CurrentRow.Cells["ite_Id"].Value);
                    this.dvdTableAdapter.StatusLivre(vNotaDoFilme,
                        (int)this.itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id"].Value);
                    this.itemLocacaoTableAdapter.ListarItens // parametros abaixo
                        (dataSet_Dados_Do_Banco_All.ItemLocacao,
                        vCodigoLocacao);
                    this.locacaoTableAdapter.DesativaLocacao
                        ((decimal)nudTotal.Value,
                        vCodigoLocacao);
                    this.Close();
                }
                else
                {
                    this.itemLocacaoTableAdapter.DevolveItem((int)this.itemLocacaoDataGridView.CurrentRow.Cells["ite_Id"].Value);
                    this.dvdTableAdapter.StatusLivre(vNotaDoFilme,
                        (int)this.itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id"].Value);
                    this.itemLocacaoTableAdapter.ListarItens // parametros abaixo
                        (dataSet_Dados_Do_Banco_All.ItemLocacao,
                        vCodigoLocacao); // fim
                }
             mCarregaImagemAtrasado();
            }
            
            catch{}
        }
     /*   public void mCarregaImagemAtraso()
        {
            try
            {
                for (int viLinha = 0; viLinha < itemLocacaoDataGridView.RowCount; viLinha++)
                {
                    if (Convert.ToDateTime(itemLocacaoDataGridView["DataLocacao", viLinha].Value.ToString()) > DateTime.Today)
                        itemLocacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.minired;
                    if (Convert.ToDateTime(itemLocacaoDataGridView["DataLocacao", viLinha].Value.ToString()) == DateTime.Today)
                        itemLocacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.miniyellow;
                    else
                        itemLocacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.minigreen;
                }

            }
            catch { }

        }*/

        //VARIAVEIS ********************************************************
        int vCodigoLocacao;
        int vNotaDoFilme;

        //EVENTOS**********************************************************
        public frmDev(frmMenu frmMenu)
        
        {
            try
            {
                InitializeComponent();
                frmPai = frmMenu;
              
            }
            catch{}
        }
        public int Cond;
        public void mCarregaImagemAtrasado()
        {
           try
            {
                try
                {
                    for (int viLinha = 0; viLinha < itemLocacaoDataGridView.RowCount; viLinha++)
                    {
                        if (Convert.ToDateTime(itemLocacaoDataGridView["DataLocacao", viLinha].Value) < DateTime.Today)
                            itemLocacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.minired;
                        else if (Convert.ToDateTime(itemLocacaoDataGridView["DataLocacao", viLinha].Value) == DateTime.Today)
                            itemLocacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.miniyellow;
                        else
                            itemLocacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.minigreen;
                    
                    }

                }
                catch { }

            }
            catch { }
        }
        public void mLoad() {

            if (lblDependente.Text == "Master DVD")
            {
                lblDependente.Visible = false;
                label1.Visible = false;
            }

            

            vNotaDoFilme = 3;
            mConstelacao(btn3Star);
            vCodigoLocacao = Convert.ToInt32(loc_IdLabel.Text);
            Classes.clFuncoes ceFuncoes = new Classes.clFuncoes();
            ceFuncoes.mDesativaBtns(this);

            ceFuncoes.TrataData(itemLocacaoDataGridView);            
        
        }
        private void frmDev_Load(object sender, EventArgs e)
        {
            try
            {
                mLoad();
                mLerAsConfs();
                XDEvolution.Properties.Settings.Default.LoadFrmDev = false;
                if (Cond > 0)
                {
                    panStars.Enabled = false; lblStatus.Visible = true; btn1Star.Enabled = btnDevolver.Enabled = nudTotal.Enabled = devolverFilmeToolStripMenuItem.Enabled = false;
                }
                else
                {
                    lblStatus.Visible = false;
                }
                mCarregaImagemAtrasado();
                itemLocacaoDataGridView.Columns["Atrasado"].Visible = !lblStatus.Visible;
            }
            catch{}

        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
           // try
            {
                mDevolver();
            }
           // catch{}
        }

        private void frmDev_FormClosing(object sender, FormClosingEventArgs e)
        {
          
        }

        private void tsmlocId_CheckedChanged(object sender, EventArgs e)
        {
          //  try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmDev == false)
                {
              //      itemLocacaoDataGridView.Columns["Codigo"].Visible =
             //       XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0 = tsmlocdvdCodigo.Checked;

                    itemLocacaoDataGridView.Columns["DVD"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locDVD0 = tsmlocDVDNome.Checked;

                    itemLocacaoDataGridView.Columns["ite_DtDevolucao"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao0 = devoluçãoToolStripMenuItem.Checked;

                    itemLocacaoDataGridView.Columns["ite_Valor"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locite_Valor0 = tsmlociteValor.Checked;
                 //   itemLocacaoDataGridView.Columns["Pago"].Visible =
                 //   XDEvolution.Properties.Settings.Default.t0locite_Status0 = tsmlociteStatus.Checked;

                }
                }
          //  catch { MessageBox.Show(""); }
            }

        //acende apaga estrelinhas***********************************
        private void btn5Star_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                mConstelacao(btn5Star);
                vNotaDoFilme = 5;
            }
            catch{}
        }
        private void btn4Star_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                mConstelacao(btn4Star);
                vNotaDoFilme = 4;
            }
            catch{}
        }
        private void btn3Star_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                mConstelacao(btn3Star);
                vNotaDoFilme = 3;
            }
            catch{}
        }
        private void btn2Star_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                mConstelacao(btn2Star);
                vNotaDoFilme = 2;
            }
            catch{}
        }
        private void btn1Star_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                mConstelacao(btn1Star);
                vNotaDoFilme = 1;
            }
            catch{}
        }
        //**************************************************************

   
        private void btn1Star_Click(object sender, EventArgs e)
        {
            try
            {
                mDevolver();
            }
            catch{}
        }

        private void lblPago_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (lblPago.Text == "Pago")
                {
                    nudTotal.Enabled = false;
                }
            }
            catch{}
        }

        private void itemLocacaoDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {

            if (XDEvolution.Properties.Settings.Default.LoadFrmDev == false)
            {
           //     XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0I=
            //    itemLocacaoDataGridView.Columns["Codigo"].DisplayIndex ;
                XDEvolution.Properties.Settings.Default.t0locDVD0I =
                itemLocacaoDataGridView.Columns["DVD"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0locite_Valor0I =
                itemLocacaoDataGridView.Columns["ite_Valor"].DisplayIndex;
            //    XDEvolution.Properties.Settings.Default.t0locite_Status0I =
            //    itemLocacaoDataGridView.Columns["Pago"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0locDtDevolucao0I =
                itemLocacaoDataGridView.Columns["DataLocacao"].DisplayIndex;
               
            }
        }

        public Sistema.frmMenu frmPai { get; set; }

        private void dVDLabel_Click(object sender, EventArgs e)
        {

        }

        private void dVDLabel1_Click(object sender, EventArgs e)
        {

        }

        private void itemLocacaoDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        frmDados frmDados;
        private void verDadosFilmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //
            frmDados = new frmDados("DVD",dvdTableAdapter.RetornaId(itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id"].Value.ToString()).ToString());
            frmDados.ShowDialog();
        }

        private void itemLocacaoDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                mCarregaImagemAtrasado();
                itemLocacaoDataGridView.Refresh();
                this.Refresh();
            }
            catch { }
        }

    }
}
