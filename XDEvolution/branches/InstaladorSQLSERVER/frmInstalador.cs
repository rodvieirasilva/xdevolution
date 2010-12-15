using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;

namespace InstaladorSQLSERVER
{
    public partial class frmInstalador : Form
    {
        public frmInstalador()
        {
            InitializeComponent();
        }

        private void btnInstalar_Click(object sender, EventArgs e)
        {

            if (txtNomeEmpresa.Text == "")
            {
                txtNomeEmpresa.Focus();

            }
            else
            {
                InstallExpress();
            }
        }

        Process p = new Process();
        void InstallExpress()
        {

            ProcessStartInfo psi = new ProcessStartInfo();

            psi.FileName = @"SQLSERVER\setup.exe";

            psi.Arguments = "/qn username=\"sa\" companyname=\"" + txtNomeEmpresa.Text + "\"" +
            " addlocal=ALL  disablenetworkprotocols=\"0\"" +
            "instancename=\"XDBD\" SECURITYMODE=\"SQL\" SAPWD=\"" +
            "XDBD00xd\" /Q /HIDECONSOLE";

            lblInstancia.Text = "XDBD";
            lblSenha.Text = "XDBD00xd";
            lblUsr.Text = "sa";
            p.StartInfo = psi;
            p.Start();
            this.Hide();
            nfiInstalando.Visible = true;

            nfiInstalando.ShowBalloonTip(5000, "Instalando SQLSERVER...", "Espere até a conclusão da instalação..", ToolTipIcon.Info);
            p.WaitForExit();
            this.Show();
            MessageBox.Show("Tente novamente executar XDEvoltuion", "Instalação concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void frmInstalador_Load(object sender, EventArgs e)
        {

        }
    }
}
