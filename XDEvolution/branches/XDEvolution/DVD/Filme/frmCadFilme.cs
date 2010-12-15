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
using XDEvolution;
using XDEvolution.Dados;
using XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters;
using XDEvolution.Classes;
using XDEvolution.DVD.Categoria;

namespace XDEvolution.DVD.Filme
{
    public partial class frmCadFilme : Form
    {
        public frmCadFilme(frmMenu formPai)
        {
            try
            {
                InitializeComponent();
                this.frmPai = formPai;
            }
            catch{}
        }
        Form frmPaiLoc;
        public frmCadFilme(Form formPai)
        {
            try
            {
                InitializeComponent();
                this.frmPaiLoc = formPai;
            }
            catch { }
        }


        //METODOS VARIAVEIS ESTANCIAS****************************************************

        public frmMenu frmPai;  
        private void mCarregaPicture()
        {
            try
            {
               
                clFuncoes ceFuncoes = new clFuncoes();
                if (dVDTableAdapter.RetornaImagem(Convert.ToInt16(dvd_IdLabel1.Text)) != null)
                    iImagemCurrente= dvd_ImagemPictureBox.Image = ceFuncoes.LerImagem(dVDTableAdapter.RetornaImagem(Convert.ToInt16(dvd_IdLabel1.Text)));
            }
            catch{}
        }
        private void mCarregaPicture(bool VaiSalvarAImagem)
        {
            try
            {
                ofdEscolheImagem.ShowDialog();
                clFuncoes ceFuncoes = new clFuncoes();
                dVDTableAdapter.InsereImagem(ceFuncoes.GravaImagem(ofdEscolheImagem.FileName), Convert.ToInt16(dvd_IdLabel1.Text));
            }
            catch{}
        }
        private void mCorCensura()
        {
            //try
            {
                if (dvd_CensuraDomainUpDown.Text == "Min")
                {
                    dvd_CensuraDomainUpDown.SelectedIndex = 1;
                }
                if (dvd_CensuraDomainUpDown.Text == "Max")
                {
                    dvd_CensuraDomainUpDown.SelectedIndex = 7;
                }
                if (dvd_CensuraDomainUpDown.Text == "")
                {
                    dvd_CensuraDomainUpDown.SelectedIndex = 6;
                }
                if (dvd_CensuraDomainUpDown.Text == "18 Anos")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.Maior18;
                }

                if (dvd_CensuraDomainUpDown.Text == "Recomendado")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.MaiorRecomendado;
                }

                if (dvd_CensuraDomainUpDown.Text == "Livre")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.MaiorLivre;
                }

                if (dvd_CensuraDomainUpDown.Text == "10 Anos")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.Maior10;
                }

                if (dvd_CensuraDomainUpDown.Text == "12 Anos")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.Maior12;
                }

                if (dvd_CensuraDomainUpDown.Text == "14 Anos")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.Maior14;
                }

                if (dvd_CensuraDomainUpDown.Text == "16 Anos")
                {
                    pcbCensura.Image = global::XDEvolution.Properties.Resources.Maior16;
                }
            }
            //catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void mCarregaEstrelas()
        {
            try
            {
                decimal vEstrelas=Convert.ToDecimal(dvd_EstrelasLabel1.Text);
                if (vEstrelas > 4)
                    pcbEstrelas.Image = XDEvolution.Properties.Resources._5s;
                else if (vEstrelas > 3)
                    pcbEstrelas.Image = XDEvolution.Properties.Resources._4s;
                else if (vEstrelas > 2)
                    pcbEstrelas.Image = XDEvolution.Properties.Resources._3s;
                else if (vEstrelas > 1)
                    pcbEstrelas.Image = XDEvolution.Properties.Resources._2s;
                else if (vEstrelas == 1)
                    pcbEstrelas.Image = XDEvolution.Properties.Resources._1s;
                else
                    pcbEstrelas.Image = XDEvolution.Properties.Resources.ns;
            }
            catch {}//(Exception ex) { MessageBox.Show(ex.Message); }
        }      
        private void mSalvar()
        {
            try
            {
                    clFuncoes ceFuncoes = new clFuncoes();
                    //if (lblStatus.Text == "Incluindo...")
                    //{

                            if (dvd_NomePtTextBox.Text == "")
                            {
                                ttpDicas.Show("Informe o Título deste Filme", dvd_NomePtTextBox,1000);
                                dvd_NomePtTextBox.Focus();
                                return;
                            }

                            if (Convert.ToInt32(this.dVDTableAdapter.ChecaCodigoDuplo((int)dvd_CodigoNumericUpDown.Value,Convert.ToInt32(dvd_IdLabel1.Text))) > 0
                                && MessageBox.Show("Já existe um Filme cadastrado com o Código: "
                                + dvd_CodigoNumericUpDown.Value +
                                "\nDeseja continuar mesmo assim?",
                                "Código Duplicado", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.No)
                            {
                                dvd_CodigoNumericUpDown.Focus();
                                dvd_CodigoNumericUpDown.Select();
                                return;
                            }    

                            if (dvdGenero_cbo.Text == "")
                            {
                                ttpDicas.Show("Escolha um Gênero para este Filme", dvdGenero_cbo, 1000);
                                dvdGenero_cbo.Focus();
                                return;
                            }
                            if (dvdcategoria_cbo.Text == "")
                            {
                                ttpDicas.Show("Escolha uma Categoria para este Filme",dvdcategoria_cbo,1000);
                                dvdcategoria_cbo.Focus();
                                return;
                            }

                        if (lblStatus.Text == "Incluindo...")
                    {
                            dVDTableAdapter.Salvar
                                (Convert.ToInt32(dvd_CodigoNumericUpDown.Value),
                                dvd_NomePtTextBox.Text,
                                dvd_ProdutoraTextBox.Text,
                                Convert.ToInt32(dvd_DuracaoNumericUpDown.Value),
                                dvd_DiretorTextBox.Text,
                                Convert.ToInt32(dvd_AnoLancamentoNumericUpDown.Value),
                                Convert.ToInt32(dvdGenero_cbo.SelectedValue),
                                Convert.ToInt32(dvdcategoria_cbo.SelectedValue),
                                DateTime.Now,
                                dvd_CensuraDomainUpDown.Text,
                                ceFuncoes.GravaImagem(iImagemCurrente),
                                dvd_NomeOrTextBox.Text,
                                dvd_SinopseTextBox.Text);
                            this.dVDTableAdapter.Fill(dataSet_Dados_Do_Banco_All.DVD);
                        }
                    else
                    {
                        dVDTableAdapter.Alterar
                            (Convert.ToInt32(dvd_CodigoNumericUpDown.Value),
                            dvd_NomePtTextBox.Text,
                            dvd_ProdutoraTextBox.Text,
                            Convert.ToInt32(dvd_DuracaoNumericUpDown.Value),
                            dvd_DiretorTextBox.Text,
                            Convert.ToInt32(dvd_AnoLancamentoNumericUpDown.Value),
                            Convert.ToInt32(dvdGenero_cbo.SelectedValue),
                            Convert.ToInt32(dvdcategoria_cbo.SelectedValue),
                            dvd_CensuraDomainUpDown.Text,
                            ceFuncoes.GravaImagem(iImagemCurrente), // imagem aqui
                            dvd_NomeOrTextBox.Text,
                            dvd_SinopseTextBox.Text,
                            Convert.ToInt32(dvd_IdLabel1.Text));
                    }

                    MessageBox.Show("Filme Salvo com Sucesso", "Cadastro de Filmes",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    this.tableAdapterManager.UpdateAll(dataSet_Dados_Do_Banco_All);
                lblStatus.Text = "Consultando...";
                //frmPai.mCarregaFilmesList();
                
            }
            catch{  }
        }
        private void mAutoCompleta()
        {
            clFuncoes funcoes = new clFuncoes();
            dvd_ProdutoraTextBox.AutoCompleteCustomSource = funcoes.mRetornaDadosComplete("dvd_Produtora","DVD");
            dvd_DiretorTextBox.AutoCompleteCustomSource = funcoes.mRetornaDadosComplete("dvd_Diretor", "DVD");
        }
        public int vIdFilme;
        clFuncoes ceFuncoes = new clFuncoes();
        //**********************************************************************************
        void bsAlgo_RowChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt16(dvd_IdLabel1.Text) < 0)
                {
                    dvd_IdLabel1.Text = "Novo";
                }
            }
            catch { }
            clFuncoes ceFuncoes = new clFuncoes();
            try
            {
                iImagemCurrente = this.dvd_ImagemPictureBox.Image = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(dVDTableAdapter.RetornaImagem(Convert.ToInt16(dvd_IdLabel1.Text))));

            }
            catch
            {

                dvd_ImagemPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
                iImagemCurrente = null;

            }
            if (iImagemCurrente == null)
                dvd_ImagemPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg");
        }
            
        private void frmCadFilme_Load(object sender, EventArgs e)
        {
            
            try
            {
                dVDBindingSource.CurrentChanged += new EventHandler(bsAlgo_RowChanged);
                this.categoriaTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Categoria);
                this.generoTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Genero);
                if (lblStatus.Text == "Alterando...")
                {
                    this.dVDTableAdapter.ListarPorID(this.dataSet_Dados_Do_Banco_All.DVD, vIdFilme);
                }
                if (lblStatus.Text == "Incluindo...")
                {
                    this.dVDBindingSource.AddNew();
                }
                if (lblStatus.Text == "Consultando...")
                {
                    this.dVDTableAdapter.Fill(dataSet_Dados_Do_Banco_All.DVD);
                }
                mCorCensura();
                mAutoCompleta();
                bsAlgo_RowChanged(this, e);
                ceFuncoes.mDesativaBtns(this);
                ceFuncoes.mDesativaBtns(panel1);
            }
            catch 
            {
                //(Exception ex) { MessageBox.Show(ex.Message); 
            }
            
        }  

        private void dvd_IdLabel1_TextChanged(object sender, EventArgs e)
        {
           // pictureBox1.Image = null;
           // mCarregaPicture();
        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.dVDTableAdapter.FillBy(this.dataSet_Dados_Do_Banco_All.DVD);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void dvd_CensuraDomainUpDown_SelectedItemChanged(object sender, EventArgs e)
        {
            try
            {
                mCorCensura();
            }
            catch{}
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                mSalvar();
                frmPai.cboPesquisaFilmes_SelectedIndexChanged(this, e);
            }
            catch{}
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Incluindo...";
                this.dVDBindingSource.AddNew();
                dVDBindingNavigator.Enabled = false;
                dvdGenero_cbo.SelectedIndex = 0;
                dvdcategoria_cbo.SelectedIndex = 0;
            }
            catch{}
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Deseja excluir este Filme?\n Todas as referências serão apagadas do Banco de Dados",
                    "Confirmando Exclusão",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question) == DialogResult.OK)
                {
                    try
                    {
                        this.listaEsperaTableAdapter1.ExcluirPorDVD(Convert.ToInt32(dvd_IdLabel1.Text));
                        this.itemLocacaoTableAdapter1.ExcluirPorDVD(Convert.ToInt32(dvd_IdLabel1.Text));
                        this.dVDTableAdapter.Excluir(Convert.ToInt32(dvd_IdLabel1.Text));
                        this.dVDBindingSource.RemoveCurrent();
                        MessageBox.Show("Filme Excluido com Sucesso","Exclusão de filme",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        this.tableAdapterManager.UpdateAll(this.dataSet_Dados_Do_Banco_All);
                    }
                    catch      {                  }
                }
                lblStatus.Text = "Consultando...";
                frmPai.cboPesquisaFilmes_SelectedIndexChanged(this, e);
            }
            catch{}
        }

        private void fillByToolStripButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.dVDTableAdapter.FillBy(this.dataSet_Dados_Do_Banco_All.DVD);
            }
            catch
            {
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                ofdEscolheImagem.ShowDialog();
                if(ceFuncoes.mRedimensionaImagem(Image.FromFile(ofdEscolheImagem.FileName))!=null)
                iImagemCurrente= dvd_ImagemPictureBox.Image = ceFuncoes.mRedimensionaImagem(Image.FromFile(ofdEscolheImagem.FileName));
            }
            catch { iImagemCurrente = null; dvd_ImagemPictureBox.Image = Image.FromFile(@"Miniaturas\Image.jpg"); }
           
        }

        private void dvd_EstrelasLabel1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                mCarregaEstrelas();
            }
            catch{}

        }

        //EFEITO PISCA-PISCA DOS BOTOES ********************************
        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnAdd.BackgroundImage = Properties.Resources.btnAdd;
            }
            catch{}
        }
        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnAdd.BackgroundImage = Properties.Resources.btnAddBlack;
            }
            catch{}
        }
        private void btnSalvar_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnSalvar.BackgroundImage = Properties.Resources.btnOk;
            }
            catch{}
        }
        private void btnSalvar_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnSalvar.BackgroundImage = Properties.Resources.btnOkBlack;
            }
            catch{}
        }
        private void btnDel_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                btnDel.BackgroundImage = Properties.Resources.btnDel;
            }
            catch{}
        }
        private void btnDel_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                btnDel.BackgroundImage = Properties.Resources.btnDelBlack;
            }
            catch{}
        }

        private void dvd_ImagemPictureBox_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                frmWebCan frmCam = new frmWebCan();
                frmCam.ShowDialog();
                if (XDEvolution.Properties.Settings.Default.GenteFoto != null)
                    iImagemCurrente=dvd_ImagemPictureBox.Image = XDEvolution.Properties.Settings.Default.GenteFoto;
            }
            catch{ iImagemCurrente = dvd_ImagemPictureBox.Image = null;}
        }

        private void btnImagemNaInternet_Click(object sender, EventArgs e)
        {
            frmNavegador frmNavegador = new frmNavegador(this);
            XDEvolution.Properties.Settings.Default.vbImagemOuFilme = false;
            frmNavegador.CorrenteFilme = dvd_NomePtTextBox.Text;
            try
            {
                frmNavegador.ShowDialog();
            }
            catch { }
            if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
               iImagemCurrente= dvd_ImagemPictureBox.Image = XDEvolution.Properties.Settings.Default.FilmeImagem;
        }
        private void bgwCarregandoDdos_DoWork(object sender, DoWorkEventArgs e)
        {
            if (ceFuncoes.mDownloadWebPage(XDEvolution.Properties.Settings.Default.UrlCurrent))
            {
                bgwCarregandoDdos.ReportProgress(1, "Iniciando...");
                System.Threading.Thread.Sleep(1000);

                bgwCarregandoDdos.ReportProgress(1, "Iniciando Download da Página...");
                try
                {
                    ceFuncoes.mDownloadWebPage(XDEvolution.Properties.Settings.Default.UrlCurrent);

                }
                catch { }

                bgwCarregandoDdos.ReportProgress(22, "Carregando Nome Original");
                try{

                XDEvolution.Properties.Settings.Default.xmlNOMEOR=ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.xmlNOMEOR_INICIO, XDEvolution.Properties.Settings.Default.xmlNOMEOR_FIM);

                }
                catch{}

                bgwCarregandoDdos.ReportProgress(20, "Carregando Diretor...");

                try
                {
                    XDEvolution.Properties.Settings.Default.xmlDIRECAO = ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.xmlDIRECAO_INICIO, XDEvolution.Properties.Settings.Default.xmlDIRECAO_FIM);
                    }
                catch { }
                bgwCarregandoDdos.ReportProgress(20, "Carregando Duração...");
                try
                {
                    XDEvolution.Properties.Settings.Default.xmlDURACAO = Convert.ToDecimal(clFuncoes.mRetornaApenasNumeros(ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.xmlDURACAO_INICIO, XDEvolution.Properties.Settings.Default.xmlDURACAO_FIM)));
                }
                catch { }
                bgwCarregandoDdos.ReportProgress(40, "Carregando Ano Lançamento...");
                try
                {
                    XDEvolution.Properties.Settings.Default.xmlANO = Convert.ToDecimal(clFuncoes.mRetornaApenasNumeros(ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.xmlANO_INICIO, XDEvolution.Properties.Settings.Default.xmlANO_FIM)));
                    // dvd_NomeOrTextBox.Text=ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.UrlCurrent, XDEvolution.Properties.Settings.Default.xml, XDEvolution.Properties.Settings.Default.xmlANO_FIM, "   ", ".html")));
                }
                catch { }
                bgwCarregandoDdos.ReportProgress(60, "Carregando Produtora...");
                try
                {
                    XDEvolution.Properties.Settings.Default.xmlESTUDIO = ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.xmlESTUDIO_INICIO, XDEvolution.Properties.Settings.Default.xmlESTUDIO_FIM);
                }
                catch { }
                bgwCarregandoDdos.ReportProgress(80, "Carregando Sinopse...");
                try
                {
                    XDEvolution.Properties.Settings.Default.xmlSINOPSE = ceFuncoes.mPegaDados(XDEvolution.Properties.Settings.Default.xmlSINOPSE_INICIO, XDEvolution.Properties.Settings.Default.xmlSINOPSE_FIM);
                }
                catch { }

                bgwCarregandoDdos.ReportProgress(100, "Terminando...");

                System.Threading.Thread.Sleep(1000);
            }
        }
        

        private void bgwCarregandoDdos_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            prbCarregandoDados.Value = e.ProgressPercentage;

            lblProgress.Text = e.UserState.ToString();
        }

        private void bgwCarregandoDdos_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            lblProgress.Text = String.Empty;
            dvd_NomeOrTextBox.Text = XDEvolution.Properties.Settings.Default.xmlNOMEOR;
            dvd_DiretorTextBox.Text = XDEvolution.Properties.Settings.Default.xmlDIRECAO;
            dvd_DuracaoNumericUpDown.Value =  XDEvolution.Properties.Settings.Default.xmlDURACAO;
            dvd_AnoLancamentoNumericUpDown.Value =  XDEvolution.Properties.Settings.Default.xmlANO;
            dvd_ProdutoraTextBox.Text =  XDEvolution.Properties.Settings.Default.xmlESTUDIO;
            dvd_SinopseTextBox.Text = XDEvolution.Properties.Settings.Default.xmlSINOPSE;
            if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                dvd_ImagemPictureBox.Image = XDEvolution.Properties.Settings.Default.FilmeImagem;

        }

        private void tsmiInterfilmescom_Click(object sender, EventArgs e)
        {
            IniciaDown("01");
        }

        private void tsmiadorocinemacombr_Click(object sender, EventArgs e)
        {
            IniciaDown("02");
        }

        private void tsmiCinepop_Click(object sender, EventArgs e)
        {
            IniciaDown("03");
        }

        private void lblStatus_TextChanged(object sender, EventArgs e)
        {
            if (lblStatus.Text == "Incluindo...")
            {
                btnAdd.Enabled = false;
                dVDBindingNavigator.Enabled = false;
            }

            if (lblStatus.Text == "Consultando...")
            {
                btnAdd.Enabled = true;
                dVDBindingNavigator.Enabled = true;
            }
        }
        public void IniciaDown(string site)
        {
            frmNavegador frmNavegador = new frmNavegador(this);
            ceFuncoes.mLendoConfsWeb(site);
            frmNavegador._CorrenteSite = XDEvolution.Properties.Settings.Default.xmlSiteBusca01;
            XDEvolution.Properties.Settings.Default.vbImagemOuFilme = true;
            frmNavegador.CorrenteFilme = dvd_NomePtTextBox.Text;
            frmNavegador.ShowDialog();
            if (XDEvolution.Properties.Settings.Default.vbCondicao)
            {
                bgwCarregandoDdos.RunWorkerAsync();
            }
        
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            IniciaDown("04");
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            IniciaDown("05");
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            IniciaDown("06");
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            IniciaDown("07");
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            IniciaDown("08");
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            IniciaDown("09");
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            IniciaDown("10");
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            IniciaDown("11");
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            IniciaDown("12");
        }
        public Image iImagemCurrente;

        private void btnNovoGen_Click(object sender, EventArgs e)
        {
            frmCadGenero frmCadGenero = new frmCadGenero(this);
            frmCadGenero.ShowDialog();
            this.generoTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Genero);

        }

        private void btnNovaCat_Click(object sender, EventArgs e)
        {
            frmCadCategoria frmCadCat = new frmCadCategoria(this);
            frmCadCat.ShowDialog();
            this.categoriaTableAdapter.Fill(this.dataSet_Dados_Do_Banco_All.Categoria);
        }

        private void dvd_IdLabel1_TextChanged_1(object sender, EventArgs e)
        {
            if (Convert.ToInt16(dvd_IdLabel1.Text) < 0)
            {
                dvd_IdLabel1.Text = ((int)dVDTableAdapter.RetornaValorMax() +1).ToString();
            }
        }
    }
}
