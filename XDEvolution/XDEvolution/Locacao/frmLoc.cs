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
using System.Xml;
using XDEvolution.Cliente;
using XDEvolution.DVD.Filme;
using XDEvolution.Relatorios;

namespace XDEvolution.Locacao
{
    public partial class frmLoc : Form
    {
              
        public frmLoc(frmMenu frmMenu)
        {
           // try
            {
                InitializeComponent();
                frmPai = frmMenu;
                
            }
          //  catch{}
            
        }
    
        public void mLerAsConfs() {
          //  try

            {
                XDEvolution.Properties.Settings.Default.LoadFrmLoc = true;
                clienteDataGridView.Columns["cli_Apelido"].Visible = apelidoToolStripMenuItem.Checked = XDEvolution.Properties.Settings.Default.tloccliApelido;
                clienteDataGridView.Columns["cli_Apelido"].DisplayIndex=XDEvolution.Properties.Settings.Default.tloccliApelidoI;
  
                clienteDataGridView.Columns["cli_Rg"].DisplayIndex= XDEvolution.Properties.Settings.Default.tloccliRgI;
                clienteDataGridView.Columns["cli_Rg"].Visible = XDEvolution.Properties.Settings.Default.tloccliRg;
                tsmcliBairro.Checked = clienteDataGridView.Columns["cli_Bairro"].Visible =
                XDEvolution.Properties.Settings.Default.t0cliBairro0;
                tsmcliCidade.Checked = clienteDataGridView.Columns["cli_Cidade"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliCidade0;
                    tsmcliCPF.Checked = clienteDataGridView.Columns["cli_CPF"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliCPF0;
                    tsmcliDtCadastro.Checked = clienteDataGridView.Columns["cli_DtCadastro"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliDtCadastro0;
                    tsmcliDtNascimento.Checked = clienteDataGridView.Columns["cli_DtNascimento"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliDtNascimento0;
                    tsmcliEmail.Checked = clienteDataGridView.Columns["cli_Email"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliEmail0;
                    tsmcliFone.Checked = clienteDataGridView.Columns["cli_Fone"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliFone0;
                    tsmcliFone2.Checked = clienteDataGridView.Columns["cli_Fone2"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliFone20;
                    tsmcliId.Checked = clienteDataGridView.Columns["cli_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliId0;
                    tsmcliLogradouro.Checked = clienteDataGridView.Columns["cli_Logradouro"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliLogradouro0;
                    tsmcliQtAlugados.Checked = clienteDataGridView.Columns["cli_QtAlugados"].Visible =
                    XDEvolution.Properties.Settings.Default.t0cliQtAlugados0;
                    tsmdvdNomeOr.Checked= dVDDataGridView.Columns["dvd_NomeOr"].Visible = XDEvolution.Properties.Settings.Default.t0dvdNomeOr0;
                    tsmdvdStatus.Checked = dVDDataGridView.Columns["dvd_Status"].Visible = XDEvolution.Properties.Settings.Default.t0dvdStatus0;

                    tsmdvdNomePt.Checked = dVDDataGridView.Columns["dvd_NomePt"].Visible = XDEvolution.Properties.Settings.Default.t0dvdNomePt0;
                    tsmdvdAnoLancamento.Checked = dVDDataGridView.Columns["dvd_AnoLancamento"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0;
                    tsmdvdCatId.Checked = dVDDataGridView.Columns["cat_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdCatId0;
                    tsmdvdCensura.Checked = XDEvolution.Properties.Settings.Default.t0dvdCensura0;
                   
                 
                    tsmdvdCodigo.Checked = dVDDataGridView.Columns["dvd_Codigo0"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdCodigo0;
                    tsmdvdDiretor.Checked = dVDDataGridView.Columns["dvd_Diretor"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdDiretor0;
                    tsmdvdDtCadastro.Checked = dVDDataGridView.Columns["dvd_DtCadastro"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0;
                    tsmdvdDuracao.Checked = dVDDataGridView.Columns["dvd_Duracao"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdDuracao0;
                    tsmdvdEstrelas.Checked = dVDDataGridView.Columns["dvd_Estrelas"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdEstrelas0;
                    tsmdvdGenId.Checked = dVDDataGridView.Columns["gen_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdGenId0;
                    tsmdvdId.Checked = dVDDataGridView.Columns["dvd_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.t0dvdId0;

                    itemLocacaoDataGridView.Columns["dvd_Codigo"].Visible =
                    tsmlocdvdCodigo.Checked= XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01;
                    itemLocacaoDataGridView.Columns["DVD"].Visible =
                    tsmlocDVDNome.Checked=XDEvolution.Properties.Settings.Default.t0locDVD01;
                    itemLocacaoDataGridView.Columns["ite_Valor"].Visible =
                    tsmlociteValor.Checked = XDEvolution.Properties.Settings.Default.t0locite_Valor01;
                    itemLocacaoDataGridView.Columns["loc_Id"].Visible =
                    tsmlocId.Checked=XDEvolution.Properties.Settings.Default.t0locId01;
                    itemLocacaoDataGridView.Columns["DtDevolucao"].Visible =
                    tsmlocDtDevolucao.Checked=XDEvolution.Properties.Settings.Default.t0locDtDevolucao01;
                    tsmdvdStatus.Checked = dVDDataGridView.Columns["dvd_Status"].Visible =
    tsmdvdStatus.Checked = XDEvolution.Properties.Settings.Default.t0dvdStatus0;

                    dVDDataGridView.Columns["dvd_NomePt"].DisplayIndex = XDEvolution.Properties.Settings.Default.t0dvdNomePt0I;
                    dVDDataGridView.Columns["prazo"].DisplayIndex = XDEvolution.Properties.Settings.Default.t0dvdPrazoI;
                    dVDDataGridView.Columns["dvd_NomeOr"].DisplayIndex = XDEvolution.Properties.Settings.Default.t0dvdNomeOr0I;
                    dVDDataGridView.Columns["gen_Id"].DisplayIndex =
                           XDEvolution.Properties.Settings.Default.t0dvdGenId0I;
                    dVDDataGridView.Columns["dvd_Status"].DisplayIndex =
                  XDEvolution.Properties.Settings.Default.t0dvdStatus0I; 					
					clienteDataGridView.Columns["cli_Bairro"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliBairro0I;					
                    clienteDataGridView.Columns["cli_Cidade"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliCidade0I;					
                    clienteDataGridView.Columns["cli_CPF"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliCPF0I;					
                    clienteDataGridView.Columns["cli_DtCadastro"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliDtCadastro0I;					
                    clienteDataGridView.Columns["cli_DtNascimento"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliDtNascimento0I;					
                    clienteDataGridView.Columns["cli_Email"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliEmail0I;					
                    clienteDataGridView.Columns["cli_Fone"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliFone0I;					
                    clienteDataGridView.Columns["cli_Fone2"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliFone20I;					
                    clienteDataGridView.Columns["cli_Id"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliId0I;					
                    clienteDataGridView.Columns["cli_Logradouro"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliLogradouro0I;					
                    clienteDataGridView.Columns["cli_QtAlugados"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0cliQtAlugados0I; 
                    dVDDataGridView.Columns["dvd_AnoLancamento"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0I;					
                    dVDDataGridView.Columns["cat_Id"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdCatId0I;
                    dVDDataGridView.Columns["dvd_Codigo0"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdCodigo0I;					
                    dVDDataGridView.Columns["dvd_Diretor"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdDiretor0I;					
                    dVDDataGridView.Columns["dvd_DtCadastro"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0I;					
                   dVDDataGridView.Columns["dvd_Duracao"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdDuracao0I;					
                    dVDDataGridView.Columns["dvd_Estrelas"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdEstrelas0I;					
                   dVDDataGridView.Columns["gen_Id"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdGenId0I;					
                    dVDDataGridView.Columns["dvd_Id"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0dvdId0I;	
                      itemLocacaoDataGridView.Columns["dvd_Codigo"].DisplayIndex =
                   XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01I;				   
                    itemLocacaoDataGridView.Columns["DVD"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0locDVD01I;					
                    itemLocacaoDataGridView.Columns["ite_Valor"].DisplayIndex =
                     XDEvolution.Properties.Settings.Default.t0locite_Valor01I;					 
                   itemLocacaoDataGridView.Columns["loc_Id"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0locId01I;					
				
                           itemLocacaoDataGridView.Columns["DtDevolucao"].DisplayIndex =
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao01I;

                           dVDDataGridView.Columns["dvd_Status"].DisplayIndex =
                               XDEvolution.Properties.Settings.Default.t0dvdStatus0I; 
                
            }
          //  catch{}
        }
        int vCodigoCliente;
        int vCodigoLocacao;
        string vNomeCliente;
        bool bLocacaoFinalizada = false;

        //**********************************************************************************************
        //TODOS OS METODOS AQUI ************************************************************************
        
        private String mCalculaDataDevolucao(string prazo)
        {
            try
            {
                DateTime Data = new DateTime();
                if (prazo == "24 horas")
                {
                    Data = dtpDataLocacao.Value.AddDays(1);
                }
                else if (prazo == "48 horas")
                {
                    Data = dtpDataLocacao.Value.AddDays(2);
                }
                else if (prazo == "72 horas")
                {
                    Data = dtpDataLocacao.Value.AddDays(3);
                }
                else
                {
                    Data = dtpDataLocacao.Value;
                }
                return Data.ToShortDateString();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); return DateTime.Today.ToShortDateString(); }
        }
        private void mPesquisaFilme()
        {
            try
            {    
                if (this.radPesquisaCod.Checked)
                    txtPesquisaFilme.Text = Classes.clFuncoes.mRetornaApenasNumeros(txtPesquisaFilme.Text);
                if (this.txtPesquisaFilme.Text != "")
                {

                    if (this.radPesquisaCod.Checked)
                    {
                        this.dVDTableAdapter.ListarPorCodLivre(this.dataSet_Dados_Do_Banco_All.DVD, Convert.ToInt32(Classes.clFuncoes.mRetornaApenasNumeros(txtPesquisaFilme.Text)));
                      //  dVDDataGridView.DataSource = dVDTableAdapter.GetListarPorCodLivre(Convert.ToInt32(txtPesquisaFilme.Text));
                    }
                    else
                    {
                        
                        this.dVDTableAdapter.ListarPorCaracterLivre(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                       // dVDDataGridView.DataSource = dVDTableAdapter.GetListarPorCaracterLivre(txtPesquisaFilme.Text);
                    }
                }
            }
            catch{}
        }
        private void mClienteLocando()
        {
            //try
            {
                vNomeCliente = Convert.ToString(clienteDataGridView.CurrentRow.Cells["cli_Nome"].Value);
                vCodigoCliente = (int)clienteDataGridView.CurrentRow.Cells["cli_Id"].Value;
                cli_NomeLabel.Text = vNomeCliente;
                if (DateTime.Today.Day == clienteTableAdapter.RetornaDataDeNascimento(vCodigoCliente).Value.Day && DateTime.Today.Month == clienteTableAdapter.RetornaDataDeNascimento(vCodigoCliente).Value.Month)
                { pcbENiver.Visible = true; }
                try
                {
                    this.depCliTableAdapter.ClienteFillDependente(dataSet_Dados_Do_Banco_All.DepCli, vCodigoCliente);

                }
                catch { }
                this.tabLocacao.SelectedTab = TabAddFilmes;
            }
            //catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void mSalvaLocacao()
        {
            try
            {
                if (loc_IdLabel.Text == "")
                {
                    this.locacaoTableAdapter.Salvar//pula linha pq e mto grande
                        (vCodigoCliente,
                        (decimal)nudTotal.Value,
                        "Ativo",
                        dtpDataLocacao.Value,
                        cboPago.Text,
                        Properties.Settings.Default.CurrentUserId, 1);
                    vCodigoLocacao = (int)locacaoTableAdapter.RetornaAUltimaId();
                    loc_IdLabel.Text = vCodigoLocacao.ToString();
                    dtpDataLocacao.Enabled = false;
                }
                else
                {
                    if (chbDependente.Checked)
                    {
                        this.locacaoTableAdapter.Alterar
                            ((decimal)nudTotal.Value,
                            cboPago.Text,
                            Convert.ToInt32(cboDependente.SelectedValue),
                            vCodigoCliente,
                            dtpDataLocacao.Value,
                            vCodigoLocacao);
                    }
                    else
                    {
                        this.locacaoTableAdapter.Alterar
                            ((decimal)nudTotal.Value,
                            cboPago.Text,
                            1,
                            vCodigoCliente,
                            dtpDataLocacao.Value,
                            vCodigoLocacao);
                    }
                }
            }
            catch{}
        }
        private void mSalvaItem()
        {
	    if (this.itemLocacaoTableAdapter.ChecaReincidente
                (vCodigoCliente,
                dVDDataGridView.CurrentRow.Cells["dvd_NomePt"].Value.ToString()) > 0 
                && MessageBox.Show
                ("Este Filme já foi alugado p/ esse Cliente!\nDeseja Alugá-lo mesmo assim?",
                "Filme Reincidente", 
                MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.Cancel)               
                return;

            else if (this.listaEsperaTableAdapter.ChecaReservas
                (dataSet_Dados_Do_Banco_All.ListaEspera,
                (int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value,
                vCodigoCliente) > 0 
                && MessageBox.Show
                ("Este Filme foi Reservado por outro Cliente!\nDeseja Alugá-lo mesmo assim?",
                "Filme Reservado", 
                MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.Cancel)               
                return;

            else
                try
                {
                    nudTotal.Value = nudTotal.Value + (decimal)dVDDataGridView.CurrentRow.Cells["Preco"].Value;
                    mSalvaLocacao();
                    this.itemLocacaoTableAdapter.Salvar //parametros salvar
                        (Convert.ToInt32(vCodigoLocacao),
                        (int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value,
                         (decimal)dVDDataGridView.CurrentRow.Cells["Preco"].Value,
                         Convert.ToDateTime(mCalculaDataDevolucao(dVDDataGridView.CurrentRow.Cells["Prazo"].Value.ToString()))); //fim
                    this.dVDTableAdapter.StatusAlugado((int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value);
                    this.clienteTableAdapter.AtualizaNLocacoes(vCodigoCliente); //adiciona + 1 a cli_NLocacoes
                    this.itemLocacaoTableAdapter.ListarItens //lista os itens dahhhh
                        (dataSet_Dados_Do_Banco_All.ItemLocacao,
                         Convert.ToInt32(loc_IdLabel.Text));
                    try
                    {
                        listaEsperaTableAdapter.Excluir(vCodigoCliente,
                            (int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value);
                    }
                    catch { }
                    this.tableAdapterManager.UpdateAll(dataSet_Dados_Do_Banco_All);
                    this.dVDTableAdapter.ListarPorCaracterLivre(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                }
                catch{}
        }
        private void mGeraNota()
        {
            try
            {
                if(chbNotinha.Checked)
                {
                frmHistoricoLocacoes frmHistoricoLocacoes = new frmHistoricoLocacoes();
                crNotinha crNotinha = new Relatorios.crNotinha();
                frmHistoricoLocacoes.itemLocacaoTableAdapter1.ListaParaNotinha(frmHistoricoLocacoes.dataSet_Dados_Do_Banco_All1.ItemLocacao, vCodigoLocacao);
                crNotinha.SetDataSource(frmHistoricoLocacoes.dataSet_Dados_Do_Banco_All1);
                frmHistoricoLocacoes.crvVisualizador.ReportSource = crNotinha;
                frmHistoricoLocacoes.ShowDialog();
                }
            }
            
            
            catch { }
        }
        // FIM DOS METODOS *****************************************************************************
        //**********************************************************************************************

        private void frmLoc_Load(object sender, EventArgs e)
        {
            try { mLerAsConfs(); }
            catch { }
            //try
            {
                lblAtendente.Text = XDEvolution.Properties.Settings.Default.CurrentUserLogin;
                cboPago.SelectedIndex = 1;
                XDEvolution.Properties.Settings.Default.LoadFrmLoc = false;
                Classes.clFuncoes ceFuncoes = new Classes.clFuncoes();
                ceFuncoes.mDesativaBtns(this);
                ceFuncoes.mDesativaBtns(this.tabLocacao);
                ceFuncoes.TrataData(dVDDataGridView);
                ceFuncoes.TrataData(clienteDataGridView);
                ceFuncoes.TrataData(itemLocacaoDataGridView);
            }
          //  catch { }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txtPesquisaFilme.TextLength > 1 && chbPesquisaAuto.Checked)
                {
                    mPesquisaFilme();
                }
            }
            catch{}
            
        }

        private void txtPesquisaCliente_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txtPesquisaCliente.TextLength > 1 && chbPesquisaAuto.Checked)
                {
                    this.clienteTableAdapter.ListarPorNome(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
                }
            }
            catch{}
        }

        private void dVDDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                mSalvaItem();
            }
            catch{}
        }

        private void clienteDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                mClienteLocando();
            }
            catch{}
        }


        private void tsmlocId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmLoc == false)
                {
                    itemLocacaoDataGridView.Columns["dvd_Codigo"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01 = tsmlocdvdCodigo.Checked;
                    itemLocacaoDataGridView.Columns["DVD"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locDVD01 = tsmlocDVDNome.Checked;
                    itemLocacaoDataGridView.Columns["ite_Valor"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locite_Valor01 = tsmlociteValor.Checked;
                    //itemLocacaoDataGridView.Columns["ite_Id"].Visible =
                    //XDEvolution.Properties.Settings.Default.t0locite_Id = tsmlociteId.Checked;
                    itemLocacaoDataGridView.Columns["loc_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locId01 = tsmlocId.Checked;
                    //itemLocacaoDataGridView.Columns["dvd_Id0"].Visible =
                    //XDEvolution.Properties.Settings.Default.t0locdvd_Id = tsmlocdvdId.Checked;
                    itemLocacaoDataGridView.Columns["DtDevolucao"].Visible =
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao01 = tsmlocDtDevolucao.Checked;
                }
            }

            catch{}
        }

        private void tsmdvdCodigo_CheckedChanged(object sender, EventArgs e)
        {
           // try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmLoc == false)
                {
                    XDEvolution.Properties.Settings.Default.t0dvdGenDescricao0 =
                        dVDDataGridView.Columns["gen_Id"].Visible = tsmdvdGenId.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0
                        = dVDDataGridView.Columns["dvd_AnoLancamento"].Visible = tsmdvdAnoLancamento.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdCatId0
                        = dVDDataGridView.Columns["cat_Id"].Visible = tsmdvdCatId.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdCensura0 =
                        dVDDataGridView.Columns["dvd_Censura"].Visible = tsmdvdCensura.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdPreco =
                    XDEvolution.Properties.Settings.Default.t0dvdCodigo0
                        = dVDDataGridView.Columns["dvd_Codigo0"].Visible = tsmdvdCodigo.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdDiretor0
                        = dVDDataGridView.Columns["dvd_Diretor"].Visible = tsmdvdDiretor.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0
                        = dVDDataGridView.Columns["dvd_DtCadastro"].Visible = tsmdvdDtCadastro.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdDuracao0
                        = dVDDataGridView.Columns["dvd_Duracao"].Visible = tsmdvdDuracao.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdEstrelas0
                         = dVDDataGridView.Columns["dvd_Estrelas"].Visible = tsmdvdEstrelas.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdGenId0
                        = dVDDataGridView.Columns["gen_Id"].Visible = tsmdvdGenId.Checked;
                    XDEvolution.Properties.Settings.Default.t0dvdId0
                        = dVDDataGridView.Columns["dvd_Id"].Visible = tsmdvdId.Checked;

                    XDEvolution.Properties.Settings.Default.t0dvdNomeOr0
                        = dVDDataGridView.Columns["dvd_NomeOr"].Visible = tsmdvdNomeOr.Checked;

                    XDEvolution.Properties.Settings.Default.t0dvdNomePt0
                        = dVDDataGridView.Columns["dvd_NomePt"].Visible = tsmdvdNomePt.Checked;
                    
                    XDEvolution.Properties.Settings.Default.t0dvdStatus0
                     = dVDDataGridView.Columns["dvd_Status"].Visible =
                 tsmdvdStatus.Checked;

                
                }
            }
         //  catch{}
        }

        private void tsmcliId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmLoc ==false)
                {

                    XDEvolution.Properties.Settings.Default.tloccliApelido = clienteDataGridView.Columns["cli_Apelido"].Visible = apelidoToolStripMenuItem.Checked;
                    XDEvolution.Properties.Settings.Default.tloccliRg = clienteDataGridView.Columns["cli_Rg"].Visible=tsmcliRG.Checked ;
                    XDEvolution.Properties.Settings.Default.t0cliBairro0 =
                    clienteDataGridView.Columns["cli_Id"].Visible = tsmcliId.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliBairro0 =
                    clienteDataGridView.Columns["cli_Bairro"].Visible = tsmcliBairro.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliCidade0 =
                    clienteDataGridView.Columns["cli_Cidade"].Visible = tsmcliCidade.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliCPF0 =
                    clienteDataGridView.Columns["cli_CPF"].Visible = tsmcliCPF.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliDtCadastro0 =
                    clienteDataGridView.Columns["cli_DtCadastro"].Visible = tsmcliDtCadastro.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliDtNascimento0 =
                     clienteDataGridView.Columns["cli_DtNascimento"].Visible = tsmcliDtNascimento.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliEmail0 =
                    clienteDataGridView.Columns["cli_Email"].Visible = tsmcliEmail.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliFone0 =
                    clienteDataGridView.Columns["cli_Fone"].Visible = tsmcliFone.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliFone20 =
                    clienteDataGridView.Columns["cli_Fone2"].Visible = tsmcliFone2.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliId0 =
                    clienteDataGridView.Columns["cli_Id"].Visible = tsmcliId.Checked =
                    XDEvolution.Properties.Settings.Default.t0cliLogradouro0 =
                    clienteDataGridView.Columns["cli_Logradouro"].Visible = tsmcliLogradouro.Checked;
                    //XDEvolution.Properties.Settings.Default.tcliNome =
                    //clienteDataGridView.Columns["cli_Nome"].Visible = tsmcliNome.Checked;
                    XDEvolution.Properties.Settings.Default.t0cliQtAlugados0 =
                    clienteDataGridView.Columns["cli_QtAlugados"].Visible = tsmcliQtAlugados.Checked;
                }
            }
            catch{}
        }

        private void btnAddLocador_Click(object sender, EventArgs e)
        {
            try
            {
                mClienteLocando();
            }
            catch{}
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                mSalvaItem();
            }
            catch{}
        }

        private void clienteDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.LoadFrmLoc == false)
            {
                XDEvolution.Properties.Settings.Default.tloccliApelidoI = clienteDataGridView.Columns["cli_Apelido"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tloccliRgI=clienteDataGridView.Columns["cli_Rg"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdNomePt0I =
                dVDDataGridView.Columns["dvd_NomePt"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdPrazoI =
               dVDDataGridView.Columns["prazo"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdNomeOr0I =
               dVDDataGridView.Columns["dvd_NomeOr"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdGenId0I =
                dVDDataGridView.Columns["gen_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdStatus0I =
             dVDDataGridView.Columns["dvd_Status"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliBairro0I =
                  clienteDataGridView.Columns["cli_Bairro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliCidade0I =
                clienteDataGridView.Columns["cli_Cidade"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliCPF0I =
                clienteDataGridView.Columns["cli_CPF"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliDtCadastro0I =
                clienteDataGridView.Columns["cli_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliDtNascimento0I =
                clienteDataGridView.Columns["cli_DtNascimento"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliEmail0I =
                clienteDataGridView.Columns["cli_Email"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliFone0I =
                clienteDataGridView.Columns["cli_Fone"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliFone20I =
                clienteDataGridView.Columns["cli_Fone2"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliId0I =
                clienteDataGridView.Columns["cli_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliLogradouro0I =
                clienteDataGridView.Columns["cli_Logradouro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0cliQtAlugados0I =
                clienteDataGridView.Columns["cli_QtAlugados"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0I =
                dVDDataGridView.Columns["dvd_AnoLancamento"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdCatId0I =
                dVDDataGridView.Columns["cat_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdCodigo0I =
                dVDDataGridView.Columns["dvd_Codigo0"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdDiretor0I =
                dVDDataGridView.Columns["dvd_Diretor"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0I =
                dVDDataGridView.Columns["dvd_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdDuracao0I =
                dVDDataGridView.Columns["dvd_Duracao"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdEstrelas0I =
               dVDDataGridView.Columns["dvd_Estrelas"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdGenId0I =
                dVDDataGridView.Columns["gen_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0dvdId0I =
               dVDDataGridView.Columns["dvd_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01I =
                itemLocacaoDataGridView.Columns["dvd_Codigo"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0locDVD01I =
                   itemLocacaoDataGridView.Columns["DVD"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0locite_Valor01I =
                itemLocacaoDataGridView.Columns["ite_Valor"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.t0locId01I =
               itemLocacaoDataGridView.Columns["loc_Id"].DisplayIndex;

                XDEvolution.Properties.Settings.Default.t0dvdStatus0I =
       dVDDataGridView.Columns["dvd_Status"].DisplayIndex;

                XDEvolution.Properties.Settings.Default.t0locDtDevolucao01I =
                itemLocacaoDataGridView.Columns["DtDevolucao"].DisplayIndex;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           try{
            bLocacaoFinalizada = true;
            if (itemLocacaoDataGridView.RowCount==0)
            { locacaoTableAdapter.Excluir(vCodigoLocacao); }
          
            else
            {
                try
                {
                    mSalvaLocacao();
                    MessageBox.Show("Locação Salva com Sucesso", "Locando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mGeraNota();
                }
                catch { }
            }
           }
           catch { }
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                this.itemLocacaoTableAdapter.ExcluirPorLocID(vCodigoLocacao);
                //this.dVDTableAdapter.CancelaLocacao(vCodigoLocacao);
                this.dVDTableAdapter.CancelaItem((int)itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id0"].Value);
                this.locacaoTableAdapter.Excluir(vCodigoLocacao);
            }
            catch { return; }
            bLocacaoFinalizada = true;
            this.Close();
        }

        private void btnDelItem_Click(object sender, EventArgs e)
        {
            try
            {
                nudTotal.Value = nudTotal.Value - (decimal)itemLocacaoDataGridView.CurrentRow.Cells["ite_Valor"].Value;
                this.itemLocacaoTableAdapter.Excluir((int)itemLocacaoDataGridView.CurrentRow.Cells["ite_Id"].Value);
                this.dVDTableAdapter.CancelaItem((int)itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id0"].Value);
                this.itemLocacaoTableAdapter.ListarItens //lista os itens dahhhh
                        (dataSet_Dados_Do_Banco_All.ItemLocacao,
                         vCodigoLocacao);
            }
            catch { }
        }

        private void frmLoc_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (itemLocacaoDataGridView.RowCount > 0)
            {
                if (bLocacaoFinalizada == true) { }
                else
                {
                    if (MessageBox.Show("Esta Locação ainda não foi Salva\nDeseja Salvá-la", this.Text, MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        mSalvaLocacao();
                    }
                    else
                    {
                        try
                        {
                            this.itemLocacaoTableAdapter.Excluir((int)itemLocacaoDataGridView.CurrentRow.Cells["ite_Id"].Value);
                            //this.dVDTableAdapter.CancelaLocacao(vCodigoLocacao);
                            this.dVDTableAdapter.CancelaItem((int)itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id0"].Value);
                            this.locacaoTableAdapter.Excluir(vCodigoLocacao);
                        }
                        catch { }
                    }
                }
            }
            else { locacaoTableAdapter.Excluir(vCodigoLocacao); }
            //frmPai.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
        }

        public frmMenu frmPai { get; set; }

        private void chbDependente_CheckedChanged(object sender, EventArgs e)
        {
            if (cli_NomeLabel.Text == "")
            {
                ttpDicas.SetToolTip(chbDependente, "Selecione um cliente primeiro!!!");
                cboDependente.Visible = false;
                btnEscolheDep.Visible = false;
            }
            else
            {
                if (chbDependente.Checked)
                {
                    cboDependente.Visible = true;
                    btnEscolheDep.Visible = true;
                }
                else
                {
                    cboDependente.Visible = false;
                    btnEscolheDep.Visible = false;
                }
            }
        }
        private void btnCadCli_Click(object sender, EventArgs e)
        {
            frmCadCliente frmCliente = new frmCadCliente(this);
            frmCliente.lblStatus.Text = "Incluindo...";
            frmCliente.ShowDialog();
        }

        private void btnEscolheDep_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadDependentes Dep = new frmCadDependentes(this.frmPai,0);
                    Dep.AtCodigoCliente = vCodigoCliente;
                    Dep.ShowDialog();
                    this.depCliTableAdapter.ClienteFillDependente(dataSet_Dados_Do_Banco_All.DepCli, vCodigoCliente);
            }
            catch{}
        }

        private void btnCadFilme_Click(object sender, EventArgs e)
        {
            frmCadFilme frmFilme = new frmCadFilme(this.frmPai);
            frmFilme.lblStatus.Text = "Incluindo...";
            frmFilme.ShowDialog();
        }

        private void rgToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cboDependente_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                
                Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DependenteTableAdapter taD = new Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DependenteTableAdapter();
                if (DateTime.Today.Day == taD.RetornaDataNascimento(Convert.ToInt32(cboDependente.SelectedValue)).Value.Day && DateTime.Today.Month == taD.RetornaDataNascimento(Convert.ToInt32(cboDependente.SelectedValue)).Value.Month)
                { pcbNiverDep.Visible = true; }
            }
            catch { }
            
        }

        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("CLI",clienteDataGridView.CurrentRow.Cells["cli_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void verDadosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("ITE", itemLocacaoDataGridView.CurrentRow.Cells["ite_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void verDadosFilmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DVD", itemLocacaoDataGridView.CurrentRow.Cells["dvd_Id0"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void verDadosToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DVD", dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void chbNotinha_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void mostrarLocaçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSelecionaData frmData = new frmSelecionaData(clienteDataGridView.CurrentRow.Cells["cli_Nome"].Value.ToString());
            frmData.ShowDialog();
        }

        private void mostrarLocaçõesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmSelecionaData frmData = new frmSelecionaData((int)dVDDataGridView.CurrentRow.Cells["dvd_Codigo"].Value);
            frmData.ShowDialog();
        }

        private void txtPesquisaFilme_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                try
                {
                    mPesquisaFilme();
                }
                catch {}
            }
        }

        private void txtPesquisaCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                try
                {
                    this.clienteTableAdapter.ListarPorNome(dataSet_Dados_Do_Banco_All.Cliente,txtPesquisaCliente.Text);
                }
                catch { }
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                this.clienteTableAdapter.ListarPorNome(dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            }
            catch { };
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                mPesquisaFilme();
            }
            catch { }
        }
    }
}
