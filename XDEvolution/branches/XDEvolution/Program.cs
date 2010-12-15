using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using XDEvolution.Sistema;
using XDEvolution.Extensoes;
using XDEvolution.Classes;
using Microsoft.Win32;
using System.IO;
using Microsoft.VisualBasic;
using System.Diagnostics;
using XDEvolution.Administracao;
using Microsoft.VisualBasic.ApplicationServices;
using System.Data.SqlClient;


namespace XDEvolution
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        
        static void Main(string[] args)
        {
            clFuncoes ceFuncoes = new clFuncoes();
            ceFuncoes.mLendoAprimeira();
            if (XDEvolution.Properties.Settings.Default.SimAPrimeiraVez)
            {
                if (ceFuncoes.mGetmeSQL() == "")
                {
                    MessageBox.Show("Não foi detectada nenhuma instalação do SqlServer.\nColoque o cd e execute o aplicativo \"InstaladorSQLSERVER.exe\"\nobs.Caso não deseje utilizar o banco de dados Sql Server entre em contato com a SoftWar", "XDEvolution", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ceFuncoes.mResetaAprimeira();
                }

                else if (ceFuncoes.mGetmeSQL().IndexOf("XDBD") >= 0)
                {
                    ceFuncoes.mLerAConexao(5);
                    ceFuncoes.mLerAConexao();
                    XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
                    SqlConnection LCN = new SqlConnection();
                    SqlCommand LCom = new SqlCommand();
                    string LStrSql = "";
                    LCN.ConnectionString = ceFuncoes.mLerConexMaster();
                    try
                    {
                        LCN.Open();
                        LCom.Connection = LCN;
                        LStrSql = ceFuncoes.mCriaOBanco();
                        LCom.CommandText = LStrSql;
                        LCom.ExecuteNonQuery();
                        LCN.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("XDEvolution2.0 não conseguiu acessar o banco de dados. Entre em contato com a SoftWar que desenvolve o produto.", "XDEvolution", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LCN.Close();
                    }

                }
                else 
                {
                    MessageBox.Show("Foi detectada uma instalação do SqlServer.\nobs.Caso não deseje utilizar o banco de dados Sql Server entre em contato com a SoftWar", "XDEvolution", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                }
            }
            XDEvolution.Properties.Settings.Default.Salvar = true;
            ceFuncoes.mLerAConexao();
            XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
            XDE xde = new XDE();
            xde.Run(args);

           /*
            foreach (string g in args)
            {
                MessageBox.Show(g);
            }
            try
            {
                using (RegistryKey sqlServerKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server"))
                {
                    foreach (string subKeyName in sqlServerKey.GetSubKeyNames())
                    {
                        if (subKeyName.StartsWith("MSSQL."))
                        {
                            using (RegistryKey instanceKey = sqlServerKey.OpenSubKey(subKeyName))
                            {
                                string instanceName = instanceKey.GetValue("").ToString();

                                if (instanceName == "MSSQLSERVER")//say
                                {
                                    string path = instanceKey.OpenSubKey(@"Setup").GetValue("SQLBinRoot").ToString();
                                    path = Path.Combine(path, "sqlserver.exe");
                                    MessageBox.Show(path);
                                }
                            }
                        }
                    }
                }
                
                
                MessageBox.Show(ceFuncoes.mGetConnectionObject().ToString());
                MessageBox.Show(ceFuncoes.mGetmeSQL());
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                if (ceFuncoes.mLerAberto())
                {

                    Application.Run(new frmLogin(null));
                }
                else
                { MessageBox.Show("Aplicativo já está aberto verifique na bandeja do sistema!!!"); Application.ExitThread(); }
            }

            catch (Exception e) { MessageBox.Show(e.ToString()); }


            //   Application.EnableVisualStyles();
            //  Application.SetCompatibleTextRenderingDefault(false);
            */
        }
        class XDE : WindowsFormsApplicationBase
        {
            public XDE()
            {
                // Make this a single-instance application
                this.IsSingleInstance = true;
                this.EnableVisualStyles = true;
                // There are some other things available in the VB application model, for
                // instance the shutdown style:
                this.ShutdownStyle = Microsoft.VisualBasic.ApplicationServices.ShutdownMode.AfterMainFormCloses;
                // Add StartupNextInstance handler
                this.StartupNextInstance += new StartupNextInstanceEventHandler(this.SIApp_StartupNextInstance);
            }

            /// <summary>
            /// We are responsible for creating the application's main form in this override.
            /// </summary>
            protected override void OnCreateMainForm()
            {
                // Create an instance of the main form and set it in the application; 
                // but don't try to run it.
                this.MainForm = new frmLogin(null);

                // We want to pass along the command-line arguments to this first instance

                // Allocate room in our string array
                ((frmLogin)this.MainForm).Args = new string[this.CommandLineArgs.Count];

                // And copy the arguments over to our form
                this.CommandLineArgs.CopyTo(((frmLogin)this.MainForm).Args, 0);
            }

            /// <summary>
            /// This is called for additional instances. The application model will call this 
            /// function, and terminate the additional instance when this returns.
            /// </summary>
            /// <param name="eventArgs"></param>
            protected void SIApp_StartupNextInstance(object sender,
                StartupNextInstanceEventArgs eventArgs)
            {

                // Copy the arguments to a string array
                string[] args = new string[eventArgs.CommandLine.Count];
                eventArgs.CommandLine.CopyTo(args, 0);
                // Create an argument array for the Invoke method
                object[] parameters = new object[2];
                parameters[0] = this.MainForm;
                parameters[1] = args;

                // Need to use invoke to b/c this is being called from another thread.
                this.MainForm.Invoke(new frmLogin.ProcessParametersDelegate(((frmLogin)
                    this.MainForm).ProcessParameters),
                    parameters);
            }
        }

    }
}

