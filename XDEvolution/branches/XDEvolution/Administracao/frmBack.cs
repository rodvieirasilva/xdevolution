using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using XDEvolution.Sistema;
using System.IO;
using XDEvolution.Extensoes;
using XDEvolution.Classes;

namespace XDEvolution.Administracao
{
    public partial class frmBack : Form
    {
        public frmMenu frmPai;
        public string Arq;
        public frmBack(frmMenu frmPai,string arq)
        {
            this.Arq = arq;
            this.frmPai = frmPai;
            InitializeComponent();
            if (arq != "")
            {
                lblAR.Text = Path.GetFileName(arq);
            }
        }

        public string vsBanco;
        private void btnSqlComand_Click(object sender, EventArgs e)
        {
            sfdBack.InitialDirectory = Path.GetDirectoryName(Application.ExecutablePath) + @"\Backup\";
            sfdBack.FileName = DateTime.Now.Day.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Year.ToString() + "(" + DateTime.Now.Hour.ToString() + "h" + DateTime.Now.Minute.ToString() + "min)";
            if(sfdBack.ShowDialog()==DialogResult.OK)
            bgwBackup.RunWorkerAsync();
        }

      //  public string vsConex;
      //  public string vsConex2;
        clFuncoes ceFuncoes = new clFuncoes();
        private void btnDMO_Click(object sender, EventArgs e)
        {
            if (Arq == "")
            {
                ofdProcuraXdb.InitialDirectory = Path.GetDirectoryName(Application.ExecutablePath) + @"\Backup\";

                if (ofdProcuraXdb.ShowDialog() == DialogResult.OK)
                {
                    lblAR.Text = Path.GetFileName(ofdProcuraXdb.FileName);
                    bgwRestaurar.RunWorkerAsync();
                }
                else { return; }
            }
            else {
                ofdProcuraXdb.FileName = Arq;
                lblAR.Text = Path.GetFileName(ofdProcuraXdb.FileName);
                bgwRestaurar.RunWorkerAsync();
            }

            
        }
        private void frmBack_Load(object sender, EventArgs e)
        {
            vsBanco = ceFuncoes.mLerOBanco();
        }

        private void bgwRestaurar_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {

                string arqX = ofdProcuraXdb.FileName;
                if (arqX != "")
                {
                    SqlConnection LCN = new SqlConnection();

                    LCN.ConnectionString = ceFuncoes.mLerConexMaster();
                    LCN.Open();
                    bgwRestaurar.ReportProgress(2, "Abrindo Conexão...");
                    SqlCommand LCom = new SqlCommand();
                    string LStrSql = "";
                    try
                    {
                        LCom.Connection = LCN;
                        if (!File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + @"\Backup\" + DateTime.Now.Day.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Year.ToString() + "(" + DateTime.Now.Hour.ToString() + "h" + DateTime.Now.Minute.ToString() + "min)" + ".xdb"))
                        {
                            LStrSql = @"ALTER DATABASE " + vsBanco + " SET MULTI_USER  " + "BACKUP DATABASE [" + vsBanco + "] TO DISK='" + Path.GetDirectoryName(Application.ExecutablePath) + @"\Backup\" + DateTime.Now.Day.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Year.ToString() + "(" + DateTime.Now.Hour.ToString() + "h" + DateTime.Now.Minute.ToString() + "min)" + ".xdb" + "' WITH COPY_ONLY";
                            LCom.CommandText = LStrSql;
                            LCom.ExecuteNonQuery();

                        }
                        bgwRestaurar.ReportProgress(50, "Criando Backup...");
                        LStrSql = @"DECLARE @DatabaseName nvarchar(50) SET @DatabaseName = N'" + vsBanco + "'" + "DECLARE @SQL varchar(max) SET @SQL = '' SELECT @SQL = @SQL + 'Kill ' + Convert(varchar, SPId) + ';' FROM MASTER..SysProcesses WHERE DBId = DB_ID(@DatabaseName) AND SPId <> @@SPId  EXEC(@SQL) ";
                        LCom.CommandText = LStrSql;
                        LCom.ExecuteNonQuery();

                        LStrSql = @"ALTER DATABASE " + vsBanco + " SET MULTI_USER  " +
                        " RESTORE DATABASE " + vsBanco +
                  @" FROM DISK = " + "'" + arqX + "' ";
                        LCom.CommandText = LStrSql;
                        bgwRestaurar.ReportProgress(80, "Restaurando...");
                        LCom.ExecuteNonQuery();
                        LCN.Close();
                        bgwRestaurar.ReportProgress(100, "Conclído...");
                        e.Result = "Completo";
                    }
                    catch (Exception ex)
                    {
                        e.Result = "";
                        LCN.Close();
                        
                    }
                }
            }
            catch { e.Result = ""; }
        }

        private void bgwRestaurar_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            pgbStatus.Value= e.ProgressPercentage;
            lblStatus.Text = e.UserState.ToString();
        }

        private void bgwRestaurar_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Result == "Completo")
            {
                System.Threading.Thread.Sleep(1500);
                MessageBox.Show("Backup Gerado com Sucesso", "XDBackup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Arq = lblAR.Text = "";
            }
            else { pgbStatus.Value=0; System.Threading.Thread.Sleep(1500); MessageBox.Show("Houve um erro ao tentar executar o Backup!", "XDBckup", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void bgwBackup_DoWork(object sender, DoWorkEventArgs e)
        {
            SqlConnection LCN = new SqlConnection();
            SqlCommand LCom = new SqlCommand();
            string LStrSql = "";
            LCN.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;//"Data Source=(local);Initial Catalog=Master;Integrated Security=true";
            try
            {

                bgwBackup.ReportProgress(1, "Abrindo Conexão...");
                //Abrindo a conexão
                LCN.Open();
                LCom.Connection = LCN;
                //Criando o Comando que será executado para gerar o Backup
                //                                                  [Nome do Banco de Dados]             [Caminho do Servidor]
                LStrSql = @"ALTER DATABASE " + vsBanco + " SET MULTI_USER  " + "BACKUP DATABASE [" + vsBanco + "] TO DISK='" + sfdBack.FileName + "' WITH COPY_ONLY";
                LCom.CommandText = LStrSql;
                bgwBackup.ReportProgress(50, "Gerado Backup...");
                LCom.ExecuteNonQuery();
                bgwBackup.ReportProgress(100, "Backup Gerado com Sucesso...");
                e.Result = "Completo";
                LCN.Close();
            }
            catch (Exception ex)
            {
                e.Result = "";
                LCN.Close();
            }
        }

        private void bgwBackup_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            pgbStatus.Value = e.ProgressPercentage;
            lblStatus.Text = e.UserState.ToString();
        }

        private void bgwBackup_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Result == "Completo")
            {
                System.Threading.Thread.Sleep(1500);
                MessageBox.Show("Backup Gerado com Sucesso", "XDBackup", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
            else { pgbStatus.Value = 0; System.Threading.Thread.Sleep(1500); MessageBox.Show("Houve um erro ao tentar executar o Backup", "XDBackup", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
