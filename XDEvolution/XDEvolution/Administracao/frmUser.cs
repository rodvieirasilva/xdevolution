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
using System.Text.RegularExpressions;


namespace XDEvolution.Administracao
{
    public partial class frmUser : Form
    {
        private void mCarregaBackgrounds()
        {
            btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            pictureBox1.Image = Properties.Resources.tileContaUsuario;
        }
        public void mCarregaPoucasColunas(){

            usuarioDataGridView.Columns["usr_Login"].Visible = loginToolStripMenuItem.Checked=XDEvolution.Properties.Settings.Default.usrLogin;
            usuarioDataGridView.Columns["usr_Nivel"].Visible = nivelToolStripMenuItem.Checked = XDEvolution.Properties.Settings.Default.usrNivel;
            usuarioDataGridView.Columns["usr_Login"].DisplayIndex=XDEvolution.Properties.Settings.Default.usrLoginI;
            usuarioDataGridView.Columns["usr_Nivel"].DisplayIndex=XDEvolution.Properties.Settings.Default.usrNivelI;
        }
        Classes.clFuncoes ceFuncoes = new Classes.clFuncoes();
        private void mSalvar()
        {
            try
            {     
                if (usr_LoginTextBox.Text == "")
                {
                    ttpDicas.Show("O campo Login está vazio", usr_LoginTextBox, 1000);
                    usr_LoginTextBox.Focus();
                }
                else if (usr_SenhaTextBox.Text == "")
                {
                    ttpDicas.Show("Digite uma Senha", usr_SenhaTextBox, 1000);
                    usr_SenhaTextBox.Focus();
                }
                else if (usr_SenhaTextBox.Text != txtConfirmaSenha.Text)
                {
                    ttpDicas.Show("O campo Senha está diferente do campo Confirma Senha", txtConfirmaSenha, 1000);
                    txtConfirmaSenha.Focus();
                }

                else
                {
                    if (Convert.ToInt32(usuarioTableAdapter.ChecaLoginDuplo(usr_LoginTextBox.Text,Convert.ToInt32(usr_IdLabel1.Text))) > 0)
                    {
                        MessageBox.Show("Já existe um Usuário com este mesmo Login!\nEscolha um login diferente.", "Cadastro de usuário", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        usr_LoginTextBox.Focus();
                        usr_LoginTextBox.SelectAll();
                        return;
                    }
                    if (lblStatus.Text == "Incluindo...")
                    {
                            usuarioTableAdapter.Salvar(usr_LoginTextBox.Text,
                                usr_SenhaTextBox.Text,
                                              (int)usr_NivelNumericUpDown.Value, ceFuncoes.GravaImagem(iImagemCurrente));
                            lblStatus.Text = "Consultando...";
                            MessageBox.Show("Usuário Salvo com Sucesso", "Cadastro de usuário", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.usuarioTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Usuario);
                    }
                    else
                    {
                        
                        usuarioTableAdapter.Alterar(usr_LoginTextBox.Text,
                            usr_SenhaTextBox.Text,
                            (int)usr_NivelNumericUpDown.Value, ceFuncoes.GravaImagem(iImagemCurrente),
                            Convert.ToInt16(usr_IdLabel1.Text));
                        lblStatus.Text = "Consultando...";
                        MessageBox.Show("Usuário Alterado com Sucesso","Alterando usuário",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        this.Close();
                    }
                    this.usuarioTableAdapter.Fill(dataSet_Dados_Do_Banco_All.Usuario);
                }
            }
            catch { }
            
        }
        public frmUser(frmMenu frmMenu)
        {
            InitializeComponent();
            frmPai = frmMenu;

        }
        void bsAlgo_RowChanged(object sender, EventArgs e)
        {
            try
            {
                txtConfirmaSenha.Text = String.Empty;
                usr_SenhaTextBox.Text = String.Empty;
                clFuncoes ceFuncoes = new clFuncoes();
                if (usr_IdLabel1.Text == "1")
                {
                    btnDel.Enabled = false;
                    usr_NivelNumericUpDown.Maximum = 3;
                    usr_NivelNumericUpDown.Value = 3;
                    usr_NivelNumericUpDown.Enabled = false;
                }

                else if (XDEvolution.Properties.Settings.Default.CurrentUserId == Convert.ToInt16(usr_IdLabel1.Text))
                {
                    usr_NivelNumericUpDown.Maximum = 2;        
                    usr_NivelNumericUpDown.Enabled = false; btnDel.Enabled = false;
                }


                else
                {
                    usr_NivelNumericUpDown.Maximum = 2;
                    usr_NivelNumericUpDown.Value = 0;
                    usr_NivelNumericUpDown.Enabled =
                    usr_NivelNumericUpDown.Enabled = btnSalvar.Enabled = btnDel.Enabled = true;
                }
            }
            catch { }
            try
            {
                iImagemCurrente = this.usr_FotoPictureBox.Image = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(usuarioTableAdapter.RetornaFoto(Convert.ToInt16(usr_IdLabel1.Text))));

            }
            catch
            {

                usr_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
                iImagemCurrente = null;

            }
            if (iImagemCurrente == null)
                usr_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
        }


        bool cond=false;   
        public void frmUser_Load(object sender, EventArgs e)
        {

            //mCarregaBackgrounds();
            ceFuncoes.mDesativaBtns(this);
            usuarioBindingSource.CurrentChanged += new EventHandler(bsAlgo_RowChanged);
            Load1 = false;
            if (lblStatus.Text == "Alterando...")
            {
                this.usuarioTableAdapter.ListarporID(this.dataSet_Dados_Do_Banco_All.Usuario,
                    XDEvolution.Properties.Settings.Default.CurrentUserId);
                btnAdd.Enabled = false;

            }
            else
            {
                this.usuarioTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Usuario);
                btnAdd.Enabled = true;
            }
            //mCarregaPoucasColunas();
            Load1 = true;
            bsAlgo_RowChanged(this, e);
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Incluindo...";
            usuarioBindingSource.AddNew();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (usr_IdLabel1.Text == "1")
                {
                    MessageBox.Show("Não é permitido Excluir o Administrador do Sistema", "Cadastro de usuário", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                }
                else if (MessageBox.Show("Quer mesmo Excluir este Usuário?\nTodas as suas refêrencias serão apagadas",
                   "Confirmando Exclusão",
                   MessageBoxButtons.OKCancel,
                   MessageBoxIcon.Question) == DialogResult.OK)
                {
                    try
                    {
                        locacaoTableAdapter.ResetaAtendente(Convert.ToInt16(usr_IdLabel1.Text));
                        usuarioTableAdapter.Deletar(Convert.ToInt16(usr_IdLabel1.Text));
                        this.usuarioBindingSource.RemoveCurrent();
                        MessageBox.Show("Usuário Excluído com Sucesso");
                        this.tableAdapterManager.UpdateAll(dataSet_Dados_Do_Banco_All);
                    }
                    catch
                    {
                        //MessageBox.Show(ex.Message);
                        return;
                    }
                }
                lblStatus.Text = "Consultando...";
            }
            catch {}

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            mSalvar();
            usr_LoginTextBox.Focus();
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

        public Sistema.frmMenu frmPai { get; set; }

        private void usr_FotoPictureBox_DoubleClick(object sender, EventArgs e)
        {
            frmWebCan frmCam = new frmWebCan();
            frmCam.ShowDialog();
            if (XDEvolution.Properties.Settings.Default.GenteFoto != null)
            {
                iImagemCurrente = usr_FotoPictureBox.Image = XDEvolution.Properties.Settings.Default.GenteFoto;
            }
        }

        private void lblStatus_TextChanged(object sender, EventArgs e)
        {
            if (lblStatus.Text == "Incluindo...")
            {
                btnAdd.Enabled = false;
                usuarioDataGridView.Enabled = false;
            }

            if (lblStatus.Text == "Consultando...")
            {
                btnAdd.Enabled = true;
                usuarioDataGridView.Enabled = true;
            }
        }
        bool Load1;
        private void nomeUsuárioToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            if(Load1)
            {
            XDEvolution.Properties.Settings.Default.usrLogin=usuarioDataGridView.Columns["usr_Login"].Visible = loginToolStripMenuItem.Checked;
            XDEvolution.Properties.Settings.Default.usrNivel = usuarioDataGridView.Columns["usr_Nivel"].Visible = nivelToolStripMenuItem.Checked;
            }
        }

        private void usuarioDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            XDEvolution.Properties.Settings.Default.usrLoginI = usuarioDataGridView.Columns["usr_Login"].DisplayIndex;

            XDEvolution.Properties.Settings.Default.usrNomeI=usuarioDataGridView.Columns["usr_Nome"].DisplayIndex;

            XDEvolution.Properties.Settings.Default.usrNivelI=usuarioDataGridView.Columns["usr_Nivel"].DisplayIndex;
        }
        public Image iImagemCurrente;
        private void usr_IdLabel1_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToInt16(usr_IdLabel1.Text) < 0)
            {
                usr_IdLabel1.Text = (usuarioTableAdapter.RetornaValorMaxx() - Convert.ToInt16(usr_IdLabel1.Text)).ToString();
            }

            clFuncoes ceFuncoes = new clFuncoes();
            try
            {
                iImagemCurrente = this.usr_FotoPictureBox.Image = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(usuarioTableAdapter.RetornaFoto(Convert.ToInt16(usr_IdLabel1.Text))));
               
            }
            catch
            {

                this.usr_FotoPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg"); iImagemCurrente = null;
            }
        }

        private void usr_LoginTextBox_TextChanged(object sender, EventArgs e)
        {
            
            string[] invalidChars = new string[] { @"\\",@":",@"*",@"?",@"\",@"<",@">",@"|",@"^",@"/", @"[", @"-", @"¨", @"#", @"+", @"%", @"*", @"]", @"=", @"~" };
            try
            {
                for (int i = 1; i < 21; i++)
                    while (usr_LoginTextBox.Text.IndexOf(invalidChars[i]) > -1)
                    {
                        ttpDicas.SetToolTip(usr_LoginTextBox,@"Não é permitdo \,:,*,?,\,<,>,|,^,/, [,\"+@"-, ¨, #, +, %, *, ], =, ~ neste campo!!!");
                        
                        usr_LoginTextBox.Text = usr_LoginTextBox.Text.Remove(@usr_LoginTextBox.Text.IndexOf(@invalidChars[i]), 1);
                    }
            }
            catch { }
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

    }
}
