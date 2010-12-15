using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms; using XDEvolution.Sistema;using XDEvolution.Extensoes;
using XDEvolution.DVD.Filme;

namespace XDEvolution.DVD.Categoria
{
    public partial class frmCadCategoria : Form
    {
        private void mCarregaBackgrounds()
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            pictureBox1.Image = Properties.Resources.tileCadCat;
        }
        private void mSalvar()
        {
            //MessageBox.Show(cat_PrazoDevolucaoComboBox.Text);
            try
            {
                if (lblStatus.Text == "Incluindo...")
                {
                    this.categoriaTableAdapter.Salvar
                        (cat_DescricaoTextBox.Text,
                        cat_PrazoDevolucaoComboBox.Text,
                        cat_PrecoNumericUpDown.Value,
                        DateTime.Now);

                    this.tableAdapterManager.UpdateAll(this.dataSet_Dados_Do_Banco_All);
                    this.categoriaTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Categoria);
                }
                else
                {
                    this.categoriaTableAdapter.Alterar
                        (cat_DescricaoTextBox.Text,
                        cat_PrazoDevolucaoComboBox.Text,
                        cat_PrecoNumericUpDown.Value,
                        Convert.ToInt32(cat_IdLabel1.Text));
                    this.tableAdapterManager.UpdateAll(this.dataSet_Dados_Do_Banco_All);
                    this.categoriaTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Categoria);
                }

            }
            
            catch{}
            lblStatus.Text = "Consultando...";
        }
        public void mLerAsConfs(){
            try
            {
                XDEvolution.Properties.Settings.Default.LoadFrmCadCat = true;
                categoriaDataGridView.Columns["cat_Descricao"].Visible = tsmcatDescricao.Checked = XDEvolution.Properties.Settings.Default.tcatDescricao;
                categoriaDataGridView.Columns["cat_DtCadastro"].Visible = tsmcatDtCadastro.Checked = XDEvolution.Properties.Settings.Default.tcatDtCadastro;
                categoriaDataGridView.Columns["cat_Id"].Visible = tsmcatId.Checked = XDEvolution.Properties.Settings.Default.tcatId;
                categoriaDataGridView.Columns["cat_PrazoDevolucao"].Visible = tsmcatPrazoDevolucao.Checked = XDEvolution.Properties.Settings.Default.tcatPrazoDevolucao;
                categoriaDataGridView.Columns["cat_Preco"].Visible = tsmcatPreco.Checked = XDEvolution.Properties.Settings.Default.tcatPreco;
				
				categoriaDataGridView.Columns["cat_Descricao"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcatDescricaoI;
                categoriaDataGridView.Columns["cat_DtCadastro"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcatDtCadastroI;
                categoriaDataGridView.Columns["cat_Id"].DisplayIndex  = XDEvolution.Properties.Settings.Default.tcatIdI;
                categoriaDataGridView.Columns["cat_PrazoDevolucao"].DisplayIndex  = XDEvolution.Properties.Settings.Default.tcatPrazoDevolucaoI;
                categoriaDataGridView.Columns["cat_Preco"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcatPrecoI;
            }
            catch{}
        }
        frmCadFilme frmCadFilme;
        public frmCadCategoria(frmCadFilme frmMenu)
        {
            try
            {
                InitializeComponent();
                frmCadFilme = frmMenu;
            }
            catch { }
        }
        public frmCadCategoria(frmMenu frmMenu)
        {
            try
            {
                InitializeComponent();
                frmPai = frmMenu;
            }
            catch{}
        }

        private void frmCadCategoria_Load(object sender, EventArgs e)
        {
           
            try
            {
                this.categoriaTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Categoria);
                mLerAsConfs();
                XDEvolution.Properties.Settings.Default.LoadFrmCadCat = false;
                mCarregaBackgrounds();
            }
            catch //(Exception ex) 
            { 
                //MessageBox.Show(ex.Message); 
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (cat_DescricaoTextBox.Text == "")
            {
                ttpDicas.Show("Esse campo não pode estar Nulo", cat_DescricaoTextBox, 1000);
                cat_DescricaoTextBox.Focus();
                cat_DescricaoTextBox.SelectAll();
            }
            else
                try
                {
                    mSalvar();
                    frmPai.categoriaTableAdapter.Fill(frmPai.dataSet_Dados_Do_Banco_All.Categoria);
                }
                catch{}
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Incluindo...";
                this.categoriaBindingSource.AddNew();
                cat_DescricaoTextBox.Focus();
            }
            catch{}
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Deseja excluir esta categoria", "Confirmando Exclusão", MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
                this.categoriaTableAdapter.Excluir(Convert.ToInt32(cat_IdLabel1.Text));
                this.categoriaTableAdapter.Fill(dataSet_Dados_Do_Banco_All.Categoria);
                frmPai.categoriaTableAdapter.Fill(frmPai.dataSet_Dados_Do_Banco_All.Categoria);

            }
            catch 
            {
                MessageBox.Show("Não foi possível excluir esta categoria,\n"+
                "verifique se ela não é usada por nenhum Filme e tente novamente",
                "Aviso",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            lblStatus.Text = "Consultando...";       
        }

        private void tsmcatId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmCadCat == false)
                {
                    categoriaDataGridView.Columns["cat_Descricao"].Visible = XDEvolution.Properties.Settings.Default.tcatDescricao = tsmcatDescricao.Checked;
                    categoriaDataGridView.Columns["cat_DtCadastro"].Visible = XDEvolution.Properties.Settings.Default.tcatDtCadastro = tsmcatDtCadastro.Checked;
                    categoriaDataGridView.Columns["cat_Id"].Visible = XDEvolution.Properties.Settings.Default.tcatId = tsmcatId.Checked;
                    categoriaDataGridView.Columns["cat_PrazoDevolucao"].Visible = XDEvolution.Properties.Settings.Default.tcatPrazoDevolucao = tsmcatPrazoDevolucao.Checked;
                    categoriaDataGridView.Columns["cat_Preco"].Visible = XDEvolution.Properties.Settings.Default.tcatPreco = tsmcatPreco.Checked;
                }
            }
            catch{}
            
        }

        private void categoriaDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.LoadFrmCadCat == false)
            {
                XDEvolution.Properties.Settings.Default.tcatDescricaoI =
                categoriaDataGridView.Columns["cat_Descricao"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcatDtCadastroI =
            categoriaDataGridView.Columns["cat_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcatIdI =
           categoriaDataGridView.Columns["cat_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcatPrazoDevolucaoI =
             categoriaDataGridView.Columns["cat_PrazoDevolucao"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcatPrecoI =
             categoriaDataGridView.Columns["cat_Preco"].DisplayIndex;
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
                btnAdd.Enabled= false;
                categoriaDataGridView.Enabled = false;
            }

            if (lblStatus.Text == "Consultando...")
            {
                btnAdd.Enabled = true;
                categoriaDataGridView.Enabled = true;
            }
        }

        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("CAT",categoriaDataGridView.CurrentRow.Cells["cat_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void cat_IdLabel1_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cat_IdLabel1.Text) < 0)
            {
                cat_IdLabel1.Text = (categoriaTableAdapter.RetornaMaxx() + 1).ToString();
            }
        }
    }
}
