

namespace XDEvolution.Properties {

    using XDEvolution.Classes;
    // This class allows you to handle specific events on the settings class:
    //  The SettingChanging event is raised before a setting's value is changed.
    //  The PropertyChanged event is raised after a setting's value is changed.
    //  The SettingsLoaded event is raised after the setting values are loaded.
    //  The SettingsSaving event is raised before the setting values are saved.
    internal sealed partial class Settings {
        
        public Settings() {
            // // To add event handlers for saving and changing settings, uncomment the lines below:
            //
            // this.SettingChanging += this.SettingChangingEventHandler;
            //
            // this.SettingsSaving += this.SettingsSavingEventHandler;
            //
            
        }
        
        private void SettingChangingEventHandler(object sender, System.Configuration.SettingChangingEventArgs e) {
            // Add code to handle the SettingChangingEvent event here.
        }
        
        private void SettingsSavingEventHandler(object sender, System.ComponentModel.CancelEventArgs e) {
            // Add code to handle the SettingsSaving event here.
            
        }

        private string RetornaDados() { 
            clFuncoes ceFuncoes= new clFuncoes();
            return ceFuncoes.RetornaDadosTot("","","");
        }

        public bool tloccliBairro { get; set; }

        public bool tloccliCidade { get; set; }
       
        public bool tloccliDtCadastro { get; set; }

        public bool tloccliDtNascimento { get; set; }

        public bool tloccliEmail { get; set; }

        public bool tloccliFone { get; set; }

        public bool tloccliFone2 { get; set; }

        public bool tloccliLogradouro { get; set; }

        public bool tloccliNome { get; set; }

        public bool t0dvdStatus0 { get; set; }

        public bool t0dvdQtd0 { get; set; }

        public bool t0dvdProdutora0 { get; set; }

        public bool t0dvdNomePt0 { get; set; }

        public bool t0dvdNomeOr0 { get; set; }

        public bool t0dvdImagemCensura0 { get; set; }

        public bool t0dvdImagem0 { get; set; }

        public bool t0dvdId0 { get; set; }

        public bool t0dvdGenId0 { get; set; }

        public bool t0dvdEstrelas0 { get; set; }

        public bool t0dvdDuracao0 { get; set; }

        public bool t0dvdDtCadastro0 { get; set; }

        public bool t0dvdDiretor0 { get; set; }

        public bool t0dvdCodigo0 { get; set; }

        public bool t0dvdCensura0 { get; set; }

        public bool t0dvdCatId0 { get; set; }

        public bool t0dvdCatDescricao0 { get; set; }

        public bool t0dvdAnoLancamento0 { get; set; }

        public bool t0dvdGenDescricao0 { get; set; }

        public bool t0dvdNumeroLocacoes0 { get; set; }

        public bool t0dvdPreco { get; set; }

        public bool t0dvdPrazo { get; set; }

        public bool t0locDtDevolucao { get; set; }

        public bool t0locdvd_Id { get; set; }

        public bool t0locite_Status { get; set; }

        public bool t0locId { get; set; }

        public bool t0locite_Id { get; set; }

        public bool t0locite_Valor { get; set; }

        public bool t0locDVD { get; set; }

        public bool t0locdvd_Codigo { get; set; }

        public bool t0locdvd_Codigo0 { get; set; }

        public bool t0locDVD0 { get; set; }

        public bool t0locite_Valor0 { get; set; }

        public bool t0locite_Id0 { get; set; }

        public bool t0locId0 { get; set; }

        public bool t0locite_Status0 { get; set; }

        public bool t0locdvd_Id0 { get; set; }

        public bool t0locDtDevolucao0 { get; set; }

        public int PassosTour { get; set; }

        public bool FoiOForm { get; set; }

        public bool tdvdGenDescricao { get; set; }

        public bool tdvdAnoLancamento { get; set; }

        public bool tdvdCatDescricao { get; set; }

        public bool tdvdCatId { get; set; }

        public bool tdvdCensura { get; set; }

        public bool tdvdCodigo { get; set; }

        public bool tdvdDiretor { get; set; }

        public bool tdvdDtCadastro { get; set; }

        public bool tdvdDuracao { get; set; }

        public bool tdvdEstrelas { get; set; }

        public bool tdvdGenId { get; set; }

        public bool tdvdId { get; set; }

        public bool tdvdImagem { get; set; }

        public bool tdvdImagemCensura { get; set; }

        public bool tdvdNomeOr { get; set; }

        public bool tdvdNomePt { get; set; }

        public bool tdvdProdutora { get; set; }

        public bool tdvdQtd { get; set; }

        public bool tdvdStatus { get; set; }

        public bool tcliBairro { get; set; }

        public bool tcliCidade { get; set; }

        public bool tcliCPF { get; set; }

        public bool tcliDtCadastro { get; set; }

        public bool tcliDtNascimento { get; set; }

        public bool tcliEmail { get; set; }

        public bool tcliFone { get; set; }

        public bool tcliFone2 { get; set; }

        public bool tcliId { get; set; }

        public bool tcliLogradouro { get; set; }

        public bool tcliNome { get; set; }

        public bool tcliQtAlugados { get; set; }

        public bool tlocAtrasos { get; set; }

        public bool tloccliId { get; set; }

        public bool tlocId { get; set; }

        public bool tlocPago { get; set; }

        public bool tlocStatus { get; set; }

        public bool tlocCliente { get; set; }

        public bool tlocValorTotal { get; set; }

        public bool tlocDtLocacao { get; set; }

        public bool tcatDescricao { get; set; }

        public bool tcatDtCadastro { get; set; }

        public bool tcatId { get; set; }

        public bool tcatPreco { get; set; }

        public bool tcatPrazoDevolucao { get; set; }

        public bool tgenDescricao { get; set; }

        public bool tgenDtCadastro { get; set; }

        public bool tgenId { get; set; }

        public bool tdvdNumeroLocacoes { get; set; }

        public bool t0cliBairro0 { get; set; }

        public bool t0cliCidade0 { get; set; }

        public bool t0cliCPF0 { get; set; }

        public bool t0cliDtCadastro0 { get; set; }

        public bool t0cliDtNascimento0 { get; set; }

        public bool t0cliEmail0 { get; set; }

        public bool t0cliFone0 { get; set; }

        public bool t0cliId0 { get; set; }

        public bool t0cliLogradouro0 { get; set; }

        public bool t0cliNome0 { get; set; }

        public bool t0cliQtAlugados0 { get; set; }

        public bool t0cliFone20 { get; set; }

        public bool MenuBar1 { get; set; }

        public bool Fechar { get; set; }

        public bool MenuBar2 { get; set; }



        public bool tcliDepId { get; set; }

        public bool tcliDepNome { get; set; }

        public bool tcliDepDtCadastro { get; set; }

        public bool tcliDepCpf { get; set; }

        public bool tcliDepRg { get; set; }

        public bool tdepId { get; set; }

        public bool tdepNome { get; set; }

        public bool tdepDtCadastro { get; set; }

        public bool tdepCpf { get; set; }

        public bool tdepRg { get; set; }


        public bool FoiNoGridLocacao { get; set; }

        public bool LoadFrmLoc { get; set; }

        public bool LoadFrmCadCliente { get; set; }

        public bool LoadFrmCadDep { get; set; }

        public bool LoadFrmCadCat { get; set; }

        public bool LoadFrmCadGen { get; set; }

        public bool LoadFrmDev { get; set; }

        public bool LoadFrmMenu { get; set; }

        public bool t0locdvd_Codigo01 { get; set; }

        public bool t0locDVD01 { get; set; }

        public bool t0locite_Valor01 { get; set; }

        public bool t0locId01 { get; set; }

        public bool t0locite_Status01 { get; set; }

        public bool t0locDtDevolucao01 { get; set; }

        public int tdvdGenDescricaoI { get; set; }

        public int tdvdAnoLancamentoI { get; set; }

        public int tdvdCodigoI { get; set; }

        public int tdvdDiretorI { get; set; }

        public int tdvdDtCadastroI { get; set; }

        public int tdvdDuracaoI { get; set; }

        public int tdvdEstrelasI { get; set; }

        public int tdvdImagemCensuraI { get; set; }

        public int tdvdNomeOrI { get; set; }

        public int tdvdNomePtI { get; set; }

        public int tdvdNumeroLocacoesI { get; set; }

        public int tdvdProdutoraI { get; set; }

        public int tdvdStatusI { get; set; }

        public bool tdvdcatId { get; set; }

        public int tdvdcatIdI { get; set; }

        public int t0locDtDevolucao0I { get; set; }

        public int t0locdvd_Id0I { get; set; }

        public int t0locite_Status0I { get; set; }

        public int t0locId0I { get; set; }

        public int t0locite_Id0I { get; set; }

        public int t0locite_Valor0I { get; set; }

        public int t0locDVD0I { get; set; }

        public int t0locdvd_Codigo0I { get; set; }

        public int tcliEmailI { get; set; }

        public int tcliBairroI { get; set; }

        public int tcliCidadeI { get; set; }

        public int tcliCPFI { get; set; }

        public int tcliDtCadastroI { get; set; }

        public int tcliDtNascimentoI { get; set; }

        public int tcliFoneII { get; set; }

        public int tcliFone2I { get; set; }

        public int tcliIdI { get; set; }

        public int tcliLogradouroI { get; set; }

        public int tcliNomeI { get; set; }

        public int tcliQtAlugadosI { get; set; }

        public int tlocAtrasosI { get; set; }

        public int tloccliIdI { get; set; }

        public int tlocDtLocacaoI { get; set; }

        public int tlocIdI { get; set; }

        public int tlocPagoI { get; set; }

        public int tlocClienteI { get; set; }

        public int tlocValorTotalI { get; set; }

        public int tcatDescricaoI { get; set; }

        public int tcatDtCadastroI { get; set; }

        public int tcatIdI { get; set; }

        public int tcatPrazoDevolucaoI { get; set; }

        public int tcatPrecoI { get; set; }

        public int t0locite_Valor01I { get; set; }

        public int t0locDVD01I { get; set; }

        public int t0locdvd_Codigo01I { get; set; }

        public int t0locId01I { get; set; }


        public int t0locDtDevolucao01I { get; set; }

        public int tgenDtCadastroI { get; set; }

        public int tgenDescricaoI { get; set; }

        public int tgenIdI { get; set; }

        public int t0dvdStatus0I { get; set; }

        public int t0dvdProdutora0I { get; set; }

        public int t0dvdNumeroLocacoes0I { get; set; }

        public int t0dvdNomePt0I { get; set; }

        public int t0dvdNomeOr0I { get; set; }

        public int t0dvdId0I { get; set; }

        public int t0dvdGenId0I { get; set; }

        public int t0dvdEstrelas0I { get; set; }

        public int t0dvdDuracao0I { get; set; }

        public int t0dvdDtCadastro0I { get; set; }

        public int t0dvdDiretor0I { get; set; }

        public int t0dvdCodigo0I { get; set; }

        public int t0dvdPrazoI { get; set; }

        public int t0dvdPrecoI { get; set; }

        public int t0dvdCensura0I { get; set; }

        public int t0dvdCatId0I { get; set; }

        public int t0dvdAnoLancamento0I { get; set; }

        public int t0cliBairro0I { get; set; }

        public int t0cliCidade0I { get; set; }

        public int t0cliCPF0I { get; set; }

        public int t0cliDtCadastro0I { get; set; }

        public int t0cliDtNascimento0I { get; set; }

        public int t0cliEmail0I { get; set; }

        public int t0cliFone0I { get; set; }

        public int t0cliFone20I { get; set; }

        public int t0cliId0I { get; set; }

        public int t0cliLogradouro0I { get; set; }

        public int t0cliQtAlugados0I { get; set; }

        public int tdepIdI { get; set; }

        public int tdepNomeI { get; set; }

        public int tdepDtCadastroI { get; set; }

        public int tdepRgI { get; set; }

        public int tcliDepNomeI { get; set; }

        public int tcliDepIdI { get; set; }

        public int tcliDepRgI { get; set; }

        public int tcliDepCpfI { get; set; }

        public int tcliDepDtCadastroI { get; set; }

        public int tdepCpfI { get; set; }

        public string xmlImagemGoogle { get; set; }

        public System.Drawing.Image FilmeImagem { get; set; }

        public string FilmeNome { get; set; }

        public string tSiteBusca01 { get; set; }

        public bool SimAPrimeiraVez { get; set; }

        public int CurrentUser_Nivel { get; set; }

        public string xmlSINOPSE_FIM { get; set; }

        public string xmlSINOPSE_INICIO { get; set; }

        public string xmlDURACAO_INICIO { get; set; }

        public string xmlSiteBusca01 { get; set; }

        public string xmlDURACAO_FIM { get; set; }

        public string xmlANO_INICIO { get; set; }

        public string xmlANO_FIM { get; set; }

        public string xmlGENERO_INICIO { get; set; }

        public string xmlGENERO_FIM { get; set; }

        public string xmlDIRECAO_INICIO { get; set; }

        public string xmlDIRECAO_FIM { get; set; }

        public string xmlESTUDIO_INICIO { get; set; }

        public string xmlESTUDIO_FIM { get; set; }

        public string xmlIMAGEM_INICIO { get; set; }

        public string xmlIMAGEM_FIM { get; set; }

        public string xmlSiteBusca02 { get; set; }

        public string xmlDURACAO_INICIO02 { get; set; }

        public string xmlDURACAO_FIM02 { get; set; }

        public string xmlANO_INICIO02 { get; set; }

        public string xmlANO_FIM02 { get; set; }

        public string xmlGENERO_INICIO02 { get; set; }

        public string xmlGENERO_FIM02 { get; set; }

        public string xmlDIRECAO_INICIO02 { get; set; }

        public string xmlDIRECAO_FIM02 { get; set; }

        public string xmlESTUDIO_INICIO02 { get; set; }

        public string xmlESTUDIO_FIM02 { get; set; }

        public string xmlIMAGEM_INICIO02 { get; set; }

        public string xmlIMAGEM_FIM02 { get; set; }

        public string xmlSINOPSE_INICIO02 { get; set; }

        public string xmlSINOPSE_FIM02 { get; set; }

        public int CurrentUserId { get; set; }

        public string CurrentUserLogin { get; set; }

        public System.Drawing.Image CurrentUserImage { get; set; }

        public string UrlCurrent { get; set; }

        public string xmlSiteBusca03 { get; set; }

        public string xmlDIRECAO { get; set; }

        public decimal xmlDURACAO { get; set; }

        public decimal xmlANO { get; set; }

        public string xmlESTUDIO { get; set; }

        public string xmlSINOPSE { get; set; }

        public string sqlDVD { get; set; }

        public string xmlDURACAO_INICIO03 { get; set; }

        public string xmlDURACAO_FIM03 { get; set; }

        public string xmlANO_INICIO03 { get; set; }

        public string xmlANO_FIM03 { get; set; }

        public string xmlGENERO_INICIO03 { get; set; }

        public string xmlGENERO_FIM03 { get; set; }

        public string xmlDIRECAO_FIM03 { get; set; }

        public string xmlDIRECAO_INICIO03 { get; set; }

        public string xmlESTUDIO_INICIO03 { get; set; }

        public string xmlESTUDIO_FIM03 { get; set; }

        public string xmlIMAGEM_INICIO03 { get; set; }

        public string xmlIMAGEM_FIM03 { get; set; }

        public string xmlSINOPSE_INICIO03 { get; set; }

        public string xmlSINOPSE_FIM03 { get; set; }

        public bool vbCondicao { get; set; }

        public bool vbImagemOuFilme { get; set; }

        public string sqlLOC { get; set; }

        public string sqlUSR { get; set; }

        public string sqlGEN { get; set; }

        public string sqlLIS { get; set; }

        public string sqlCAT { get; set; }

        public string sqlCLI { get; set; }

        public string sqlDEP { get; set; }

        public System.Drawing.Image cliFoto { get; set; }

        public System.Drawing.Image GenteFoto { get; set; }

        public bool Salvar { get; set; }

        public bool tlocAtrasos0 { get; set; }

        public bool tcliRg { get; set; }

        public int tcliRgI { get; set; }

        public bool tloccliRg { get; set; }

        public int tloccliRgI { get; set; }

        public int Conexao { get; set; }

        public bool tlocDep { get; set; }

        public bool tlocUsu { get; set; }

        public int tlocDepI { get; set; }

        public int tlocUsuI { get; set; }

        public string CurrentUserNome { get; set; }

        public int tcliDepDtNascimentoI { get; set; }

        public bool tcliDepDtNascimento { get; set; }

        public bool tdepDtNascimento { get; set; }

        public int tdepDtNascimentoI { get; set; }

        public bool usrLogin { get; set; }

        public bool usrNome { get; set; }

        public bool usrNivel { get; set; }

        public int usrLoginI { get; set; }

        public int usrNomeI { get; set; }

        public int usrNivelI { get; set; }

        public string xmlNOME_INICIO { get; set; }

        public string xmlNOME_FIM { get; set; }

        public string xmlNOMEOR_INICIO { get; set; }

        public string xmlNOMEOR_FIM { get; set; }

        public string xmlNOMEOR { get; set; }

        public bool tcliApelido { get; set; }

        public int tcliApelidoI { get; set; }

        public int tloccliApelidoI { get; set; }

        public bool tloccliApelido { get; set; }

        public int tlocStatusI { get; set; }
    }
}
