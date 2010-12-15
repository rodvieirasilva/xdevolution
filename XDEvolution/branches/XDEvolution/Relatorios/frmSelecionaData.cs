using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace XDEvolution.Relatorios
{
    public partial class frmSelecionaData : Form
    {
        public frmSelecionaData()
        {
            InitializeComponent();
            cli_Nome = String.Empty;
            this.dvd_Id =0;
        }
        string cli_Nome;
        int dvd_Id;
        public frmSelecionaData(string cli_ID)
        {
            InitializeComponent();
            this.cli_Nome = cli_ID;
            this.dvd_Id = 0;
        }
        public frmSelecionaData(int dvd_Codigo)
        {
            InitializeComponent();
            cli_Nome = String.Empty;
            this.dvd_Id = dvd_Codigo;
        }
        private void chbTodasDatas_CheckedChanged(object sender, EventArgs e)
        {
            if (chbTodasDatas.Checked)
            {
                dtpInicio.Enabled = false;
                dtpTermino.Enabled = false;
            }
            else
            {
                dtpInicio.Enabled = true;
                dtpTermino.Enabled = true;
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (chbTodasDatas.Checked)
            {
                try
                {
                    frmHistoricoLocacoes frmLocacoesAntigas = new frmHistoricoLocacoes();
                    if (cli_Nome == String.Empty && dvd_Id == 0)
                    {
                        frmLocacoesAntigas.itemLocacaoTableAdapter1.Fill(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1.ItemLocacao);

                    }
                    else if (dvd_Id != 0)
                    {
                        frmLocacoesAntigas.itemLocacaoTableAdapter1.FillPorFilme(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1.ItemLocacao, dvd_Id);
                    }
                    else
                    {
                        frmLocacoesAntigas.itemLocacaoTableAdapter1.FillPorCliente(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1.ItemLocacao, cli_Nome);
                    }

                    frmLocacoesAntigas.crLocacoes.SetDataSource(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1);
                    frmLocacoesAntigas.ShowDialog();
                }
                catch { }
            }
            else
            {
                try
                {
                    frmHistoricoLocacoes frmLocacoesAntigas = new frmHistoricoLocacoes();
                    if (cli_Nome == String.Empty && dvd_Id == 0)
                    {
                        
                        frmLocacoesAntigas.itemLocacaoTableAdapter1.ListaPorData(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1.ItemLocacao, dtpInicio.Value, dtpTermino.Value);
                        
                    }
                    else if (dvd_Id != 0)
                    {
                        frmLocacoesAntigas.itemLocacaoTableAdapter1.ListarPorFilme(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1.ItemLocacao, dtpInicio.Value, dtpTermino.Value, dvd_Id);
                    }
                    else {
                        frmLocacoesAntigas.itemLocacaoTableAdapter1.ListarPorCli(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1.ItemLocacao, dtpInicio.Value, dtpTermino.Value,cli_Nome);
                    }

                    frmLocacoesAntigas.crLocacoes.SetDataSource(frmLocacoesAntigas.dataSet_Dados_Do_Banco_All1);
                    frmLocacoesAntigas.ShowDialog();
                }
                catch { }
            }
        }

        private void frmSelecionaData_Load(object sender, EventArgs e)
        {

        }
    }
}
