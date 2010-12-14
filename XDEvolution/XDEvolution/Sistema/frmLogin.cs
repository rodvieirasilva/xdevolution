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
using System.IO;
using XDEvolution.Classes;
using XDEvolution.Administracao;
namespace XDEvolution.Sistema
{
    public partial class frmLogin : Form
    {
        public string Excessao;
        clFuncoes ceFuncoes = new clFuncoes();
        
        public frmLogin(frmMenu frmMenu)
        {
            try
            {
                InitializeComponent();
                frmPai = frmMenu;
            }
            catch{}
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {

                // try
                {

                    if (usuarioTableAdapter.RetornaUser(this.dataSet_Dados_Do_Banco_All.Usuario, txtSenha.Text, txtNomeUsuario.Text) == 1)
                    {
                        XDEvolution.Properties.Settings.Default.CurrentUserId = Convert.ToInt16(usuarioTableAdapter.RetornaIdUser(txtSenha.Text, txtNomeUsuario.Text));
                        XDEvolution.Properties.Settings.Default.CurrentUserLogin = usuarioTableAdapter.RetornaLoginUser(txtSenha.Text, txtNomeUsuario.Text);
                        XDEvolution.Properties.Settings.Default.CurrentUser_Nivel = (int)usuarioTableAdapter.RetornaNivelUser(txtSenha.Text, txtNomeUsuario.Text);
                        XDEvolution.Properties.Settings.Default.CurrentUserImage = ceFuncoes.LerImagem(usuarioTableAdapter.RetornaFotoUsr(txtSenha.Text, txtNomeUsuario.Text));
                        XDEvolution.Properties.Settings.Default.CurrentUserNome = usuarioTableAdapter.RetornaNome(txtSenha.Text, txtNomeUsuario.Text);
                        txtSenha.Enabled = btnEntrar.Enabled= txtNomeUsuario.Enabled = false;
                        timer1.Enabled = true;     
                    }
                    else
                    {
                        vi++;
                        if (vi < 5 && vi != 0)
                        {
                            MessageBox.Show("Usuário ou senha incorreto.\nVocê tem mais " + (5 - vi) + " Tentativas.\n", "Informação do sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtSenha.Text = String.Empty;
                        }

                        else { ceFuncoes.mSalvarAberto(); Application.ExitThread(); }
                    }
                }
                //  catch{}
        }
        public string[] Args;
        public delegate void ProcessParametersDelegate(object sender, string[] args);
        public void ProcessParameters(object sender, string[] args)
        {
            if (args.Length > 0)
            {
                foreach (Form form in Application.OpenForms)
                {
                    if (form.Name == "frmMenu" && XDEvolution.Properties.Settings.Default.CurrentUser_Nivel == 3 && args.Length > 0)
                    {
                        foreach (string ag in args)
                        {
                            if (ag.IndexOf(".xdb") >= 0)
                            {
                                frmBack frmBack = new frmBack(null, ag);
                                frmBack.ShowDialog();
                                return;
                            }

                        }
                    }

                    else { MessageBox.Show("Faça logon com um usuário que tenha permissão para realizar backup!", "XDEvolution Backup", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); }
                }
            }
            
            // The form has loaded, and initialization will have been be done.

            // Add the command-line arguments to our textbox, just to confirm that
            // it reached here.
            if (args != null && args.Length != 0)
            {
                //txtArgs.Text += DateTime.Now.ToString("mm:ss.ff") + " ";
             //   for (int i = 0; i < args.Length; i++)
                {
            //        txtArgs.Text += args[i] + " ";
                }
             //   txtArgs.Text += "\r\n";
            }
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            if (this.Args != null)
            {
                ProcessParameters(null, this.Args);
                this.Args = null;
            }
            txtNomeUsuario.Enabled=txtSenha.Enabled= btnEntrar.Enabled = true;            
            vi = 0;
            txtNomeUsuario.Text = "";
            txtSenha.Text = "";

        }

        private void frmLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnEntrar_Click(this,e);
            }
        }



        public Sistema.frmMenu frmPai;

        public int vi { get; set; }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Opacity -= 0.03D;
            if (Opacity == 0)
            {
                timer1.Enabled = false;
                this.Hide();
                frmSplash frmSplash = new Sistema.frmSplash(this);
                frmSplash.vbCarrregaLis = false;
                if (frmPai == null)
                {
                    //frmSplash.vbCarrregaLis = true;
                }
                frmSplash.Show();
            }
        }
    }
}
