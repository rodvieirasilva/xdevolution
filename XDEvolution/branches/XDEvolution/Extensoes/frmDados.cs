using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using XDEvolution.Classes;
using XDEvolution.Properties;
using System.Data.SqlClient;
using XDEvolution.Dados;



namespace XDEvolution.Extensoes
{
    public partial class frmDados : Form
    {
        clFuncoes ceFuncoes;
        public string Query;
        public frmDados(string query, string codigo)
        {
            InitializeComponent();
            Query = query;
            Codigo = codigo;
        }

        private void frmDados_Load(object sender, EventArgs e)
        {
            ceFuncoes = new clFuncoes();
            if (Query == "DVD") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlDVD, "dvd_Id", Codigo); }
            else if (Query == "CAT") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlCAT, "cat_Id", Codigo); }
            else if (Query == "GEN") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlGEN, "gen_Id", Codigo); }
            else if (Query == "ITE") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlLOC, "loc_Id", Codigo); }
            else if (Query == "CLI") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlCLI, "cli_Id", Codigo); }
            else if (Query == "LIS") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlLIS, "lis_Id", Codigo); }
            else if (Query == "DEP") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlDEP, "dep_Id", Codigo); }
            else if (Query == "USR") { rtbDados.BringToFront(); this.Size = new Size(292, 223); rtbDados.Dock = DockStyle.Fill; btnRodar.Visible = false; btnRodar.Enabled = false; label1.Visible = false; label1.Enabled = false; lblLinhas.Visible = false; lblLinhas.Enabled = false; dgvResultado.Enabled = false; dgvResultado.Visible = false; rtbDados.Text = ceFuncoes.RetornaDadosTot(Settings.Default.sqlUSR, "usr_Id", Codigo); }
            else if (Query == "CasoSecreto") { this.Size = new Size(555, 425); rtbDados.Dock = DockStyle.None; rtbDados.Size = new Size(547, 131); btnRodar.Visible = true; btnRodar.Enabled = true; label1.Visible = true; label1.Enabled = true; lblLinhas.Visible = true; lblLinhas.Enabled = true; dgvResultado.Enabled = true; dgvResultado.Visible = true; }
            else { this.Close(); }
        }

        public string Codigo;

        private void btnRodar_Click(object sender, EventArgs e)
        {
            try
            {
              //  DataSet DS = new DataSet();
                //ds.CreateDataReader
                SqlDataReader dReader;// = ds.CreateDataReader(,);
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = rtbDados.Text;
                conn.Open();
                dReader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dReader);
                dgvResultado.DataSource = dt;
                lblLinhas.Text = dReader.RecordsAffected.ToString();
                dReader.Close();
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString());}
        }
    }
}
