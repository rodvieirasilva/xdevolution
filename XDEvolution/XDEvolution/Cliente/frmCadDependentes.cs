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
using XDEvolution.Classes;


namespace XDEvolution.Cliente
{
    public partial class frmCadDependentes : Form
    {
        private void mCarregaBackgrounds()
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            pictureBox1.Image = Properties.Resources.tileCadDep;
        }
        public void mLerAsConfs()
        {
            try
            {
                XDEvolution.Properties.Settings.Default.LoadFrmCadDep = true;
                tsmDepId.Checked = dependenteDataGridView.Columns["dep_Id"].Visible = XDEvolution.Properties.Settings.Default.tdepId;

                tsmDepNome.Checked = dependenteDataGridView.Columns["dep_Nome"].Visible = XDEvolution.Properties.Settings.Default.tdepNome;

                tsmDepDtCadastro.Checked = dependenteDataGridView.Columns["dep_DtCadastro"].Visible = XDEvolution.Properties.Settings.Default.tdepDtCadastro;

                tsmDepCpf.Checked = dependenteDataGridView.Columns["dep_Cpf"].Visible = XDEvolution.Properties.Settings.Default.tdepCpf;

                tsmDepRg.Checked = dependenteDataGridView.Columns["dep_Rg"].Visible = XDEvolution.Properties.Settings.Default.tdepRg;		
				
				dependenteDataGridView.Columns["dep_Id"].DisplayIndex = XDEvolution.Properties.Settings.Default.tdepIdI;

                dependenteDataGridView.Columns["dep_Nome"].DisplayIndex = XDEvolution.Properties.Settings.Default.tdepNomeI;

                dependenteDataGridView.Columns["dep_DtCadastro"].DisplayIndex = XDEvolution.Properties.Settings.Default.tdepDtCadastroI;

                dependenteDataGridView.Columns["dep_Cpf"].DisplayIndex = XDEvolution.Properties.Settings.Default.tdepCpfI;

                dependenteDataGridView.Columns["dep_Rg"].DisplayIndex = XDEvolution.Properties.Settings.Default.tdepRgI;


                dependenteDataGridView.Columns["dep_DtNascimento"].DisplayIndex=XDEvolution.Properties.Settings.Default.tdepDtNascimentoI;
                dependenteDataGridView.Columns["dep_DtNascimento"].Visible = dataNascimentoToolStripMenuItem.Checked = XDEvolution.Properties.Settings.Default.tdepDtNascimento;
				
				
            }
            catch{}
            }

        private int atCodigoCliente;

        public int AtCodigoCliente
        {
            get { return atCodigoCliente; }
            set { atCodigoCliente = value; }
        }
       // public void RecebeIdeSalva(int Codigo) { }

        public frmCadDependentes(Form frmPai, int AtCodigoCliente)
        {
            try
            {
                this.AtCodigoCliente = AtCodigoCliente;
                InitializeComponent();
                this.frmPai = frmPai;
            }
            catch{}
        }
        public frmCadDependentes(frmCadCliente frmPai,int AtCodigoCliente)
        {
            try
            {
                this.AtCodigoCliente = AtCodigoCliente;
                InitializeComponent();
                this.frmPai2 = frmPai;
            }
            catch{}
        }

    

        private void frmCadDependentes_Load(object sender, EventArgs e)
        {
            try
            {
                //mCarregaBackgrounds();
                this.dependenteTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Dependente);
                clFuncoes ceFuncoes= new clFuncoes();
                
                bsAlgo_RowChanged(this, e);
                ceFuncoes.mDesativaBtns(this);
                ceFuncoes.TrataData(dependenteDataGridView);
                dependenteBindingSource.CurrentChanged += new EventHandler(bsAlgo_RowChanged);
                if (this.AtCodigoCliente == 0)
                {
                    adicionarParaOClienteAtualToolStripMenuItem.Enabled = btnAddToCurrentCliente.Enabled = false;

                }
            }
            catch{}
            mLerAsConfs();
            XDEvolution.Properties.Settings.Default.LoadFrmCadDep = false;
            //dep_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");

        }
        void bsAlgo_RowChanged(object sender, EventArgs e)
        {
            clFuncoes ceFuncoes = new clFuncoes();
            try
            {
                iImagemCurrente = this.dep_FotoPictureBox.Image = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(dependenteTableAdapter.RetornaFoto(Convert.ToInt16(dep_IdLabel1.Text))));

            }
            catch
            {
                
                dep_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
                iImagemCurrente = null;
             
            }
            if (iImagemCurrente == null)
               dep_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
        }
        private void tsmDepId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmCadDep == false)
                {
                    dependenteDataGridView.Columns["dep_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.tdepId = tsmDepId.Checked;
                    dependenteDataGridView.Columns["dep_Nome"].Visible =
                    XDEvolution.Properties.Settings.Default.tdepNome = tsmDepNome.Checked;
                    dependenteDataGridView.Columns["dep_DtCadastro"].Visible =
                    XDEvolution.Properties.Settings.Default.tdepDtCadastro = tsmDepDtCadastro.Checked;
                    dependenteDataGridView.Columns["dep_Cpf"].Visible =
                    XDEvolution.Properties.Settings.Default.tdepCpf = tsmDepCpf.Checked;
                    dependenteDataGridView.Columns["dep_Rg"].Visible =
                    XDEvolution.Properties.Settings.Default.tdepRg = tsmDepRg.Checked;

                    dependenteDataGridView.Columns["dep_DtNascimento"].Visible = XDEvolution.Properties.Settings.Default.tdepDtNascimento = dataNascimentoToolStripMenuItem.Checked;
                }
            }
            catch{}
        }

        private void dependenteDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.LoadFrmCadDep == false)
            {
                XDEvolution.Properties.Settings.Default.tdepIdI =
                dependenteDataGridView.Columns["dep_Id"].DisplayIndex;
                      XDEvolution.Properties.Settings.Default.tdepNomeI =
                dependenteDataGridView.Columns["dep_Nome"].DisplayIndex;
                    XDEvolution.Properties.Settings.Default.tdepDtCadastroI =
                dependenteDataGridView.Columns["dep_DtCadastro"].DisplayIndex;
                     XDEvolution.Properties.Settings.Default.tdepCpfI =
                dependenteDataGridView.Columns["dep_Cpf"].DisplayIndex;
                   XDEvolution.Properties.Settings.Default.tdepRgI =
                dependenteDataGridView.Columns["dep_Rg"].DisplayIndex;

                  XDEvolution.Properties.Settings.Default.tdepDtNascimentoI=  dependenteDataGridView.Columns["dep_DtNascimento"].DisplayIndex;
             }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (dep_NomeTextBox.Text == "")
            {
                ttpDicas.Show("O campo Nome não pode ser nulo",dep_NomeTextBox,1000);
                dep_NomeTextBox.Focus();
                dep_NomeTextBox.SelectAll();
            }

            else
            {
                clFuncoes ceFuncoes = new clFuncoes();
                 try
                    {
                        if (lblStatus.Text == "Incluindo...")
                        {
                            if (this.dependenteTableAdapter.ChecaNomeDuplo(dep_NomeTextBox.Text) > 0)
                            {
                                ttpDicas.Show("Já existe um Cliente cadastrado com esse mesmo Nome\nAdicione uma letra ou número para diferenciar os cadastros", dep_NomeTextBox, 1000);
                                dep_NomeTextBox.Focus();
                                dep_NomeTextBox.SelectAll();
                            }

                            else
                            {
                                dependenteTableAdapter.Salvar
                                    (dep_NomeTextBox.Text,
                                    dep_RgMaskedTextBox.Text,
                                    dep_CpfMaskedTextBox.Text,
                                    DateTime.Today,ceFuncoes.GravaImagem(iImagemCurrente),dep_DtNascimentoDateTimePicker.Value);
                                    MessageBox.Show("Dependente salvo com sucesso");
                                    lblStatus.Text = "Consultando...";
                                    this.dependenteTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Dependente);
                            }
                        }

                        else
                        {
                            dependenteTableAdapter.Alterar
                                (dep_NomeTextBox.Text,
                                dep_RgMaskedTextBox.Text,
                                dep_CpfMaskedTextBox.Text,dep_DtNascimentoDateTimePicker.Value,ceFuncoes.GravaImagem(iImagemCurrente),
                                Convert.ToInt16(dep_IdLabel1.Text));
                                MessageBox.Show("Dependente alterado com sucesso","Alterando dependente",MessageBoxButtons.OK,MessageBoxIcon.Information);
                                lblStatus.Text = "Consultando...";
                        }
                        this.dependenteTableAdapter.Fill(dataSet_Dados_Do_Banco_All.Dependente);
                    }
                    catch{}
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (depCliTableAdapter.RetornaDepCliF(dataSet_Dados_Do_Banco_All.DepCli, atCodigoCliente, (int)dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value) > 0)
                {
                    MessageBox.Show("Este Dependente já foi adicionado para este Cliente", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    MessageBox.Show("Dependente adicionado com sucesso", "Cadastro de dependente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    depCliTableAdapter.SalvaOsIds((int)dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value, atCodigoCliente);
                }
            }
            catch { MessageBox.Show("Este Dependente já foi adicionado para este Cliente", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            if (frmPai2 is frmCadCliente && frmPai2 != null)
            {
                frmPai2.CarregaDeps();
            }



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Incluindo...";
            this.dependenteBindingSource.AddNew();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza que desja excluir permanetemente este dependente?", "Confirmando exclusão", MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
            {
                try
                {
                    this.locacaoTableAdapter1.ResetaDependente(Convert.ToInt32(dep_IdLabel1.Text));
                    try
                    {
                        this.depCliTableAdapter.Deletar(atCodigoCliente, (int)dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value);

                    }
                    catch { }
                    this.depCliTableAdapter.DeleteAllDeps
                (Convert.ToInt32(dep_IdLabel1.Text));
                    this.dependenteTableAdapter.Excluir((int)dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value);
                    MessageBox.Show("Dependente excluído com sucesso","Exclusão de dependente",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    this.dependenteTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Dependente);
                }
                catch
                    {                   
                    }
            }
            lblStatus.Text = "Consultando...";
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

        public Form frmPai { get; set; }

        private void dep_FotoPictureBox_DoubleClick(object sender, EventArgs e)
        {
            frmWebCan frmCam = new frmWebCan();
            frmCam.ShowDialog();
            if (XDEvolution.Properties.Settings.Default.GenteFoto!=null)
            iImagemCurrente = dep_FotoPictureBox.Image= XDEvolution.Properties.Settings.Default.GenteFoto;
        }

        private void lblStatus_TextChanged(object sender, EventArgs e)
        {
            if (lblStatus.Text == "Incluindo...")
            {
                btnAdd.Enabled = false;
                dependenteBindingNavigator.Enabled = false;
                dependenteDataGridView.Enabled = false;
            }

            if (lblStatus.Text == "Consultando...")
            {
                btnAdd.Enabled = true;
                dependenteBindingNavigator.Enabled = true;
                dependenteDataGridView.Enabled = true;
            }
        }

        public frmCadCliente frmPai2 { get; set; }
        Image iImagemCurrente;

        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DEP",dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void dep_IdLabel1_TextChanged(object sender, EventArgs e)
        {

          //      btnAdd.Enabled = btnDel.Enabled = !(dep_IdLabel1.Text == "1");


            if (Convert.ToInt16(dep_IdLabel1.Text) < 0)
            {
                dep_IdLabel1.Text = (dependenteTableAdapter.RetornaMaxx() + 1).ToString();
            }
        }

        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            this.dependenteTableAdapter.FillPorCaractre(dataSet_Dados_Do_Banco_All.Dependente,txtFiltrar.Text);
        }
        clFuncoes ceFuncoes = new clFuncoes();
        private void dep_CpfMaskedTextBox_TextChanged(object sender, EventArgs e)
        {
            if (ceFuncoes.mVerificaCpf(dep_CpfMaskedTextBox.Text))
            {
                pcbCpf.Image = XDEvolution.Properties.Resources.minigreen;
            }
            else { pcbCpf.Image = XDEvolution.Properties.Resources.minired; }
        }

        private void dependenteDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (atCodigoCliente == 0)
            { }

            else
            {
                try
                {
                    if (depCliTableAdapter.RetornaDepCliF(dataSet_Dados_Do_Banco_All.DepCli, atCodigoCliente, (int)dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value) > 0)
                    {
                        MessageBox.Show("Este Dependente já foi adicionado para este Cliente", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else
                    {
                        MessageBox.Show("Dependente adicionado com sucesso", "Cadastro de dependente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        depCliTableAdapter.SalvaOsIds((int)dependenteDataGridView.CurrentRow.Cells["dep_Id"].Value, atCodigoCliente);
                    }
                }
                catch { MessageBox.Show("Este Dependente já foi adicionado para este Cliente", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                if (frmPai2 is frmCadCliente && frmPai2 != null)
                {
                    frmPai2.CarregaDeps();
                }
            }
        }


    }
}
