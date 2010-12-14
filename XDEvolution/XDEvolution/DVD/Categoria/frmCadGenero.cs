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

namespace XDEvolution.DVD.Filme
{
    public partial class frmCadGenero : Form
    {
       
        public void mLerConfs() {
            XDEvolution.Properties.Settings.Default.LoadFrmCadGen = true;
            tsmgenDescricao.Checked= generoDataGridView.Columns["gen_Descricao"].Visible= XDEvolution.Properties.Settings.Default.tgenDescricao;
            tsmgenDtCadastro.Checked= generoDataGridView.Columns["gen_DtCadastro"].Visible = XDEvolution.Properties.Settings.Default.tgenDtCadastro;
            tsmgenId.Checked= generoDataGridView.Columns["gen_Id"].Visible = XDEvolution.Properties.Settings.Default.tgenId;
      
			generoDataGridView.Columns["gen_Descricao"].DisplayIndex= XDEvolution.Properties.Settings.Default.tgenDescricaoI;
            generoDataGridView.Columns["gen_DtCadastro"].DisplayIndex = XDEvolution.Properties.Settings.Default.tgenDtCadastroI;
            generoDataGridView.Columns["gen_Id"].DisplayIndex = XDEvolution.Properties.Settings.Default.tgenIdI;
			
        }
        private void mCarregaBackgrounds()
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            pictureBox1.Image = Properties.Resources.tileCadGen;
        }
        private void mSalvar()
        {
            try
            {
                if (DescricaoTextBox.Text == "")
                {
                    ttpDicas.Show("Este campo não pode ser Nulo", DescricaoTextBox, 1000);
                    DescricaoTextBox.Focus();
                    DescricaoTextBox.SelectAll();
                }
                else
                    try
                    {
                        if (lblStatus.Text == "Incluindo...")
                        {
                            this.generoTableAdapter.Salvar
                                (DescricaoTextBox.Text,
                                DateTime.Now);
                            this.generoTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Genero);
                        }

                        else
                        {
                            this.generoTableAdapter.Alterar
                                (DescricaoTextBox.Text,
                                Convert.ToInt32(lblGenId.Text));
                        }
                        this.tableAdapterManager.UpdateAll(this.dataSet_Dados_Do_Banco_All);
                        this.generoTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Genero);
                        lblStatus.Text = "Consultando...";
                    }
                    catch
                    {
                        // MessageBox.Show("ERRO");
                        return;
                    }
            }
            catch { }
        }
        frmCadFilme frmCadFilme;
        public frmCadGenero(frmCadFilme frmMenu)
        {
            try
            {
                InitializeComponent();
                frmCadFilme = frmMenu;
            }
            catch { }
        }
        public frmCadGenero(frmMenu frmMenu)
        {
            try
            {
                InitializeComponent();
                frmPai = frmMenu;
            }
            catch{}
        }

        private void frmCadGenero_Load(object sender, EventArgs e)
        {
            
            try
            {
                mCarregaBackgrounds();
                this.generoTableAdapter.FillBy(this.dataSet_Dados_Do_Banco_All.Genero);
                
                
            }
            catch{}
            mLerConfs();
            ceFuncoes.mDesativaBtns(this);
            ceFuncoes.TrataData(generoDataGridView);
            XDEvolution.Properties.Settings.Default.LoadFrmCadGen = false;
        }
        Classes.clFuncoes ceFuncoes = new Classes.clFuncoes();
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                mSalvar();
                //this.tableAdapterManager.UpdateAll(this.dataSet_Dados_Do_Banco_All);
                frmPai.generoTableAdapter.Fill(frmPai.dataSet_Dados_Do_Banco_All.Genero);

            }
            catch{}
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Incluindo...";
                this.generoBindingSource.AddNew();
                DescricaoTextBox.Focus();
            }
            catch{}
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Quer mesmo excluir?\nIsso fará com que todos os Filmes que contém este Gênero fiquem sem",
                   "Confirmando exclusão",
                   MessageBoxButtons.OKCancel,
                   MessageBoxIcon.Question) == DialogResult.OK)
                {
                    this.dvdTableAdapter.ResetaGenero(Convert.ToInt32(lblGenId.Text));
                    this.generoTableAdapter.Excluir(Convert.ToInt32(lblGenId.Text));
                        this.tableAdapterManager.UpdateAll(this.dataSet_Dados_Do_Banco_All);
                        MessageBox.Show("Gênero excluído com sucesso");
                        this.generoTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Genero);
                        frmPai.generoTableAdapter.Fill(frmPai.dataSet_Dados_Do_Banco_All.Genero);
                }
            }
            catch{}
            lblStatus.Text = "Consultando...";
        }
        private void tsmgenId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmCadGen == false)
                {
                    generoDataGridView.Columns["gen_Descricao"].Visible = XDEvolution.Properties.Settings.Default.tgenDescricao = tsmgenDescricao.Checked;
                    generoDataGridView.Columns["gen_DtCadastro"].Visible = XDEvolution.Properties.Settings.Default.tgenDtCadastro = tsmgenDtCadastro.Checked;
                    generoDataGridView.Columns["gen_Id"].Visible = XDEvolution.Properties.Settings.Default.tgenId = tsmgenId.Checked;
                }
            }
            catch{}
            }

        private void generoDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.LoadFrmCadGen == false)
            {
                XDEvolution.Properties.Settings.Default.tgenDescricaoI =
                generoDataGridView.Columns["gen_Descricao"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tgenDtCadastroI =
             generoDataGridView.Columns["gen_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tgenIdI =
            generoDataGridView.Columns["gen_Id"].DisplayIndex;
            }
                
        }

        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAdd;
        }

        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
        }

        private void btnSalvar_MouseEnter(object sender, EventArgs e)
        {
            btnSalvar.BackgroundImage = Properties.Resources.btnOk;
        }

        private void btnSalvar_MouseLeave(object sender, EventArgs e)
        {
            btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
        }

        private void btnDel_MouseEnter(object sender, EventArgs e)
        {
            btnDel.BackgroundImage = Properties.Resources.btnDel;
        }

        private void btnDel_MouseLeave(object sender, EventArgs e)
        {
            btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
        }

        public frmMenu frmPai { get; set; }

        private void lblStatus_TextChanged(object sender, EventArgs e)
        {
            if (lblStatus.Text == "Incluindo...")
            {
                btnAdd.Enabled = false;
                generoDataGridView.Enabled = false;
            }

            if (lblStatus.Text == "Consultando...")
            {
                btnAdd.Enabled = true;
                generoDataGridView.Enabled = true;
            }
        }

        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmDados frmDados = new frmDados("GEN", generoDataGridView.CurrentRow.Cells["gen_Id"].Value.ToString());
                frmDados.ShowDialog();
            }
            catch { }
        }

        private void lblGenId_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(lblGenId.Text) < 0)
            {
                lblGenId.Text = (generoTableAdapter.RetornaMaxx() + 1).ToString();
            }
        }

        private void generoDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == generoDataGridView.Columns.IndexOf(gen_Id))
            {
                try
                {
                   if((int)generoDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value<0)
                       generoDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = generoTableAdapter.RetornaMaxx();
           

                }
                catch { }
            }
        }
        }
    }

