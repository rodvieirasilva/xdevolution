using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms; using XDEvolution.Sistema;using XDEvolution.Extensoes;
using XDEvolution.Classes;

namespace XDEvolution.Locacao
{
    public partial class frmReserva : Form
    {
        public int vIDDVD;

        public frmReserva(frmMenu frmMenu)
        {
            InitializeComponent();
            frmPai = frmMenu;
        }
        private void frmReserva_Load(object sender, EventArgs e)
        {

            this.listaEsperaTableAdapter.Listar(this.dataSet_Dados_Do_Banco_All.ListaEspera, vIDDVD);
            clFuncoes funcoes = new clFuncoes();
            cli_NomeTextBox.AutoCompleteCustomSource=funcoes.mRetornaDadosComplete("cli_Nome","Cliente");
            funcoes.mDesativaBtns(this);
            funcoes.TrataData(listaEsperaDataGridView);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int vIDCliente=0;
                if(radNome.Checked)
                {
                vIDCliente = (int)clienteTableAdapter.RetornaID(cli_NomeTextBox.Text);
                }
                if (radApelido.Checked)
                {
                vIDCliente = (int)clienteTableAdapter.RetornaID2(cli_NomeTextBox.Text);
                }
                    //MessageBox.Show("" + (int)clienteTableAdapter.RetornaID(cli_NomeTextBox.Text));
                    this.listaEsperaTableAdapter.Salvar(vIDCliente, vIDDVD, dateTimePicker1.Value);
                    this.listaEsperaTableAdapter.Listar(dataSet_Dados_Do_Banco_All.ListaEspera, vIDDVD);
            }
            catch (Exception ex)
            {
                throw ex;
               // MessageBox.Show("Não foi possível Adicionar este Cliente à Lista\n"+
                //"Certifique-se de que seu Nome ou Apelido foi digitado Corretamente",
                //"Cliente não encontrado",
                  //  MessageBoxButtons.OK,MessageBoxIcon.Error); 
            }
        }

        private void fillToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.clienteTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Cliente);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void radApelido_CheckedChanged(object sender, EventArgs e)
        {
            clFuncoes funcoes = new clFuncoes();
            cli_NomeTextBox.AutoCompleteCustomSource = funcoes.mRetornaDadosComplete("cli_Apelido", "Cliente");
        }

        private void radNome_CheckedChanged(object sender, EventArgs e)
        {
            clFuncoes funcoes = new clFuncoes();
            cli_NomeTextBox.AutoCompleteCustomSource = funcoes.mRetornaDadosComplete("cli_Nome", "Cliente");
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            this.listaEsperaTableAdapter.Excluir((int)listaEsperaDataGridView.CurrentRow.Cells["cli_Id"].Value,
                vIDDVD);
            this.listaEsperaTableAdapter.Listar(dataSet_Dados_Do_Banco_All.ListaEspera, vIDDVD);
        }

        public frmMenu frmPai { get; set; }

        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("CLI",listaEsperaDataGridView.CurrentRow.Cells["cli_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DVD", listaEsperaDataGridView.CurrentRow.Cells["dvd_Id"].Value.ToString());
            frmDados.ShowDialog();
        }


    }
}
