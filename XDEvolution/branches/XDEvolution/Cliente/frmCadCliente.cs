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
using XDEvolution.Dados;
using XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters;
using XDEvolution.Classes;

namespace XDEvolution.Cliente
{
    public partial class frmCadCliente : Form
    {
        private void mCarregaBackgrounds()
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            pictureBox1.Image = Properties.Resources.FolhaCaderno;
        }
        public void mLerAsConfs()
        {
            try
            {
                XDEvolution.Properties.Settings.Default.LoadFrmCadCliente = true;



                tsmDepNome.Checked = depcli_dataGridView.Columns["dep_Nome"].Visible = XDEvolution.Properties.Settings.Default.tcliDepNome;

                tsmDepDtCadastro.Checked = depcli_dataGridView.Columns["dep_DtCadastro"].Visible = XDEvolution.Properties.Settings.Default.tcliDepDtCadastro;

                tsmDepCpf.Checked = depcli_dataGridView.Columns["dep_Cpf"].Visible = XDEvolution.Properties.Settings.Default.tcliDepCpf;

                tsmDepRg.Checked = depcli_dataGridView.Columns["dep_Rg"].Visible = XDEvolution.Properties.Settings.Default.tcliDepRg;



                depcli_dataGridView.Columns["cli_Id"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliDepIdI;

                depcli_dataGridView.Columns["dep_Nome"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliDepNomeI;

                depcli_dataGridView.Columns["dep_DtCadastro"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliDepDtCadastroI;

                depcli_dataGridView.Columns["dep_Cpf"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliDepCpfI;

                depcli_dataGridView.Columns["dep_Rg"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliDepRgI;


                depcli_dataGridView.Columns["dep_DtNascimento"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliDepDtNascimentoI;

                depcli_dataGridView.Columns["dep_DtNascimento"].Visible = tsmdataNascimento.Checked = XDEvolution.Properties.Settings.Default.tcliDepDtNascimento;

            }
            catch{}
        }
        public frmCadCliente(frmMenu frmMenu)
        {
            try
            {
                InitializeComponent();
                frmPai = frmMenu;
            }
            catch{ }
        }
        public frmCadCliente(Locacao.frmLoc frmLoc)
        {
            // TODO: Complete member initialization
            InitializeComponent();
            this.frmLoc = frmLoc;
        }
        public int vIdCliente;
        private Locacao.frmLoc frmLoc;
        private void mSalvar()
        {
            try
            {
                clFuncoes ceFuncoes = new clFuncoes();

                //if (Convert.ToInt32(this.clienteTableAdapter1.ChecaNomeDuplo(cli_NomeTextBox.Text, cli_ApelidoTextBox.Text)) > 0)
                //   {
                //    ttpDicas.Show("Já existe um Cliente cadastrado com esse mesmo Nome ou Apelido\nAdicione uma letra ou número para diferenciar os cadastros", cli_NomeTextBox, 1500);
                //    cli_NomeTextBox.Focus();
                //    cli_NomeTextBox.SelectAll();
                //   }
                //else if (this.clienteTableAdapter1.ChecaApelidoDuplo(cli_ApelidoTextBox.Text) > 0)
                //        {
                //         ttpDicas.Show("Já existe um Cliente cadastrado com esse mesmo apelido\nUse um apelido diferente", cli_ApelidoTextBox, 1500);
                //         cli_ApelidoTextBox.Focus();
                //         cli_ApelidoTextBox.SelectAll();
                //        }

                if (lblStatus.Text == "Incluindo...")
                {
                        this.clienteTableAdapter1.Salvar
                        (cli_NomeTextBox.Text,
                        cli_CPFMaskedTextBox.Text,
                        cli_LogradouroTextBox.Text,
                        cli_BairroTextBox.Text,
                        cli_CidadeTextBox.Text,
                        cli_EmailTextBox.Text,
                        cli_FoneMaskedTextBox.Text,
                        cli_Fone2MaskedTextBox.Text,
                        cli_DtNascimentoDateTimePicker.Value,
                        DateTime.Now,
                        ceFuncoes.GravaImagem(iImagemCurrente),
                        cli_ApelidoTextBox.Text);
                        MessageBox.Show("Cliente salvo com sucesso", "Cadastro de clientes",MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblStatus.Text = "Consultando...";
                        this.depCliTableAdapter1.ClienteFillDependente(dataSet_Dados_Do_Banco_All1.DepCli, Convert.ToInt32(cli_IdLabel1.Text));
                        //this.depCliTableAdapter1.ClienteFillDependente(dataSet_Dados_Do_Banco_All1.DepCli, Convert.ToInt32(cli_IdLabel1.Text));
                        clienteTableAdapter1.Fill(dataSet_Dados_Do_Banco_All1.Cliente);
                        //this.tableAdapterManager1.UpdateAll(dataSet_Dados_Do_Banco_All1);
                }
                else
                {
                    this.clienteTableAdapter1.Alterar
                    (cli_NomeTextBox.Text,
                    cli_CPFMaskedTextBox.Text,
                    cli_LogradouroTextBox.Text,
                    cli_BairroTextBox.Text,
                    cli_CidadeTextBox.Text,
                    cli_EmailTextBox.Text,
                    cli_FoneMaskedTextBox.Text,
                    cli_Fone2MaskedTextBox.Text,
                    cli_DtNascimentoDateTimePicker.Value,
                    cli_ApelidoTextBox.Text,
                    cli_RGMaskedTextBox.Text, ceFuncoes.GravaImagem(iImagemCurrente),
                    Convert.ToInt32(cli_IdLabel1.Text));
                    MessageBox.Show("Cliente alterado com sucesso","Cadastro de clientes",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    lblStatus.Text = "Consultando...";
                    //this.tableAdapterManager1.UpdateAll(dataSet_Dados_Do_Banco_All1);
                } this.tableAdapterManager1.UpdateAll(dataSet_Dados_Do_Banco_All1);
            }

            catch// (Exception e) 
            {
             //   MessageBox.Show(e.Message);
            }
        }
        private void mAutoCompleta()
        {
            
            cli_BairroTextBox.AutoCompleteCustomSource = ceFuncoes.mRetornaDadosComplete("cli_Bairro", "Cliente");
            cli_CidadeTextBox.AutoCompleteCustomSource = ceFuncoes.mRetornaDadosComplete("cli_Cidade", "Cliente");

        }
        void bsAlgo_RowChanged(object sender, EventArgs e)
        {
            
            try
            {
                iImagemCurrente = this.cli_FotoPictureBox.Image = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(clienteTableAdapter1.RetornaFoto(Convert.ToInt16(cli_IdLabel1.Text))));

            }
            catch
            {

                cli_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
                iImagemCurrente = null;

            }
            if (iImagemCurrente == null)
                cli_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
        }
        private void frmCadCliente_Load(object sender, EventArgs e)
        {
            vbYes = true;
            clienteBindingSource.CurrentChanged += new EventHandler(bsAlgo_RowChanged);
            this.Width = 510; this.Height = 545;
            mCarregaBackgrounds();
            try
            {

                if (lblStatus.Text == "Alterando...")
                {
                    clienteTableAdapter1.ListarPorID(dataSet_Dados_Do_Banco_All1.Cliente, vIdCliente);
                }
                if (lblStatus.Text == "Incluindo...")
                {
                    clienteBindingSource.AddNew();
                }
                if (lblStatus.Text == "Consultando...")
                {
                    clienteTableAdapter1.Fill(dataSet_Dados_Do_Banco_All1.Cliente);
                }
                mAutoCompleta();
                if (cli_IdLabel1.Text != String.Empty)
                    this.depCliTableAdapter1.ClienteFillDependente(dataSet_Dados_Do_Banco_All1.DepCli, Convert.ToInt32(cli_IdLabel1.Text));
                bsAlgo_RowChanged(this, e);
            }
            catch { }
            mLerAsConfs();
            ceFuncoes.mDesativaBtns(this);
            ceFuncoes.TrataData(depcli_dataGridView);
            XDEvolution.Properties.Settings.Default.LoadFrmCadCliente = false;
        }
        public void CarregaDeps()
        {
            if (cli_IdLabel1.Text != String.Empty)
                this.depCliTableAdapter1.ClienteFillDependente(dataSet_Dados_Do_Banco_All1.DepCli, Convert.ToInt32(cli_IdLabel1.Text));

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadDependentes Dep = new frmCadDependentes(this, Convert.ToInt16(cli_IdLabel1.Text));
                if (cli_IdLabel1.Text != String.Empty && lblStatus.Text != "Incluindo...")
                {
                    Dep.AtCodigoCliente = Convert.ToInt16(cli_IdLabel1.Text);
                    Dep.ShowDialog();
                    depCliTableAdapter1.ClienteFillDependente
                        (dataSet_Dados_Do_Banco_All1.DepCli,
                        Convert.ToInt16(cli_IdLabel1.Text));
                }
                else
                {
                    MessageBox.Show("Salve o cliente atual primeiro!", "Adicionar dependente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch{ }
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (cli_NomeTextBox.Text == "")
            {
                ttpDicas.Show("Informe um nome", cli_NomeTextBox, 1500);
                cli_NomeTextBox.Focus();
            }
            else
            {
                try
                {
                    if (cli_ApelidoTextBox.Text == "")
                    {
                        cli_ApelidoTextBox.Text = cli_NomeTextBox.Text;
                    }
                    mSalvar();
                    mAutoCompleta();
                    frmPai.ListViewNivers();
                    frmPai.cboPesquisaClientes_SelectedIndexChanged(this,e);
                }
                catch{ }
            }

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Incluindo...";
                this.clienteBindingSource.AddNew();
            }
            catch { }
        }
        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblStatus.Text != "Incluindo...")
                {
                    if (MessageBox.Show("Deseja excluir este cliente?\n Todas as referências serão apagadas do Banco de Dados!","Confirmando Exclusão",MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        listaEsperaTableAdapter1.ExcluirPorCliente(Convert.ToInt32(cli_IdLabel1.Text));
                        locacaoTableAdapter1.ResetaCliente(Convert.ToInt32(cli_IdLabel1.Text));
                        depCliTableAdapter1.DeletaPorCliente(Convert.ToInt32(cli_IdLabel1.Text));
                        clienteTableAdapter1.Excluir(Convert.ToInt32(cli_IdLabel1.Text));
                        this.clienteBindingSource.RemoveCurrent();
                        MessageBox.Show("Cliente Excluído com Sucesso", "Excluindo Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try
                        {
                            this.tableAdapterManager1.UpdateAll(dataSet_Dados_Do_Banco_All1);
                        }catch{}

                    }
                    lblStatus.Text = "Consultando...";
                }
                else
                {
                    lblStatus.Text = "Consultando...";
                    this.clienteBindingSource.RemoveCurrent();
                    this.tableAdapterManager1.UpdateAll(dataSet_Dados_Do_Banco_All1);
                } frmPai.cboPesquisaClientes_SelectedIndexChanged(this, e);
            }
            catch { }
        }
        private void chbMostraDependentes_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chbMostraDependentes.Checked)
                    this.Height = this.Height + 140;
                else
                    this.Height = this.Height - 140;
            }
            catch{}
        }
        #region Efeito Botoes Pisca-pisca*********************************
        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnAdd.BackgroundImage = Properties.Resources.btnAdd;
            }
            catch {}
        }

        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            }
            catch { }
        }

        private void btnSalvar_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnSalvar.BackgroundImage = Properties.Resources.btnOk;
            }
            catch {}
        }

        private void btnSalvar_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            }
            catch {}
        }

        private void btnDel_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnDel.BackgroundImage = Properties.Resources.btnDel;
            }
            catch{ }
        }

        private void btnDel_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            }
            catch { }
        }
#endregion
        private void tsmDepId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmCadCliente == false)
                {


                    depcli_dataGridView.Columns["dep_Nome"].Visible =
                    XDEvolution.Properties.Settings.Default.tcliDepNome = tsmDepNome.Checked;
                    depcli_dataGridView.Columns["dep_DtCadastro"].Visible =
                    XDEvolution.Properties.Settings.Default.tcliDepDtCadastro = tsmDepDtCadastro.Checked;
                    depcli_dataGridView.Columns["dep_Cpf"].Visible =
                    XDEvolution.Properties.Settings.Default.tcliDepCpf = tsmDepCpf.Checked;
                    depcli_dataGridView.Columns["dep_Rg"].Visible =
                    XDEvolution.Properties.Settings.Default.tcliDepRg = tsmDepRg.Checked;

                    XDEvolution.Properties.Settings.Default.tcliDepDtNascimento = depcli_dataGridView.Columns["dep_DtNascimento"].Visible = tsmdataNascimento.Checked;
                }
            }
            catch {}
        }
        private void depcli_dataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.LoadFrmCadCliente == false)
            {

                XDEvolution.Properties.Settings.Default.tcliDepNomeI =
                depcli_dataGridView.Columns["dep_Nome"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliDepDtCadastroI =
                depcli_dataGridView.Columns["dep_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliDepCpfI =
                depcli_dataGridView.Columns["dep_Cpf"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliDepRgI =
                depcli_dataGridView.Columns["dep_Rg"].DisplayIndex;

                XDEvolution.Properties.Settings.Default.tcliDepDtNascimentoI = depcli_dataGridView.Columns["dep_DtNascimento"].DisplayIndex;
            }

        }
        private void btnDelDep_Click(object sender, EventArgs e)
        {
            Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DependenteTableAdapter dependenteTableAdapter = new DependenteTableAdapter();
            if (MessageBox.Show("Deseja excluir este dependente do cliente atual?", "Confirmando Exclusão", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                this.depCliTableAdapter1.Deletar
                (Convert.ToInt16(cli_IdLabel1.Text),
                (int)depcli_dataGridView.CurrentRow.Cells["depId"].Value);
                MessageBox.Show("Dependente excluído com sucesso desse Cliente", "Dependente excluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (MessageBox.Show("Deseja excluir as referencias a este dependente?\nobs.Isto escluirá definitivamente este dependente", "Confirmando Exclusão", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {

                    this.locacaoTableAdapter1.ResetaDependente((int)depcli_dataGridView.CurrentRow.Cells["depId"].Value);
                    this.depCliTableAdapter1.DeleteAllDeps
                ((int)depcli_dataGridView.CurrentRow.Cells["depId"].Value);
                    dependenteTableAdapter.Excluir((int)depcli_dataGridView.CurrentRow.Cells["depId"].Value);
                    MessageBox.Show("Dependente excluído com sucesso", "Dependente excluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                

                //this.tableAdapterManager1.UpdateAll(dataSet_Dados_Do_Banco_All1);
                this.depCliTableAdapter1.ClienteFillDependente(dataSet_Dados_Do_Banco_All1.DepCli, Convert.ToInt32(cli_IdLabel1.Text));
            }
        }
        public frmMenu frmPai { get; set; }
        public Image iImagemCurrente;
        private void cli_IdLabel1_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cli_IdLabel1.Text) < 0)
            {
                cli_IdLabel1.Text = (clienteTableAdapter1.RetornaMaxx() +1).ToString();
            }
            this.depCliTableAdapter1.ClienteFillDependente(dataSet_Dados_Do_Banco_All1.DepCli, Convert.ToInt32(cli_IdLabel1.Text));       
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            frmWebCan frmCam = new frmWebCan();
            frmCam.ShowDialog();
            if (XDEvolution.Properties.Settings.Default.GenteFoto != null)
                iImagemCurrente=cli_FotoPictureBox.Image = iImagemCurrente = XDEvolution.Properties.Settings.Default.GenteFoto;
        }
        private void lblStatus_TextChanged(object sender, EventArgs e)
        {
            if (lblStatus.Text == "Incluindo...")
            {
                btnAdd.Enabled = false;
                clienteBindingNavigator.Enabled = false;
            }

            if (lblStatus.Text == "Consultando...")
            {
                btnAdd.Enabled = true;
                clienteBindingNavigator.Enabled = true;
            }
        }
        clFuncoes ceFuncoes = new clFuncoes();

        bool vbYes;
        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DEP",depcli_dataGridView.CurrentRow.Cells["depId"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void cli_CPFMaskedTextBox_TextChanged(object sender, EventArgs e)
        {

            if(ceFuncoes.mVerificaCpf(cli_CPFMaskedTextBox.Text))
            {
            pcbCpf.Image=XDEvolution.Properties.Resources.minigreen;
            }
            else { pcbCpf.Image = XDEvolution.Properties.Resources.minired; }

        }

    }
}
