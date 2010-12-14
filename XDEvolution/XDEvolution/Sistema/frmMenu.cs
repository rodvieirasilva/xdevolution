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
using XDEvolution.DVD.Filme;
using XDEvolution;
using XDEvolution.Cliente;
using XDEvolution.Locacao;
using XDEvolution.DVD.Categoria;
using System.Xml;
using XDEvolution.Dados;
using System.Diagnostics;
using Microsoft.VisualBasic.MyServices;
using System.Media;
using XDEvolution.Administracao;
using XDEvolution.Classes;
using CG_Module;
using System.Windows.Input;
using System.Windows.Forms.Integration;
using System.Data.SqlClient;
using XDEvolution.Relatorios;
using System.Threading;

namespace XDEvolution.Sistema
{
    public partial class frmMenu : Form
    {
        public string vsExcessao;
        clFuncoes ceFuncoes = new clFuncoes();

        //METODOS**************************************************************************************
        public void mDesabilitaControles(bool LocacaoDataGridView, bool BtnAlterarCliente, bool BtnAlterarFilme, bool BtnCadCliente, bool BtnCadfilme, bool BtnCliente, bool BtnExcluirCliente, bool BtnExcluirFilme, bool BtnLocacao, bool BtnNovaCategoria, bool BtnNovoGenero, bool TabMenu, bool DVDDataGridView, bool ClienteDataGridView, bool MonthCalendar1, bool TxtPesquisaCliente, bool TxtPesquisaFilme)
        {
            try
            {
                locacaoDataGridView.Enabled = LocacaoDataGridView;
                btnAltCli.Enabled = BtnAlterarCliente;
                btnCliente.Enabled = BtnCadCliente;
                btnFilme.Enabled = BtnCadfilme;
                btnAddCli.Enabled = BtnCliente;
                btnDelCliente.Enabled = BtnExcluirCliente;
                btnLocacao.Enabled = BtnLocacao;
                tabMenu.Enabled = TabMenu;
                dVDDataGridView.Enabled = DVDDataGridView;
                clienteDataGridView.Enabled = ClienteDataGridView;
                monthCalendar1.Enabled = MonthCalendar1;
                txtPesquisaCliente.Enabled = TxtPesquisaCliente;
                txtPesquisaFilme.Enabled = TxtPesquisaFilme;
            }
            catch { }
        }
        public void mIniciarTour(bool Inicia)
        {
            try
            {
                // mDesabilitaControles(true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true);
                //mDesabilitaControles(false,false,false,false,false,false,false,false,false,false,false,false,false,false,false,false,false);
                System.ComponentModel.TypeConverter converter =
                    System.ComponentModel.TypeDescriptor.GetConverter(typeof(Point));
                // bool vbvisible = true;
                Point plocation;
                if (Inicia == false)
                {
                    tabMenu.Location = plocation = new System.Drawing.Point(97, 93);
                    mDesabilitaControles(true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true);
                    timerTour.Enabled = false;
                    return;
                }
                mDesabilitaControles(false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false);
                int iLocation = tabMenu.Location.X;
                if (XDEvolution.Properties.Settings.Default.FoiOForm == true)
                {
                    // tabMenu.Location = new System.Drawing.Point(97, 729);
                    tabMenu.Visible = true;
                    /*if (tabMenu.Location.Y == 93)
                    {
                        tabMenu.Location = plocation = new System.Drawing.Point(97, 93);
                    }*/
                    // iLocation = tabMenu.Location.Y;
                    // iLocation -=1;
                    iLocation = tabMenu.Location.Y;
                    tabMenu.Location = new System.Drawing.Point(97, iLocation -= 6);
                    if (tabMenu.Location.Y < 97)
                    { tabMenu.Location = plocation = new System.Drawing.Point(97, 93); XDEvolution.Properties.Settings.Default.PassosTour = 1; XDEvolution.Properties.Settings.Default.FoiOForm = false; timerTour.Enabled = true; return; }
                }
                // Use the subtraction operator to get a second point.
                // Point point2 = point1 - new Size(190, 190);

                else if (iLocation >= 1017)
                {
                    tabMenu.Visible = false;
                    // plocation = (Point)converter.ConvertFromString("97, 93");
                    tabMenu.Location = new System.Drawing.Point(97, 729);
                    iLocation = 97;
                    XDEvolution.Properties.Settings.Default.FoiOForm = true;
                    //125; 730

                }
                else
                {
                    /*System.ComponentModel.TypeConverter converter =
            System.ComponentModel.TypeDescriptor.GetConverter(typeof(Point));

                    Point point1 = (Point)converter.ConvertFromString("200, 200");

                    // Use the subtraction operator to get a second point.
                    Point point2 = point1 - new Size(190, 190);*/
                    // iLocation +=1;
                    // plocation = (Point)converter.ConvertFromString(iLocation.ToString() + ", 93");
                    iLocation = tabMenu.Location.X;
                    tabMenu.Location = new System.Drawing.Point(iLocation += 6, 93);

                }
            }
            catch { }

        }
        public void mCarregaImagemAtraso()
        {
            try
            {
                for (int viLinha = 0; viLinha < locacaoDataGridView.RowCount; viLinha++)
                {
                    if (locacaoDataGridView["loc_Status",viLinha].Value.ToString().IndexOf("Ativo") > -1)
                    {
                        if (locacaoDataGridView["loc_Atrasos", viLinha].Value.ToString() == "SIM")
                            locacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.minired;
                        else
                            locacaoDataGridView["Atrasado", viLinha].Value = XDEvolution.Properties.Resources.minigreen;
                    }

                }

            }
            catch { }

        }

        public void mCarregaImagemCensura()
        {
            try
            {
                for (int viLinha = 0; viLinha < dVDDataGridView.RowCount; viLinha++)
                {
                    // vamos percorrer as colunas de cada linha
                    //	obtém a célula na coluna x e linha i
                    // celula = dVDDataGridView[dVDDataGridView.Columns["dvd_Censura"].DisplayIndex,viLinha];
                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "10 Anos")
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.mini10;
                    //res += celula.Value.ToString() + "\t";
                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "Recomendado")
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.minirecomendado;	//res += "-\t";

                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "12 Anos")
                    {
                        // dVDDataGridView.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Blue;
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.mini12;
                    }
                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "14 Anos")
                    {
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.mini14;
                    }
                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "16 Anos")
                    {
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.mini16;
                    }
                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "18 Anos")
                    {
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.mini18;
                    }
                    if (dVDDataGridView["dvd_Censura", viLinha].Value.ToString() == "Livre")
                    {
                        dVDDataGridView["dvd_ImagemCensura", viLinha].Value = XDEvolution.Properties.Resources.minilivre;
                    }

                }

            }
            catch { }

        }
        public void mCarregaFilmesList()
        {
            try
            {
                SqlDataReader dReader;
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT        dvd_Id , dvd_NomePt " + " FROM   DVD " + " ORDER BY (dvd_Id)";
                conn.Open();
                dReader = cmd.ExecuteReader();
                cmbEscolhaList.SelectedItem = "Ícones Grandes";
                imlSmallIcon.Images.Clear();
                livFilmes.Items.Clear();
                imlFilmesLargeIcon.Images.Clear();
                string name;

                while (dReader.Read())
                {

                    try
                    {
                        imlSmallIcon.Images.Add(dReader.GetValue(0).ToString(), ceFuncoes.LerImagem(dVDTableAdapter.RetornaImagem(Convert.ToInt16(dReader.GetValue(0)))));
                        imlFilmesLargeIcon.Images.Add(dReader.GetValue(0).ToString(), ceFuncoes.LerImagem(dVDTableAdapter.RetornaImagem(Convert.ToInt16(dReader.GetValue(0)))));
                        livFilmes.LargeImageList = imlFilmesLargeIcon;
                        livFilmes.SmallImageList = imlSmallIcon;

                    }
                    catch
                    {
                        imlSmallIcon.Images.Add(dReader.GetValue(0).ToString(), Image.FromFile(@"Miniaturas\Image.jpg"));
                        imlFilmesLargeIcon.Images.Add(dReader.GetValue(0).ToString(), Image.FromFile(@"Miniaturas\Image.jpg"));
                        livFilmes.LargeImageList = imlFilmesLargeIcon;
                        livFilmes.SmallImageList = imlSmallIcon;
                    }
                    livFilmes.Items.Add(dReader.GetValue(0).ToString(), dReader.GetValue(1).ToString(), dReader.GetValue(0).ToString());
                }

                dReader.Close();
                conn.Close();
                cmd.Dispose();
            }
            catch { }

        }
        public void mLerAsConfsMenu()
        {
            XDEvolution.Properties.Settings.Default.LoadFrmMenu = true;
            conexão1ToolStripMenuItem.Checked = (XDEvolution.Properties.Settings.Default.Conexao == 1);
            conexão2ToolStripMenuItem.Checked = (XDEvolution.Properties.Settings.Default.Conexao == 2);
            conexão3ToolStripMenuItem.Checked = (XDEvolution.Properties.Settings.Default.Conexao == 3);
            conexão4ToolStripMenuItem.Checked = (XDEvolution.Properties.Settings.Default.Conexao == 4);
            //XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
            #region Colunas Locacao
            tsmlocAtrasos.Checked = locacaoDataGridView.Columns["loc_Atrasos"].Visible =
            XDEvolution.Properties.Settings.Default.tlocAtrasos;
            locacaoDataGridView.Columns["loc_Atrasos"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tlocAtrasosI;
            tsmlocDtLocacao.Checked = locacaoDataGridView.Columns["loc_DtLocacao"].Visible =
            XDEvolution.Properties.Settings.Default.tlocDtLocacao;
            locacaoDataGridView.Columns["loc_DtLocacao"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tlocDtLocacaoI;
            tsmlocId.Checked = locacaoDataGridView.Columns["loc_Id"].Visible =
            XDEvolution.Properties.Settings.Default.tlocId;
            locacaoDataGridView.Columns["loc_Id"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tlocIdI;
            tsmlocPago.Checked = locacaoDataGridView.Columns["loc_Pago"].Visible =
            XDEvolution.Properties.Settings.Default.tlocPago;
            locacaoDataGridView.Columns["loc_Pago"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tlocPagoI;
            tsmloccliNome.Checked = locacaoDataGridView.Columns["cliente"].Visible =
            XDEvolution.Properties.Settings.Default.tlocCliente;
            locacaoDataGridView.Columns["cliente"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tlocClienteI;
            locacaoDataGridView.Columns["loc_ValorTotal"].DisplayIndex =
          XDEvolution.Properties.Settings.Default.tlocValorTotalI;
            tsmlocValorTotal.Checked = locacaoDataGridView.Columns["loc_ValorTotal"].Visible =
            XDEvolution.Properties.Settings.Default.tlocValorTotal;

            locacaoDataGridView.Columns["loc_Status"].Visible =
statusToolStripMenuItem.Checked=XDEvolution.Properties.Settings.Default.tlocStatus;


            dependenteToolStripMenuItem.Checked = locacaoDataGridView.Columns["Dependente"].Visible =
XDEvolution.Properties.Settings.Default.tlocDep;

            locacaoDataGridView.Columns["loc_Status"].DisplayIndex =
XDEvolution.Properties.Settings.Default.tlocStatusI;
            usuarioToolStripMenuItem.Checked = locacaoDataGridView.Columns["atendente"].Visible =
           XDEvolution.Properties.Settings.Default.tlocUsu;

            locacaoDataGridView.Columns["Dependente"].DisplayIndex = XDEvolution.Properties.Settings.Default.tlocDepI;

            locacaoDataGridView.Columns["atendente"].DisplayIndex = XDEvolution.Properties.Settings.Default.tlocUsuI;



            #endregion
            #region Colunas Cliente
            tsmcliBairro.Checked = clienteDataGridView.Columns["cli_Bairro"].Visible =
             XDEvolution.Properties.Settings.Default.tcliBairro;
            tsmcliCidade.Checked = clienteDataGridView.Columns["cli_Cidade"].Visible =
            XDEvolution.Properties.Settings.Default.tcliCidade;
            tsmcliCPF.Checked = clienteDataGridView.Columns["cli_CPF"].Visible =
            XDEvolution.Properties.Settings.Default.tcliCPF;
            tsmcliDtCadastro.Checked = clienteDataGridView.Columns["cli_DtCadastro"].Visible =
            XDEvolution.Properties.Settings.Default.tcliDtCadastro;
            tsmcliDtNascimento.Checked = clienteDataGridView.Columns["cli_DtNascimento"].Visible =
            XDEvolution.Properties.Settings.Default.tcliDtNascimento;
            tsmcliEmail.Checked = clienteDataGridView.Columns["cli_Email"].Visible =
            XDEvolution.Properties.Settings.Default.tcliEmail;
            tsmcliFone.Checked = clienteDataGridView.Columns["cli_Fone"].Visible =
            XDEvolution.Properties.Settings.Default.tcliFone;
            tsmcliFone2.Checked = clienteDataGridView.Columns["cli_Fone2"].Visible =
            XDEvolution.Properties.Settings.Default.tcliFone2;
            tsmcliId.Checked = clienteDataGridView.Columns["cli_Id0"].Visible =
            XDEvolution.Properties.Settings.Default.tcliId;
            tsmcliLogradouro.Checked = clienteDataGridView.Columns["cli_Logradouro"].Visible =
            XDEvolution.Properties.Settings.Default.tcliLogradouro;
            tsmcliNome.Checked = clienteDataGridView.Columns["cli_Nome"].Visible =
            XDEvolution.Properties.Settings.Default.tcliNome;
            tsmcliQtAlugados.Checked = clienteDataGridView.Columns["cli_QtAlugados"].Visible =
            XDEvolution.Properties.Settings.Default.tcliQtAlugados;

            tsmCliRg.Checked = clienteDataGridView.Columns["cli_Rg"].Visible =
                XDEvolution.Properties.Settings.Default.tcliRg;
            apelidoToolStripMenuItem.Checked = clienteDataGridView.Columns["cli_Apelido"].Visible =
                XDEvolution.Properties.Settings.Default.tcliApelido;
            clienteDataGridView.Columns["cli_Rg"].DisplayIndex = XDEvolution.Properties.Settings.Default.tcliRgI;
            clienteDataGridView.Columns["cli_Apelido"].DisplayIndex =
         XDEvolution.Properties.Settings.Default.tcliApelidoI;

            clienteDataGridView.Columns["cli_Bairro"].DisplayIndex =
         XDEvolution.Properties.Settings.Default.tcliBairroI;
            clienteDataGridView.Columns["cli_Cidade"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliCidadeI;
            clienteDataGridView.Columns["cli_CPF"].DisplayIndex =
             XDEvolution.Properties.Settings.Default.tcliCPFI;
            clienteDataGridView.Columns["cli_DtCadastro"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliDtCadastroI;
            clienteDataGridView.Columns["cli_DtNascimento"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliDtNascimentoI;
            clienteDataGridView.Columns["cli_Email"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliEmailI;
            clienteDataGridView.Columns["cli_Fone"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliFoneII;
            clienteDataGridView.Columns["cli_Fone2"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliFone2I;
            clienteDataGridView.Columns["cli_Id0"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliIdI;
            clienteDataGridView.Columns["cli_Logradouro"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliLogradouroI;
            clienteDataGridView.Columns["cli_Nome"].DisplayIndex =
             XDEvolution.Properties.Settings.Default.tcliNomeI;
            clienteDataGridView.Columns["cli_QtAlugados"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tcliQtAlugadosI;
            #endregion
            #region Colunas DVD
            tsmdvdGenDescricao.Checked = dVDDataGridView.Columns["gen_Id"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdGenDescricao;
            tsmdvdAnoLancamento.Checked = dVDDataGridView.Columns["dvd_AnoLancamento"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdAnoLancamento;
            tsmdvdCodigo.Checked = dVDDataGridView.Columns["dvd_Codigo"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdCodigo;
            tsmdvdDiretor.Checked = dVDDataGridView.Columns["dvd_Diretor"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdDiretor;
            tsmdvdDtCadastro.Checked = dVDDataGridView.Columns["dvd_DtCadastro"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdDtCadastro;
            tsmdvdDuracao.Checked = dVDDataGridView.Columns["dvd_Duracao"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdDuracao;
            tsmdvdEstrelas.Checked = dVDDataGridView.Columns["dvd_ImagemEstrelas"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdEstrelas;
            tsmdvdImagemCensura.Checked = dVDDataGridView.Columns["dvd_ImagemCensura"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdImagemCensura;
            tsmdvdNomeOr.Checked = dVDDataGridView.Columns["dvd_NomeOr"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdNomeOr;
            tsmdvdNomePt.Checked = dVDDataGridView.Columns["dvd_NomePt"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdNomePt;
            tsmdvdNumeroLocacoes.Checked = dVDDataGridView.Columns["dvd_NumeroLocacoes"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoes;
            tsmdvdProdutora.Checked = dVDDataGridView.Columns["dvd_Produtora"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdProdutora;
            tsmdvdStatus.Checked = dVDDataGridView.Columns["dvd_Status"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdStatus;
            tsmdvdCatId.Checked = dVDDataGridView.Columns["cat_Id"].Visible =
            XDEvolution.Properties.Settings.Default.tdvdcatId;

            dVDDataGridView.Columns["gen_Id"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdGenDescricaoI;
            dVDDataGridView.Columns["dvd_AnoLancamento"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdAnoLancamentoI;
            dVDDataGridView.Columns["dvd_Codigo"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdCodigoI;
            dVDDataGridView.Columns["dvd_Diretor"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdDiretorI;
            dVDDataGridView.Columns["dvd_DtCadastro"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdDtCadastroI;
            dVDDataGridView.Columns["dvd_Duracao"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdDuracaoI;
            dVDDataGridView.Columns["dvd_ImagemEstrelas"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdEstrelasI;
            dVDDataGridView.Columns["dvd_ImagemCensura"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdImagemCensuraI;
            dVDDataGridView.Columns["dvd_NomeOr"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdNomeOrI;
            dVDDataGridView.Columns["dvd_NomePt"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdNomePtI;
            dVDDataGridView.Columns["dvd_NumeroLocacoes"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoesI;
            dVDDataGridView.Columns["dvd_Produtora"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdProdutoraI;
            dVDDataGridView.Columns["dvd_Status"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdStatusI;
            dVDDataGridView.Columns["cat_Id"].DisplayIndex =
            XDEvolution.Properties.Settings.Default.tdvdcatIdI;

            #endregion
        }
        private void mCarregafrmDevolucao()
        {
            //   try
            {
                frmDev frmDevolucao = new frmDev(this);
                frmDevolucao.loc_IdLabel.Text = locacaoDataGridView.CurrentRow.Cells["loc_Id"].Value.ToString();
                frmDevolucao.cli_NomeLabel.Text = locacaoDataGridView.CurrentRow.Cells["cliente"].Value.ToString();
                frmDevolucao.lblAtendente.Text = locacaoDataGridView.CurrentRow.Cells["atendente"].Value.ToString();
                frmDevolucao.lblDependente.Text = locacaoDataGridView.CurrentRow.Cells["Dependente"].Value.ToString();
                frmDevolucao.nudTotal.Value = (decimal)locacaoDataGridView.CurrentRow.Cells["loc_ValorTotal"].Value;
                frmDevolucao.lblPago.Text = locacaoDataGridView.CurrentRow.Cells["loc_Pago"].Value.ToString();

                if (locacaoDataGridView.CurrentRow.Cells["loc_Status"].Value.ToString().IndexOf("Inativo") > -1)
                {
                    frmDevolucao.itemLocacaoTableAdapter.ListarTodosItensFill //parametros abaixo
                        (frmDevolucao.dataSet_Dados_Do_Banco_All.ItemLocacao,
                        (int)locacaoDataGridView.CurrentRow.Cells["loc_Id"].Value); //fim
                    frmDevolucao.Cond = 2;

                }
                else
                {
                    frmDevolucao.itemLocacaoTableAdapter.ListarItens //parametros abaixo
                        (frmDevolucao.dataSet_Dados_Do_Banco_All.ItemLocacao,
                        (int)locacaoDataGridView.CurrentRow.Cells["loc_Id"].Value); //fim
                    frmDevolucao.Cond = 0;
                }
                frmDevolucao.ShowDialog();
                if (rdbTodas.Checked)
                {
                    this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                }
                if (rdbAtrasadas.Checked)
                {
                    this.locacaoTableAdapter.ListaLocAtrasada(this.dataSet_Dados_Do_Banco_All.Locacao);
                }
                mCarregaImagemAtraso();
            }
            //  catch{}
        }
        private void mExcluirFilme()
        {
            try
            {
                if (MessageBox.Show("Deseja Excluir este Filme?",
            "Confirmando Exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        dVDTableAdapter.Excluir((int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value);
                        dVDBindingSource.RemoveCurrent();
                    }
                    catch
                    {
                        MessageBox.Show("Para Excluir este Filme use a Tela Cadastro de Filmes", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    }
                }
            catch { }
        }
        private void mExcluirCliente()
        {

                if (MessageBox.Show("Deseja Excluir este Cliente?",
            "Confirmando Exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        depCliTableAdapter1.DeletaPorCliente(((int)clienteDataGridView.CurrentRow.Cells["cli_Id0"].Value));
                    }
                    catch {}
                    try
                    {
                        clienteTableAdapter.Excluir((int)clienteDataGridView.CurrentRow.Cells["cli_Id0"].Value);
                        clienteBindingSource.RemoveCurrent();
                    }
                    catch { MessageBox.Show("Para Excluir este cliente use a Tela Cadastro de Clientes", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
        }
        private void mCarregaEstrelas()
        {
            try
            {
                for (int viLinha2 = 0; viLinha2 < dVDDataGridView.RowCount; viLinha2++)
                {
                    dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = null;

                    if ((decimal)dVDDataGridView["dvd_Estrelas", viLinha2].Value > 4)
                        dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = XDEvolution.Properties.Resources._5s;
                    else if ((decimal)dVDDataGridView["dvd_Estrelas", viLinha2].Value > 3)
                        dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = XDEvolution.Properties.Resources._4s;
                    else if ((decimal)dVDDataGridView["dvd_Estrelas", viLinha2].Value > 2)
                        dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = XDEvolution.Properties.Resources._3s;
                    else if ((decimal)dVDDataGridView["dvd_Estrelas", viLinha2].Value > 1)
                        dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = XDEvolution.Properties.Resources._2s;
                    else if ((decimal)dVDDataGridView["dvd_Estrelas", viLinha2].Value == 1)
                        dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = XDEvolution.Properties.Resources._1s;
                    else
                        dVDDataGridView["dvd_ImagemEstrelas", viLinha2].Value = XDEvolution.Properties.Resources.ns;
                }
            }
            catch { }
        }
        private void mDedoDuro()
        {
            try
            {
                for (int viLinha3 = 0; viLinha3 < locacaoDataGridView.RowCount; viLinha3++)
                {
                    if (locacaoDataGridView["loc_Atrasos", viLinha3].Value.ToString() == "SIM")
                        MessageBox.Show("O Cliente " + locacaoDataGridView["cliente", viLinha3].Value + " está atrasado com a devolução dos Filmes", "Atraso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch { }
        }
        private void mPesquisaClientes()
        {
            if (cboPesquisaClientes.Text == "Nome")
                this.clienteTableAdapter.ListarPorNome(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "Apelido")
                this.clienteTableAdapter.ListarPorApelido(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "CPF")
                this.clienteTableAdapter.ListarPorCPF(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "RG")
                this.clienteTableAdapter.ListarPorRG(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "Logradouro")
                this.clienteTableAdapter.ListarPorLogradouro(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "Bairro")
                this.clienteTableAdapter.ListarPorBairro(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "Cidade")
                this.clienteTableAdapter.ListarPorCidade(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "Telefones")
                this.clienteTableAdapter.ListarPorFones(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "E-mail")
                this.clienteTableAdapter.ListarPorEmail(this.dataSet_Dados_Do_Banco_All.Cliente, txtPesquisaCliente.Text);
            else if (cboPesquisaClientes.Text == "Nº Locações")
            {
                try
                {
                    this.clienteTableAdapter.ListarporNLocacoes(this.dataSet_Dados_Do_Banco_All.Cliente, Convert.ToInt32(txtPesquisaCliente.Text));
                }
                catch { }
            }
            else if (cboPesquisaClientes.Text == "Mostrar Todos")
                this.clienteTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Cliente);
            else
                MessageBox.Show("Nenhum parâmetro encontrado", "Pesquisa de Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void mPesquisaFilmes()
        {
            if (this.txtPesquisaFilme.Text != "")
            {
                if (cboPesquisaFilmes.Text == "Código")
                    this.dVDTableAdapter.ListarPorCodigo(this.dataSet_Dados_Do_Banco_All.DVD, Convert.ToInt32(txtPesquisaFilme.Text));
                else if (cboPesquisaFilmes.Text == "Título em Português")
                    this.dVDTableAdapter.ListarPorCaracter(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Título Original")
                    this.dVDTableAdapter.ListarPorTituloOriginal(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Gênero")
                    this.dVDTableAdapter.ListarPorGenero(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Categoria")
                    this.dVDTableAdapter.ListarPorCategoria(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Censura")
                    this.dVDTableAdapter.ListarPorCensura(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Diretor")
                    this.dVDTableAdapter.ListarPorDiretor(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Produtora")
                    this.dVDTableAdapter.ListarPorProdutora(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Ano")
                    this.dVDTableAdapter.ListarPorAno(this.dataSet_Dados_Do_Banco_All.DVD, Convert.ToInt32(txtPesquisaFilme.Text));
                else if (cboPesquisaFilmes.Text == "Duração")
                    this.dVDTableAdapter.ListarporDuracao(this.dataSet_Dados_Do_Banco_All.DVD, Convert.ToInt32(txtPesquisaFilme.Text));
                else if (cboPesquisaFilmes.Text == "Estrelas")
                    this.dVDTableAdapter.ListarPorEstrelas(this.dataSet_Dados_Do_Banco_All.DVD, Convert.ToDecimal(txtPesquisaFilme.Text));
                else if (cboPesquisaFilmes.Text == "Nº Locações")
                    this.dVDTableAdapter.ListarPorNLocacoes(this.dataSet_Dados_Do_Banco_All.DVD, Convert.ToInt32(txtPesquisaFilme.Text));
                else if (cboPesquisaFilmes.Text == "Status")
                    this.dVDTableAdapter.ListarPorStatus(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                else if (cboPesquisaFilmes.Text == "Mostrar Todos")
                    this.dVDTableAdapter.FillBy(this.dataSet_Dados_Do_Banco_All.DVD);
                else
                    MessageBox.Show("Não foi encontrado nenhum parâmetro para esta pesquisa", "Pesquisa de filmes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            mCarregaEstrelas();
            mCarregaImagemCensura();
        }
        public Form FrmPai;
        public frmLogin FrmPaiLog { get; set; }
        public frmMenu(frmLogin frmDeOnde)
        {
            try
            {
                FrmPaiLog = frmDeOnde;
                InitializeComponent();
                vbSoLoggof = false;
            }
            catch { }


        }
        public void mLogoff()
        {

            FrmPaiLog.frmPai = this;
            vbSoLoggof = true;
            this.Close();


        }
        private void frmMenu_Load(object sender, EventArgs e)
        {
            pcbUser.Image = XDEvolution.Properties.Settings.Default.CurrentUserImage;
            try
            {
                mLerAsConfsMenu();
            }
            catch { }

            lblUser.Text = Properties.Settings.Default.CurrentUserLogin;
            cboPesquisaClientes.SelectedIndex = 0;
            cboPesquisaFilmes.SelectedIndex = 1;
            ListViewNivers();
            try
            {
                conexãoBancoDeDadosToolStripMenuItem.Enabled = conexãoBancoDeDadosToolStripMenuItem.Visible = false;
                if (XDEvolution.Properties.Settings.Default.CurrentUser_Nivel != 3)
                { cadastroDeUsuarioToolStripMenuItem.Enabled = false; avançadoToolStripMenuItem.Enabled = false; }
                //this.itemLocacaoTableAdapter.AlteraAtrasado();
                //this.itemLocacaoTableAdapter.AtrasaLocacao();
                this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                this.generoTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Genero);
                this.categoriaTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Categoria);
                XDEvolution.Properties.Settings.Default.MenuBar1 = true;
                XDEvolution.Properties.Settings.Default.Fechar = false;
                mCarregaImagemAtraso();
            }
            catch { }
            ceFuncoes.mDesativaBtns(this);
            ceFuncoes.TrataData(clienteDataGridView);
            ceFuncoes.TrataData(dVDDataGridView);
            ceFuncoes.TrataData(locacaoDataGridView);
            ceFuncoes.mDesativaBtns(tabMenu);
            ceFuncoes.mDesativaBtns(tabClientes);
            ceFuncoes.mDesativaBtns(tabFilmes);
            ceFuncoes.mDesativaBtns(tabHome);

            XDEvolution.Properties.Settings.Default.LoadFrmMenu = false;


        }
        private void btnCadfilme_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadFilme frmFilme = new frmCadFilme(this);
                frmFilme.Show();
            }
            catch { }
        }
        private void btnCadCliente_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCliente frmCliente = new frmCadCliente(this);
                frmCliente.Show();
            }
            catch { }
        }
        //COMPONENTES TAB CLIENTE**********************************************************
        private void btnCliente_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCliente ClienteCadastro = new frmCadCliente(this);
                ClienteCadastro.ShowDialog();
            }
            catch { }
        }
        private void adicionarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCliente ClienteCadastro = new frmCadCliente(this);
                ClienteCadastro.ShowDialog();
            }
            catch { }
        }
        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                XDEvolution.Properties.Settings.Default.Fechar = true;
                this.Close();
            }
            catch { }
        }
        private void adicionarFilmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadFilme FilmeCadastro = new frmCadFilme(this);
                FilmeCadastro.Show();
            }
            catch { }
        }
        private void dgdFilmes_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right)
                    cmsColunasFilme.Show();
            }
            catch { }
        }
        private void txtNomeFilme_TextChanged(object sender, EventArgs e)
        {
            if (chbPesqAutoFil.Checked)
                try
                {
                    if(txtPesquisaFilme.TextLength>1)
                    mPesquisaFilmes();
                }
                catch
                {

                }
        }
        private void txtPesquisaCliente_TextChanged(object sender, EventArgs e)
        {
            if (chbPesqAutoCli.Checked)
                try
                {
                    if (this.txtPesquisaCliente.TextLength > 1)
                    {
                        mPesquisaClientes();
                    }
                }
                catch { }
        }
        private void btnNovoFilme_Click(object sender, EventArgs e)
        {

        }
        private void locacaoDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                mCarregafrmDevolucao();
            }
            catch { }
        }
        public bool vbSoLoggof;
        private void frmMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (vbSoLoggof)
                {
                    tmrDaHora.Enabled = false;
                    vbSoLoggof = false;
                    try
                    {
                        foreach (Form frm in Application.OpenForms)
                        {
                            if (frm.Name != "frmMenu" && frm.Name != "frmLogin")
                            { frm.Close(); }
                        }
                    }
                    catch { }
                    FrmPaiLog.txtNomeUsuario.Text = "";
                    FrmPaiLog.txtSenha.Text = "";
                    this.Hide();
                    System.Threading.Thread.Sleep(1200);
                    FrmPaiLog.txtNomeUsuario.Enabled = FrmPaiLog.txtSenha.Enabled = FrmPaiLog.btnEntrar.Enabled = true;
                    FrmPaiLog.Opacity = this.Opacity;                    
                    nfiBandeja.Visible = false;
                    FrmPaiLog.Show();
                    FrmPaiLog.txtNomeUsuario.Focus();
                    //Application.Restart();
                }
                else
                {
                    if (XDEvolution.Properties.Settings.Default.Salvar)
                    {
                        ceFuncoes.mSalvarConfs();
                    }
                    if (XDEvolution.Properties.Settings.Default.Fechar == false)
                    {
                        e.Cancel = true;
                        this.Hide();
                    }
                    else { ceFuncoes.mSalvarAberto(); Application.ExitThread(); }

                }
            }
            catch { }
        }

        private void timerTour_Tick(object sender, EventArgs e)
        {
            /*try
            {
                if (XDEvolution.Properties.Settings.Default.PassosTour == 0)
                    mIniciarTour(true);
                else if (XDEvolution.Properties.Settings.Default.PassosTour == 1)
                    mImagemSeMovendo(XDEvolution.Properties.Resources.btnAddBlack, 114, 1013, 12, 12, true);
                else
                { return; }
            }
            catch{}*/
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //define 190 milesegundos para a atuação do Timer
                System.Media.SystemSounds.Exclamation.Play();
                System.Media.SystemSounds.Asterisk.Play();
                System.Media.SystemSounds.Beep.Play();
                System.Media.SystemSounds.Hand.Play();
                System.Media.SystemSounds.Question.Play();
                // System.Media.SystemSounds..Play();
                // this.Opacity = 1;
                //if (button1.Text == "Para Tour")
                //{
                //    pcbExplicando.Visible = false;
                //    pcbExplicando.Location = new System.Drawing.Point(1013, 12);
                //    mIniciarTour(false);

                //}

                //else
                // {
                //   XDEvolution.Properties.Settings.Default.PassosTour = 0;
                //    timerTour.Tick += new EventHandler(timerTour_Tick);//Dispara o evento Tick
                //   timerTour.Enabled = true;//ativa o timer
                // timerTour.Enabled = true;

                //}
                // button1.Text = button1.Text == "Fazer Tour" ? "Para Tour" : "Fazer Tour";
            }
            catch { }
            //frmMenu.
        }
        private void tsmlocId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmMenu == false)
                {
                    locacaoDataGridView.Columns["loc_Atrasos"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocAtrasos = tsmlocAtrasos.Checked;
                    //locacaoDataGridView.Columns["cli_Id"].Visible =
                    //XDEvolution.Properties.Settings.Default.tloccliId = tsmloccliId.Checked;
                    locacaoDataGridView.Columns["loc_DtLocacao"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocDtLocacao = tsmlocDtLocacao.Checked;
                    tsmlocId.Checked = locacaoDataGridView.Columns["loc_Id"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocId = tsmlocId.Checked;
                    locacaoDataGridView.Columns["loc_Pago"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocPago = tsmlocPago.Checked;
                    locacaoDataGridView.Columns["loc_Status"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocStatus = statusToolStripMenuItem .Checked;
                    locacaoDataGridView.Columns["cliente"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocCliente = tsmloccliNome.Checked;
                    locacaoDataGridView.Columns["loc_ValorTotal"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocValorTotal = tsmlocValorTotal.Checked;

                    locacaoDataGridView.Columns["Dependente"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocDep = dependenteToolStripMenuItem.Checked;


                    locacaoDataGridView.Columns["atendente"].Visible =
                    XDEvolution.Properties.Settings.Default.tlocUsu = usuarioToolStripMenuItem.Checked;
                }
            }
            catch { }
        }
        private void tsmdvdCodigo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmMenu == false)
                {
                    XDEvolution.Properties.Settings.Default.tdvdGenDescricao
                     = dVDDataGridView.Columns["gen_Id"].Visible = tsmdvdGenDescricao.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdAnoLancamento
                     = dVDDataGridView.Columns["dvd_AnoLancamento"].Visible = tsmdvdAnoLancamento.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdCatId
                     = dVDDataGridView.Columns["cat_Id"].Visible = tsmdvdCatId.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdCodigo
                     = dVDDataGridView.Columns["dvd_Codigo"].Visible = tsmdvdCodigo.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdDiretor
                     = dVDDataGridView.Columns["dvd_Diretor"].Visible = tsmdvdDiretor.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdDtCadastro
                     = dVDDataGridView.Columns["dvd_DtCadastro"].Visible = tsmdvdDtCadastro.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdDuracao
                    = dVDDataGridView.Columns["dvd_Duracao"].Visible = tsmdvdDuracao.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdEstrelas
                     = dVDDataGridView.Columns["dvd_ImagemEstrelas"].Visible = tsmdvdEstrelas.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdImagemCensura
                     = dVDDataGridView.Columns["dvd_ImagemCensura"].Visible = tsmdvdImagemCensura.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdNomeOr
                     = dVDDataGridView.Columns["dvd_NomeOr"].Visible = tsmdvdNomeOr.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdNomePt
                     = dVDDataGridView.Columns["dvd_NomePt"].Visible = tsmdvdNomePt.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoes
                     = dVDDataGridView.Columns["dvd_NumeroLocacoes"].Visible = tsmdvdNumeroLocacoes.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdProdutora
                     = dVDDataGridView.Columns["dvd_Produtora"].Visible = tsmdvdProdutora.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdStatus
                     = dVDDataGridView.Columns["dvd_Status"].Visible = tsmdvdStatus.Checked;
                    XDEvolution.Properties.Settings.Default.tdvdcatId
                    = dVDDataGridView.Columns["cat_Id"].Visible = tsmdvdCatId.Checked;
                }
            }
            catch { }

        }
        private void tsmcliId_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (XDEvolution.Properties.Settings.Default.LoadFrmMenu == false)
                {
                    XDEvolution.Properties.Settings.Default.tcliApelido =
                    clienteDataGridView.Columns["cli_Apelido"].Visible = apelidoToolStripMenuItem.Checked;

                    XDEvolution.Properties.Settings.Default.tcliRg =
                   clienteDataGridView.Columns["cli_Rg"].Visible = tsmCliRg.Checked;

                    XDEvolution.Properties.Settings.Default.tcliBairro =
                    clienteDataGridView.Columns["cli_Bairro"].Visible = tsmcliBairro.Checked;

                    XDEvolution.Properties.Settings.Default.tcliCidade =
                    clienteDataGridView.Columns["cli_Cidade"].Visible = tsmcliCidade.Checked;

                    XDEvolution.Properties.Settings.Default.tcliCPF =
                    clienteDataGridView.Columns["cli_CPF"].Visible = tsmcliCPF.Checked;

                    XDEvolution.Properties.Settings.Default.tcliDtCadastro =
                    clienteDataGridView.Columns["cli_DtCadastro"].Visible = tsmcliDtCadastro.Checked;

                    XDEvolution.Properties.Settings.Default.tcliDtNascimento =
                     clienteDataGridView.Columns["cli_DtNascimento"].Visible = tsmcliDtNascimento.Checked;

                    XDEvolution.Properties.Settings.Default.tcliEmail =
                    clienteDataGridView.Columns["cli_Email"].Visible = tsmcliEmail.Checked;

                    XDEvolution.Properties.Settings.Default.tcliFone =
                    clienteDataGridView.Columns["cli_Fone"].Visible = tsmcliFone.Checked;

                    XDEvolution.Properties.Settings.Default.tcliFone2 =
                    clienteDataGridView.Columns["cli_Fone2"].Visible = tsmcliFone2.Checked;

                    XDEvolution.Properties.Settings.Default.tcliId =
                    clienteDataGridView.Columns["cli_Id0"].Visible = tsmcliId.Checked;

                    XDEvolution.Properties.Settings.Default.tcliLogradouro =
                     clienteDataGridView.Columns["cli_Logradouro"].Visible = tsmcliLogradouro.Checked;

                    XDEvolution.Properties.Settings.Default.tcliNome =
                     clienteDataGridView.Columns["cli_Nome"].Visible = tsmcliNome.Checked;

                    XDEvolution.Properties.Settings.Default.tcliQtAlugados =
                    clienteDataGridView.Columns["cli_QtAlugados"].Visible = tsmcliQtAlugados.Checked;

                }
            }
            catch { }
        }

        private void frmMenu_Resize(object sender, EventArgs e)
        {
            try
            {
                frmMenuBar frmMenuBar = new frmMenuBar(this);
                if (this.WindowState == FormWindowState.Minimized)
                {

                    try
                    {
                        int c = Screen.PrimaryScreen.BitsPerPixel;

                        int w = Screen.PrimaryScreen.Bounds.Width;

                        int h = Screen.PrimaryScreen.Bounds.Height;
                        // MyComputer My = new MyComputer();
                        //frmMenuBar.Location = frmMenuBar.p = new Point(Screen.PrimaryScreen.Bounds.Width - frmMenuBar.Width, Screen.PrimaryScreen.Bounds.Height - frmMenuBar.Height);
                        // nfiBandeja.Icon.

                        frmMenuBar.Location = frmMenuBar.p = new Point(Screen.PrimaryScreen.WorkingArea.Width - frmMenuBar.Width, Screen.PrimaryScreen.WorkingArea.Height - frmMenuBar.Height);
                        // frmMenuBar.Location = frmMenuBar.p = new Point(nfiBandeja.Icon.Width, nfiBandeja.Icon.Height);
                        frmMenuBar.Show();


                    }
                    catch { }

                }
                else { frmMenuBar.Close(); }
            }
            catch { }

        }
        private void abrirMenuPricipalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (Form frm in Application.OpenForms)
                {
                    if (frm.Name == "frmMenuBar")
                        frm.Hide();
                }
                this.ShowDialog();

            }
            catch { }
        }
        private void nfiBandeja_MouseDoubleClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
                this.ShowDialog();
            }
            catch { }

        }
        private void gênerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadGenero frmGenero = new frmCadGenero(this);
                frmGenero.Show();
            }
            catch { }
        }
        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCategoria frmCategoria = new frmCadCategoria(this);
                frmCategoria.Show();
            }
            catch { }
        }
        //***************************************************************************
        // STRIP MENU
        private void categoriasToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCategoria frmCategoria = new frmCadCategoria(this);
                frmCategoria.Show();
            }
            catch { }
        }
        private void gêneroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadGenero frmGenero = new frmCadGenero(this);
                frmGenero.Show();
            }
            catch { }
        }
        private void filmesToolStripMenuItem7_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadFilme frmFilme = new frmCadFilme(this);
                frmFilme.Show();
            }
            catch { }
        }
        private void locaçãoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                Locacao.frmLoc frmLocacao = new frmLoc(this);
                frmLocacao.ShowDialog();
                if (rdbTodas.Checked)
                {
                    this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                }
                mCarregaImagemAtraso();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }
        private void devoluçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmDev frmDevolucao = new frmDev(this);
                frmDevolucao.Show();
            }
            catch { }
        }
        private void tmrDaHora_Tick(object sender, EventArgs e)
        {
            try
            {
                lblDaHora.Text = DateTime.Now.ToShortTimeString();
            }
            catch { }
        }
        //EFEITOS DOS BOTOES PISCA-PISCA***********************************
        private void btnAddFilme_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnAddFilme.BackgroundImage = Properties.Resources.btnAdd;
            }
            catch { }
        }
        private void btnAddFilme_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnAddFilme.BackgroundImage = Properties.Resources.btnAddBlack;
            }
            catch { }
        }
        private void btnAltFilme_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnAltFilme.BackgroundImage = Properties.Resources.btnAlt;
            }
            catch { }
        }
        private void btnAltFilme_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnAltFilme.BackgroundImage = Properties.Resources.btnAltBlack;
            }
            catch { }
        }
        private void btnDelFilme_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnDelFilme.BackgroundImage = Properties.Resources.btnDel;
            }
            catch { }
        }
        private void btnDelFilme_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnDelFilme.BackgroundImage = Properties.Resources.btnDelBlack;
            }
            catch { }
        }
        private void btnAddCli_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnAddCli.BackgroundImage = Properties.Resources.btnAdd;
            }
            catch { }
        }
        private void btnAddCli_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnAddCli.BackgroundImage = Properties.Resources.btnAddBlack;
            }
            catch { }
        }
        private void btnAltCli_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnAltCli.BackgroundImage = Properties.Resources.btnAlt;
            }
            catch { }
        }
        private void btnAltCli_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnAltCli.BackgroundImage = Properties.Resources.btnAltBlack;
            }
            catch { }
        }
        private void btnDelCliente_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnDelCliente.BackgroundImage = Properties.Resources.btnDel;
            }
            catch { }
        }
        private void btnDelCliente_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnDelCliente.BackgroundImage = Properties.Resources.btnDelBlack;
            }
            catch { }
        }
        private void btnAltFilme_Click(object sender, EventArgs e)
        {
            try
            {
                if (dVDDataGridView.RowCount > 0)
                {
                    frmCadFilme frmFilme = new frmCadFilme(this);
                    frmFilme.lblStatus.Text = "Alterando...";
                    frmFilme.vIdFilme = (int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value;
                    frmFilme.Show();
                }
            }
            catch { }
        }
        private void btnAddFilme_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadFilme frmFilme = new frmCadFilme(this);
                frmFilme.lblStatus.Text = "Incluindo...";
                frmFilme.Show();
            }
            catch { }
        }
        private void btnDelFilme_Click(object sender, EventArgs e)
        {
            try
            {
                if (dVDDataGridView.RowCount > 0)
                {
                    mExcluirFilme();
                }
            }
            catch { MessageBox.Show("Para Excluir este Filme use a tela Cadastro de Filmes", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void btnAddCli_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadCliente frmCliente = new frmCadCliente(this);
                frmCliente.lblStatus.Text = "Incluindo...";
                frmCliente.Show();
            }
            catch { }
        }
        private void btnAltCli_Click(object sender, EventArgs e)
        {
            try
            {
                if (clienteDataGridView.RowCount > 0)
                {
                    frmCadCliente frmCliente = new frmCadCliente(this);
                    frmCliente.lblStatus.Text = "Alterando...";
                    frmCliente.vIdCliente = (int)clienteDataGridView.CurrentRow.Cells["cli_Id0"].Value;
                    frmCliente.Show();
                }
            }
            catch { }
        }
        private void btnDelCliente_Click(object sender, EventArgs e)
        {
            try
            {
                if (clienteDataGridView.RowCount > 0)
                {
                    mExcluirCliente();
                }
            }
            catch { }
        }
        private void dVDDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                frmCadFilme frmFilme = new frmCadFilme(this);
                frmFilme.lblStatus.Text = "Alterando...";
                frmFilme.vIdFilme = (int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value;
                frmFilme.Show();
            }
            catch { }
        }
        private void clienteDataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                frmCadCliente frmCliente = new frmCadCliente(this);
                frmCliente.lblStatus.Text = "Alterando...";
                frmCliente.vIdCliente = (int)clienteDataGridView.CurrentRow.Cells["cli_Id0"].Value;
                frmCliente.Show();
            }
            catch { }
        }
        private void btnLocacao_Click(object sender, EventArgs e)
        {
            try
            {
                frmLoc frmLocacao = new frmLoc(this);
                frmLocacao.ShowDialog();
                if (rdbTodas.Checked)
                {
                    locacaoBindingSource.DataSource = dataSet_Dados_Do_Banco_All.Locacao;
                    this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                }
                mCarregaImagemAtraso();
            }
            catch { }
        }
        private void rdbAtrasadas_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                locacaoBindingSource.DataSource = dataSet_Dados_Do_Banco_All.Locacao;
                this.locacaoTableAdapter.ListaLocAtrasada(dataSet_Dados_Do_Banco_All.Locacao);
                mCarregaImagemAtraso();
            }
            catch { }
        }
        private void rdbTodas_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                locacaoBindingSource.DataSource = dataSet_Dados_Do_Banco_All.Locacao;
                this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                mCarregaImagemAtraso();
            }
            catch { }
        }

        public void IniciaCover(int viPagina)
        {
            Flow flow = new Flow(@"Miniaturas\Miniaturas" + viPagina, viPagina, livFilmes.Height, livFilmes.Width);
            flow.Pagina = viPagina;
            this.NumberFim = flow.NumberFim + 1;
            nudPg.Minimum = 1;
            nudPg.Maximum = NumberFim;
            lblPgFim.Text = (flow.NumberFim + 1).ToString();
            nudPg.Value = viPagina + 1;
            flow.Name = "frm";
            flow.CaptureMouse();
            elementHost2.Child = flow;
            livFilmes.Name = "livFilmes";
            elementHost2.Name = "elementHost2";
            elementHost2.Height = livFilmes.Height;
            elementHost2.Width = livFilmes.Width;
            tabMenu.TabPages[3].Controls["elementHost2"].Location = tabMenu.TabPages[3].Controls["livFilmes"].Location;
            tabMenu.TabPages[3].Controls["elementHost2"].BringToFront();
            pnlControleLista.BringToFront();
        }
        private void dVDDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                mCarregaEstrelas();
                mCarregaImagemCensura();
                dVDDataGridView.Refresh();
                this.Refresh();
            }
            catch { }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txtPesquisaFilme.Text != "")
                {
                    this.dVDTableAdapter.ListarPorCaracter(this.dataSet_Dados_Do_Banco_All.DVD, txtPesquisaFilme.Text);
                    mCarregaImagemCensura();
                    mCarregaEstrelas();
                }
            }
            catch { }
        }
        private void tsmFazerDevolucao_Click(object sender, EventArgs e)
        {
            try
            {
                mCarregafrmDevolucao();
            }
            catch { }
        }
        private void locacaoDataGridView_ColumnDisplayIndexChanged(object sender, DataGridViewColumnEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.LoadFrmMenu == false)
            {
                XDEvolution.Properties.Settings.Default.tlocAtrasosI = locacaoDataGridView.Columns["loc_Atrasos"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tlocDtLocacaoI = locacaoDataGridView.Columns["loc_DtLocacao"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tlocIdI = locacaoDataGridView.Columns["loc_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tlocPagoI = locacaoDataGridView.Columns["loc_Pago"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tlocClienteI = locacaoDataGridView.Columns["cliente"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tlocValorTotalI = locacaoDataGridView.Columns["loc_ValorTotal"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tlocStatusI= locacaoDataGridView.Columns["loc_Status"].DisplayIndex;


                XDEvolution.Properties.Settings.Default.tcliRgI = clienteDataGridView.Columns["cli_Rg"].DisplayIndex;

                XDEvolution.Properties.Settings.Default.tlocDepI = locacaoDataGridView.Columns["Dependente"].DisplayIndex;

                XDEvolution.Properties.Settings.Default.tlocUsuI = locacaoDataGridView.Columns["atendente"].DisplayIndex;


                XDEvolution.Properties.Settings.Default.tcliBairroI =
                clienteDataGridView.Columns["cli_Bairro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliCidadeI =
               clienteDataGridView.Columns["cli_Cidade"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliCPFI =
                clienteDataGridView.Columns["cli_CPF"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliDtCadastroI =
               clienteDataGridView.Columns["cli_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliDtNascimentoI =
                clienteDataGridView.Columns["cli_DtNascimento"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliEmailI =
                clienteDataGridView.Columns["cli_Email"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliFoneII =
                clienteDataGridView.Columns["cli_Fone"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliFone2I =
                clienteDataGridView.Columns["cli_Fone2"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliIdI =
                clienteDataGridView.Columns["cli_Id0"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliLogradouroI =
                clienteDataGridView.Columns["cli_Logradouro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliNomeI =
                clienteDataGridView.Columns["cli_Nome"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliQtAlugadosI =
               clienteDataGridView.Columns["cli_QtAlugados"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tcliApelidoI = clienteDataGridView.Columns["cli_Apelido"].DisplayIndex;


                XDEvolution.Properties.Settings.Default.tdvdGenDescricaoI =
                dVDDataGridView.Columns["gen_Id"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdAnoLancamentoI =
                       dVDDataGridView.Columns["dvd_AnoLancamento"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdCodigoI =
                dVDDataGridView.Columns["dvd_Codigo"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdDiretorI =
                dVDDataGridView.Columns["dvd_Diretor"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdDtCadastroI =
                dVDDataGridView.Columns["dvd_DtCadastro"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdDuracaoI =
                dVDDataGridView.Columns["dvd_Duracao"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdEstrelasI =
                dVDDataGridView.Columns["dvd_ImagemEstrelas"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdImagemCensuraI =
                dVDDataGridView.Columns["dvd_ImagemCensura"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdNomeOrI =
                dVDDataGridView.Columns["dvd_NomeOr"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdNomePtI =
                dVDDataGridView.Columns["dvd_NomePt"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoesI =
                dVDDataGridView.Columns["dvd_NumeroLocacoes"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdProdutoraI =
                dVDDataGridView.Columns["dvd_Produtora"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdStatusI =
                dVDDataGridView.Columns["dvd_Status"].DisplayIndex;
                XDEvolution.Properties.Settings.Default.tdvdcatIdI =
                dVDDataGridView.Columns["cat_Id"].DisplayIndex;
            }
        }
        private void salvarConfiguracõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ceFuncoes.mSalvarConfs();
            MessageBox.Show("Configurações Salvas com Sucesso!!!", "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void resetarConfiguraçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ceFuncoes.mResetaConfsDoUser();

            XDEvolution.Properties.Settings.Default.Salvar = false;
            if (MessageBox.Show("É necessário fazer logoff do Programa para concluir a Operação.", "Confirmar?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                
                //Application.Restart();
                mLogoff();

            }

        }
        private void bgwHora_DoWork(object sender, DoWorkEventArgs e)
        {
            //  tmrDaHora.Tick();
        }
        private void cadastroDeUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUser frmUsuario = new frmUser(this);
            
            frmUsuario.Show();
            //frmUsuario.frmUser_Load(null, null);
        }
        private void locacaoDataGridView_CellContentDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            mCarregafrmDevolucao();
        }
        private void cmbEscolhaList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void reservaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoc frmLocacao = new frmLoc(this);
            frmLocacao.Show();
        }
        private void btnReservar_Click(object sender, EventArgs e)
        {
            if (dVDDataGridView.RowCount > 0)
            {
                frmReserva reserva = new frmReserva(this);
                reserva.vIDDVD = (int)dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value;
                reserva.lblDVDCodigo.Text = dVDDataGridView.CurrentRow.Cells["dvd_Codigo"].Value.ToString();
                reserva.lblDVDNomePt.Text = dVDDataGridView.CurrentRow.Cells["dvd_NomePt"].Value.ToString();
                reserva.Show();
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {

        }
        public int i { get; set; }
        private void livFilmes_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
        {

            e.Item.ToolTipText = ceFuncoes.RetornaDadosTot(XDEvolution.Properties.Settings.Default.sqlDVD, "dvd_Id", e.Item.Name);
        }
        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("ITE", locacaoDataGridView.CurrentRow.Cells["loc_Id"].Value.ToString());
            frmDados.ShowDialog();
        }
        private void verDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDadosCli = new frmDados("CLI", clienteDataGridView.CurrentRow.Cells["cli_Id0"].Value.ToString());
            frmDadosCli.ShowDialog();
        }
        private void alterarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAltCli.PerformClick();
        }
        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddCli.PerformClick();
        }
        private void excluirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadCliente frmCliente2 = new frmCadCliente(this);
            frmCliente2.btnDel.PerformClick();
            frmCliente2.Dispose();
        }
        private void verDadosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDados fDados = new frmDados("DVD", dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value.ToString());
            fDados.ShowDialog();
        }
        private void livFilmes_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            this.txtPesquisaFilme.Text = e.Item.Name.ToString();
        }
        private void alterarSenhaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUser frmUser = new frmUser(this);
            frmUser.lblStatus.Text = "Alterando...";
            //frmUser.frmUser_Load(null, null);
            frmUser.Show();
        }

        private void carregarMiniaturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Threading.Thread CarregaMini = new System.Threading.Thread(ceFuncoes.mPegaMiniaturasDoBanco);
            try
            {
                mCarregaFilmesList();
            }
            catch
            {
            }
            try
            {
                CarregaMini.Start();
            }
            catch
            {
            }
        }

        private void scripitNoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados objDados = new frmDados("CasoSecreto", "");
            objDados.ShowDialog();
        }

        private void conexão1ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            XDEvolution.Properties.Settings.Default.Conexao = 1;
            conexão1ToolStripMenuItem.Checked = true;
            conexão2ToolStripMenuItem.Checked = false;
            conexão3ToolStripMenuItem.Checked = false;
            conexão4ToolStripMenuItem.Checked = false;
            //XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
        }

        private void conexão2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XDEvolution.Properties.Settings.Default.Conexao = 2;
            conexão1ToolStripMenuItem.Checked = false;
            conexão2ToolStripMenuItem.Checked = true;
            conexão3ToolStripMenuItem.Checked = false;
            conexão4ToolStripMenuItem.Checked = false;
            //XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
        }

        private void conexão3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XDEvolution.Properties.Settings.Default.Conexao = 3;
            conexão1ToolStripMenuItem.Checked = false;
            conexão2ToolStripMenuItem.Checked = false;
            conexão3ToolStripMenuItem.Checked = true;
            conexão4ToolStripMenuItem.Checked = false;
            //XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
        }

        private void conexão4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XDEvolution.Properties.Settings.Default.Conexao = 4;
            conexão1ToolStripMenuItem.Checked = false;
            conexão2ToolStripMenuItem.Checked = false;
            conexão3ToolStripMenuItem.Checked = false;
            conexão4ToolStripMenuItem.Checked = true;
            //XDEvolution.Properties.Settings.Default.TCCConnectionString = ceFuncoes.mLerAConexao(XDEvolution.Properties.Settings.Default.Conexao);
        }
        public int NumberFim;
        private void btnProxima_Click(object sender, EventArgs e)
        {

            if (Convert.ToInt16(nudPg.Value) <= NumberFim - 1 && Convert.ToInt16(nudPg.Value) > 0)
            {

                nudPg.Value = nudPg.Value + 1;
                IniciaCover(Convert.ToInt16(nudPg.Value - 1));

            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt16(nudPg.Value) <= NumberFim && Convert.ToInt16(nudPg.Value) > 1)
            {
                nudPg.Value = nudPg.Value - 1;
                IniciaCover(Convert.ToInt16(nudPg.Value - 1));
            }
        }

        private void nudPg_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                IniciaCover(Convert.ToInt16(nudPg.Value - 1));
            }


        }

        private void livNivers_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
        {
            e.Item.ToolTipText = ceFuncoes.RetornaDadosTot(XDEvolution.Properties.Settings.Default.sqlCLI, "cli_Id", e.Item.Name);
        }

        public void ListViewNivers()
        {

            try
            {

                Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter taC = new Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
                ImageList imlSmallIcon1 = new ImageList();
                imlSmallIcon1.Images.Clear();
                imlSmallIcon1.ColorDepth = ColorDepth.Depth32Bit;
                livNivers.Items.Clear();
                imlSmallIcon1.ImageSize = new Size(30, 35);
                SqlDataReader dReader;
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT        cli_Id , cli_Nome " + " FROM   Cliente " +
" WHERE        (MONTH(cli_DtNascimento) = " + DateTime.Today.Month + " ) AND (DAY(cli_DtNascimento) >= " + DateTime.Today.Day + ") " +
" ORDER BY DAY(cli_DtNascimento)";
                conn.Open();
                dReader = cmd.ExecuteReader();

                int i2 = 0;
                while (dReader.Read())
                {


                    i2++;
                    try
                    {
                        imlSmallIcon1.Images.Add(i2.ToString(), ceFuncoes.LerImagem(taC.RetornaFoto(Convert.ToInt16(dReader.GetValue(0)))));
                        livNivers.SmallImageList = imlSmallIcon1;


                    }
                    catch
                    {
                        imlSmallIcon1.Images.Add(i2.ToString(), Image.FromFile(@"Miniaturas\Image.jpg"));
                        livNivers.SmallImageList = imlSmallIcon1;
                    }
                    livNivers.Items.Add(dReader.GetValue(0).ToString(), dReader.GetValue(1).ToString(), i2.ToString());
                }

                dReader.Close();
                conn.Close();
                cmd.Dispose();
            }
            catch { }

        }

        private void clientesToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            new frmCadCliente(this).Show();
        }

        private void dependentesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmCadDependentes(this, 0).Show();
        }

        private void logoffToolStripMenuItem_Click(object sender, EventArgs e)
        {
      
        }

        public void cboPesquisaFilmes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPesquisaFilmes.Text == "Mostrar Todos")
            {
                txtPesquisaFilme.Enabled = false;
                this.dVDTableAdapter.FillBy(dataSet_Dados_Do_Banco_All.DVD);
                mCarregaEstrelas();
                mCarregaImagemCensura();
            }
            else if (txtPesquisaCliente.TextLength>1)
            {
                txtPesquisaFilme.Enabled = true;
                mPesquisaFilmes();
            }
            else
            {
                txtPesquisaFilme.Enabled = true;
            }
            txtPesquisaFilme.Focus();

        }

        public void cboPesquisaClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            //MessageBox.Show("shamou");
            if (cboPesquisaClientes.Text == "Mostrar Todos")
            {
                txtPesquisaCliente.Enabled = false;
                this.clienteTableAdapter.Fill(dataSet_Dados_Do_Banco_All.Cliente);
                mCarregaEstrelas();
                mCarregaImagemCensura();
            }
            else if (txtPesquisaCliente.TextLength>1)
            {
                txtPesquisaCliente.Enabled = true;
                mPesquisaClientes();
                mCarregaEstrelas();
                mCarregaImagemCensura();
            }
            else
            {
                txtPesquisaCliente.Enabled = true;
            }
            txtPesquisaCliente.Focus();
        }

        private void btnLocacao_MouseEnter(object sender, EventArgs e)
        {
            btnLocacao.BackgroundImage = Properties.Resources.btnLoc;
        }

        private void btnLocacao_MouseLeave(object sender, EventArgs e)
        {
            btnLocacao.BackgroundImage = Properties.Resources.btnLocMini;
        }

        private void btnFilme_MouseEnter(object sender, EventArgs e)
        {
            btnFilme.BackgroundImage = Properties.Resources.btnFilmes;
        }

        private void btnFilme_MouseLeave(object sender, EventArgs e)
        {
            btnFilme.BackgroundImage = Properties.Resources.btnFilmesMini;
        }

        private void btnCliente_MouseEnter(object sender, EventArgs e)
        {
            btnCliente.BackgroundImage = Properties.Resources.btnClientes;
        }

        private void btnCliente_MouseLeave(object sender, EventArgs e)
        {
            btnCliente.BackgroundImage = Properties.Resources.btnClientesMini;
        }

        private void cmbEscolhaList_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbEscolhaList.Text == "Ícones Grandes")
            {
                tabMenu.TabPages[3].Controls["livFilmes"].BringToFront();
                livFilmes.Focus();
                livFilmes.View = View.LargeIcon;
            }

            if (cmbEscolhaList.Text == "Ícones Pequenos")
            {

                livFilmes.View = View.SmallIcon;
                tabMenu.TabPages[3].Controls["livFilmes"].BringToFront();
                livFilmes.Focus();
            }
            if (cmbEscolhaList.Text == "Lista Deslizante")
            {

                IniciaCover(0);
                btnProxima.Focus();

            }

        }


        public int viI { get; set; }

        private void verDadosClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("CLI", locacaoDataGridView.CurrentRow.Cells["cli_Id"].Value.ToString());
            frmDados.ShowDialog();
        }

        private void verDadosDependenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DEP", locacaoDataGridView.CurrentRow.Cells["dep_Id"].Value.ToString());
            frmDados.ShowDialog();
        }


        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDados frmDados = new frmDados("DVD", livFilmes.SelectedItems[0].Name);
            frmDados.ShowDialog();
        }

        private void topClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmTopClientes frmTopCliente = new frmTopClientes();
                frmTopCliente.clienteTableAdapter1.Fill(frmTopCliente.dataSet_Dados_Do_Banco_All1.Cliente);
                frmTopCliente.crTopClientes1.SetDataSource(frmTopCliente.dataSet_Dados_Do_Banco_All1);
                frmTopCliente.ShowDialog();
            }
            catch { }
        }

        private void locaçõesAntigasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmSelecionaData frmSelecionaData = new frmSelecionaData();
                frmSelecionaData.ShowDialog();
            }
            catch { }
        }

        private void txtPesquisaFilme_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                try
                {
                    mPesquisaFilmes();
                }
                catch
                {

                }
            }
        }

        private void txtPesquisaCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                try
                {
                    mPesquisaClientes();
                }
                catch
                {

                }
            }
        }

        private void maisAlugadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmTopFilmes frmTopAlugados = new frmTopFilmes();
                frmTopAlugados.dvdTableAdapter1.Fill(frmTopAlugados.dataSet_Dados_Do_Banco_All1.DVD);
                frmTopAlugados.crTopAlugados1.SetDataSource(frmTopAlugados.dataSet_Dados_Do_Banco_All1);
                frmTopAlugados.ShowDialog();
            }
            catch { }
        }

        private void maisVotadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmTopFilmes frmTopFilmes = new frmTopFilmes();
                //frmTopAlugados.dvdTableAdapter1.Fill(frmTopAlugados.dataSet_Dados_Do_Banco_All1.DVD);
                crTopEstrelas crTopEstrelas = new crTopEstrelas();
                frmTopFilmes.dvdTableAdapter1.Fill(frmTopFilmes.dataSet_Dados_Do_Banco_All1.DVD);
                crTopEstrelas.SetDataSource(frmTopFilmes.dataSet_Dados_Do_Banco_All1);
                frmTopFilmes.crvVisualizador.ReportSource = crTopEstrelas;
                frmTopFilmes.ShowDialog();
            }
            catch { }
        }

        private void nfiBandeja_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {

        }

        private void nfiBandeja_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                cmsMenuzinho.Show();

            }
        }

        private void dVDDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == dVDDataGridView.Columns.IndexOf(dvd_Id))
                    dVDTableAdapter.UpdateCat((int)dVDDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value, (int)dVDDataGridView.Rows[e.RowIndex].Cells["dvd_Id"].Value);
                if (e.ColumnIndex == dVDDataGridView.Columns.IndexOf(gen_Id))
                    dVDTableAdapter.UpdateGen((int)dVDDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value, (int)dVDDataGridView.Rows[e.RowIndex].Cells["dvd_Id"].Value);

            }
            catch { }// (Exception ex) { MessageBox.Show(ex.ToString()); }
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

        private void alterarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                if (livFilmes.SelectedItems.Count> 0)
                {
                    frmCadFilme frmFilme = new frmCadFilme(this);
                    frmFilme.lblStatus.Text = "Alterando...";
                    frmFilme.vIdFilme = Convert.ToInt16(livFilmes.SelectedItems[0].Name);
                    frmFilme.Show();
                }
                else
                {
                    MessageBox.Show("Selecione um item primeiro!!!",
                        "Filmes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                mCarregaFilmesList();
            }
            catch { }



        }

        private void excluirToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                if (livFilmes.SelectedItems.Count > 0 && MessageBox.Show("Deseja Excluir este Filme?",
            "Confirmando Exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        dVDTableAdapter.Excluir(Convert.ToInt16(livFilmes.SelectedItems[0].Name));
                    }
                    catch
                    {

                    }
                }
                else
                {
                    MessageBox.Show("Selecione um item primeiro!!!",
                        "Filmes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                mCarregaFilmesList();
            }
            catch { }
        }

        private void novoToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                frmCadFilme frmFilme = new frmCadFilme(this);
                frmFilme.lblStatus.Text = "Incluindo...";
                frmFilme.ShowDialog();
                mCarregaFilmesList();
            }
            catch { }
        }

        private void reservarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (livFilmes.SelectedItems.Count > 0)
            {
                
                frmReserva reserva = new frmReserva(this);
                reserva.vIDDVD = Convert.ToInt16(livFilmes.SelectedItems[0].Name);
                reserva.lblDVDCodigo.Text = Convert.ToInt16(dVDTableAdapter.RetornaDVDcod(Convert.ToInt16(livFilmes.SelectedItems[0].Name))).ToString();
                reserva.lblDVDNomePt.Text = (dVDTableAdapter.RetornaDVDcod(Convert.ToInt16(livFilmes.SelectedItems[0].Name))).ToString();
                reserva.Show();
            }
            else
            {
                MessageBox.Show("Selecione um item primeiro!!!",
                    "Filmes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void mostrarLocaçõesToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (livFilmes.SelectedItems.Count > 0)
            {
                frmSelecionaData frmData = new frmSelecionaData(Convert.ToInt16(livFilmes.SelectedItems[0].Name));
                frmData.ShowDialog();
            }
            else
            {
                MessageBox.Show("Selecione um item primeiro!!!",
                    "Filmes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            locacaoBindingSource.DataSource = dataSet_Dados_Do_Banco_All.Locacao;
            locacaoTableAdapter.FillLocacaoPorData(this.dataSet_Dados_Do_Banco_All.Locacao,e.End.Date.Day, e.End.Date.Month, e.End.Year);
            mCarregaImagemAtraso();
        }


        private void dVDDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                this.dvd_ImagemPictureBox.Image = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(dVDTableAdapter.RetornaImagem(Convert.ToInt16(dVDDataGridView.CurrentRow.Cells["dvd_Id"].Value))));

            }
            catch
            {

                dvd_ImagemPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");

            }
            if (dvd_ImagemPictureBox.Image == null)
                dvd_ImagemPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
        }


        private void backupERestauraçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBack frmBack = new frmBack(this,"");
            frmBack.ShowDialog();
        }
        
        private void chbPesqAutoCli_CheckedChanged(object sender, EventArgs e)
        {
            txtPesquisaCliente.Focus();
        }

        private void chbPesqAutoFil_CheckedChanged(object sender, EventArgs e)
        {
            txtPesquisaFilme.Focus();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                mPesquisaClientes();
            }
            catch
            {

            }
        }

        private void btnOk2_Click(object sender, EventArgs e)
        {
            try
            {
                mPesquisaFilmes();
            }
            catch
            {

            }
        }

        private void lblDaHora_TextChanged(object sender, EventArgs e)
        {
            if (DateTime.Now.Hour >= (int)nudDeadline.Value)
            {
                try
                {
                    this.itemLocacaoTableAdapter.AlteraAtrasado();
                    this.itemLocacaoTableAdapter.AtrasaLocacao();
                    this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                    mCarregaImagemAtraso();
                }
                catch { };
            }
        }

        private void nudDeadline_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            txtPesquisaLocacao.Text = clFuncoes.mRetornaApenasNumeros(txtPesquisaLocacao.Text);
            DataSet_Dados_Do_Banco_All.ItemLocacaoDataTable dt = new DataSet_Dados_Do_Banco_All.ItemLocacaoDataTable();
            try
            {
                dt = itemLocacaoTableAdapter.ListaPorCaracter(Convert.ToInt16(txtPesquisaLocacao.Text));
            }
            catch { return; }


            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            string[] st = new string[dt.Count];
            for (int dr = 0; dr < dt.Count; dr++)
            {
                st[dr] = dt[dr].loc_Id.ToString();

            }
            string query;
            query = @"SELECT        Locacao.loc_Id, Locacao.loc_ValorTotal, Locacao.loc_Status, Locacao.loc_DtLocacao, Cliente.cli_Nome AS cliente, Locacao.loc_Pago, Locacao.cli_Id, 
                         Locacao.loc_Atrasos, Locacao.usr_Id, Usuario.usr_Login AS atendente, Dependente.dep_Nome AS dependente
FROM            Locacao INNER JOIN
                         Cliente ON Locacao.cli_Id = Cliente.cli_Id INNER JOIN
                         Usuario ON Locacao.usr_Id = Usuario.usr_Id INNER JOIN
                         Dependente ON Locacao.dep_Id = Dependente.dep_Id ";


            for (int i2 = 0; i2 < st.Length; i2++)
            {
                if (i2 == 0)
                {
                    query += @" WHERE      ( loc_Status='Ativo') and  (loc_Id = " + st[i2] + ") ";
                }
                else
                {
                    query += @" or ( loc_Status='Ativo') and (loc_Id = " + st[i2] + ") ";
                }

            }
            // = cmd.ExecuteReader().GetSchemaTable() as DataSet_Dados_Do_Banco_All.LocacaoDataTable;
            if (dt.Count > 0)
            {


                cmd.CommandText = @query;
                conn.Open();
                locacaoBindingSource.DataSource = cmd.ExecuteReader();
                mCarregaImagemAtraso();
                conn.Close();
                cmd.Dispose();
            }
            else
            {
                locacaoBindingSource.DataSource = dataSet_Dados_Do_Banco_All.Locacao;
                this.locacaoTableAdapter.ListaLocacaoAtiva(this.dataSet_Dados_Do_Banco_All.Locacao);
                mCarregaImagemAtraso();
                cmd.Dispose();
            }
        }

        private void livNivers_DoubleClick(object sender, EventArgs e)
        {
            //
            frmDados fDados = new frmDados("CLI", livNivers.SelectedItems[0].Name);
            fDados.ShowDialog();
        }

        private void sobreOXDevolution20ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSobre Sobre = new frmSobre();
            Sobre.Show();
        }

        private void manualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("ManualXD.pdf");
        }

        private void fazerLogoffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mLogoff();
        }

        private void minimizarParaBandejaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void encerrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                XDEvolution.Properties.Settings.Default.Fechar = true;
                this.Close();
            }
            catch { }
        }

        private void locacaoDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                mCarregaImagemAtraso();
                locacaoDataGridView.Refresh();
                this.Refresh();
            }
            catch { }
        }
    }
}