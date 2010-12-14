using XDEvolution.Classes;
namespace XDEvolution.Sistema
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        /// 
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label dvd_NumeroLocacoesLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            System.Windows.Forms.Label dvd_SinopseLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabMenu = new System.Windows.Forms.TabControl();
            this.tabHome = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtPesquisaLocacao = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudDeadline = new System.Windows.Forms.NumericUpDown();
            this.btnHistoricoLocacoes = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.locacaoDataGridView = new System.Windows.Forms.DataGridView();
            this.Atrasado = new System.Windows.Forms.DataGridViewImageColumn();
            this.loc_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasLocacaoCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem13 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem14 = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosDependenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.atendente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usr_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dependente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_Atrasos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_ValorTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_DtLocacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_Pago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasLocacao = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmlocId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocDtLocacao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocPago = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocAtrasos = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmloccliNome = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocValorTotal = new System.Windows.Forms.ToolStripMenuItem();
            this.dependenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.locacaoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rdbAtrasadas = new System.Windows.Forms.RadioButton();
            this.rdbTodas = new System.Windows.Forms.RadioButton();
            this.panCalendario = new System.Windows.Forms.Panel();
            this.lblDaHora = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabClientes = new System.Windows.Forms.TabPage();
            this.chbPesqAutoCli = new System.Windows.Forms.CheckBox();
            this.btnAltCli = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnDelCliente = new System.Windows.Forms.Button();
            this.btnAddCli = new System.Windows.Forms.Button();
            this.clienteDataGridView = new System.Windows.Forms.DataGridView();
            this.cli_Id0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsClienteCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.alterarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mostrarLocaçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cli_Apelido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_RG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_CPF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_DtNascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_QtAlugados = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Fone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Fone2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Logradouro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Bairro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Cidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCliente = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmcliId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliNome = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliFone = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliFone2 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliBairro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliDtNascimento = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliEmail = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliCidade = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliLogradouro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliCPF = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcliQtAlugados = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCliRg = new System.Windows.Forms.ToolStripMenuItem();
            this.apelidoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.cboPesquisaClientes = new System.Windows.Forms.ComboBox();
            this.txtPesquisaCliente = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.tabFilmes = new System.Windows.Forms.TabPage();
            this.chbPesqAutoFil = new System.Windows.Forms.CheckBox();
            this.btnReservar = new System.Windows.Forms.Button();
            this.btnAltFilme = new System.Windows.Forms.Button();
            this.btnDelFilme = new System.Windows.Forms.Button();
            this.btnAddFilme = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnOk2 = new System.Windows.Forms.Button();
            this.cboPesquisaFilmes = new System.Windows.Forms.ComboBox();
            this.txtPesquisaFilme = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dVDDataGridView = new System.Windows.Forms.DataGridView();
            this.dvd_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsFilmesCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.verDadosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.alterarToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.reservarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mostrarLocaçõesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dvd_Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_NomePt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_NomeOr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Censura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Estrelas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Produtora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cat_Id = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.categoriaBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.gen_Id = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.generoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dvd_Duracao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Diretor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_AnoLancamento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_NumeroLocacoes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_ImagemCensura = new System.Windows.Forms.DataGridViewImageColumn();
            this.dvd_ImagemEstrelas = new System.Windows.Forms.DataGridViewImageColumn();
            this.cmsColunasFilme = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmdvdCodigo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdNomePt = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdProdutora = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdDuracao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdDiretor = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdAnoLancamento = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdEstrelas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdNumeroLocacoes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdCatId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdNomeOr = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdGenDescricao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdImagemCensura = new System.Windows.Forms.ToolStripMenuItem();
            this.dVDBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panDetalhesDVD = new System.Windows.Forms.Panel();
            this.dvd_SinopseTextBox = new System.Windows.Forms.TextBox();
            this.dvd_NumeroLocacoesLabel1 = new System.Windows.Forms.Label();
            this.dvd_ImagemPictureBox = new System.Windows.Forms.PictureBox();
            this.tabViewFil = new System.Windows.Forms.TabPage();
            this.livFilmes = new System.Windows.Forms.ListView();
            this.cmsFilmeLiv = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.alterarToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.reservarToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mostrarLocaçõesToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.imlFilmesLargeIcon = new System.Windows.Forms.ImageList(this.components);
            this.imlSmallIcon = new System.Windows.Forms.ImageList(this.components);
            this.cmbEscolhaList = new System.Windows.Forms.ComboBox();
            this.elementHost2 = new System.Windows.Forms.Integration.ElementHost();
            this.pnlControleLista = new System.Windows.Forms.Panel();
            this.nudPg = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPgFim = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnProxima = new System.Windows.Forms.Button();
            this.conexão3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsMenuzinho = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addDeptoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.adicionarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adicionarFilmeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirMenuPricipalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.locacaotoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.logofftoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCliente = new System.Windows.Forms.Button();
            this.btnFilme = new System.Windows.Forms.Button();
            this.btnLocacao = new System.Windows.Forms.Button();
            this.nfiBandeja = new System.Windows.Forms.NotifyIcon(this.components);
            this.timerTour = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.livNivers = new System.Windows.Forms.ListView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fazerLogoffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minimizarParaBandejaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.encerrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblUser = new System.Windows.Forms.Label();
            this.pcbUser = new System.Windows.Forms.PictureBox();
            this.cadastrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gênerosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ffffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.gênerosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnsMenu = new System.Windows.Forms.MenuStrip();
            this.locaçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.locaçãoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesMaisAlugadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maisAlugadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maisVotadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topClientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.locaçõesAntigasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastrosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.dependentesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.gêneroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.ferramentasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvarConfiguracõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetarConfiguraçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.carregarMiniaturasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.avançadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scripitNoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conexãoBancoDeDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conexão1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conexão2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conexão4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backupERestauraçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuáriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastroDeUsuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.alterarSenhaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.sobreOXDevolution20ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.gênerosToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastroToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.filmesToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.cadastroToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCafilme = new System.Windows.Forms.Button();
            this.btnCadCliente = new System.Windows.Forms.Button();
            this.tmrDaHora = new System.Windows.Forms.Timer(this.components);
            this.bgwHora = new System.ComponentModel.BackgroundWorker();
            this.totFilmes = new System.Windows.Forms.ToolTip(this.components);
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.clienteTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
            this.categoriaTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.CategoriaTableAdapter();
            this.generoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.GeneroTableAdapter();
            this.locacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.dVDTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
            this.itemLocacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter();
            this.categoriaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.depCliTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter();
            dvd_NumeroLocacoesLabel = new System.Windows.Forms.Label();
            dvd_SinopseLabel = new System.Windows.Forms.Label();
            this.tabMenu.SuspendLayout();
            this.tabHome.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeadline)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.locacaoDataGridView)).BeginInit();
            this.cmsColunasLocacaoCell.SuspendLayout();
            this.cmsColunasLocacao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.locacaoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.panCalendario.SuspendLayout();
            this.tabClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteDataGridView)).BeginInit();
            this.cmsClienteCell.SuspendLayout();
            this.cmsColunasCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tabFilmes.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dVDDataGridView)).BeginInit();
            this.cmsFilmesCell.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.generoBindingSource)).BeginInit();
            this.cmsColunasFilme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingSource)).BeginInit();
            this.panDetalhesDVD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_ImagemPictureBox)).BeginInit();
            this.tabViewFil.SuspendLayout();
            this.cmsFilmeLiv.SuspendLayout();
            this.pnlControleLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPg)).BeginInit();
            this.cmsMenuzinho.SuspendLayout();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbUser)).BeginInit();
            this.mnsMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dvd_NumeroLocacoesLabel
            // 
            resources.ApplyResources(dvd_NumeroLocacoesLabel, "dvd_NumeroLocacoesLabel");
            dvd_NumeroLocacoesLabel.Name = "dvd_NumeroLocacoesLabel";
            // 
            // dvd_SinopseLabel
            // 
            resources.ApplyResources(dvd_SinopseLabel, "dvd_SinopseLabel");
            dvd_SinopseLabel.Name = "dvd_SinopseLabel";
            // 
            // tabMenu
            // 
            resources.ApplyResources(this.tabMenu, "tabMenu");
            this.tabMenu.Controls.Add(this.tabHome);
            this.tabMenu.Controls.Add(this.tabClientes);
            this.tabMenu.Controls.Add(this.tabFilmes);
            this.tabMenu.Controls.Add(this.tabViewFil);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.SelectedIndex = 0;
            // 
            // tabHome
            // 
            resources.ApplyResources(this.tabHome, "tabHome");
            this.tabHome.BackColor = System.Drawing.Color.White;
            this.tabHome.Controls.Add(this.groupBox5);
            this.tabHome.Controls.Add(this.groupBox4);
            this.tabHome.Controls.Add(this.btnHistoricoLocacoes);
            this.tabHome.Controls.Add(this.pictureBox1);
            this.tabHome.Controls.Add(this.locacaoDataGridView);
            this.tabHome.Controls.Add(this.groupBox3);
            this.tabHome.Controls.Add(this.panCalendario);
            this.tabHome.Controls.Add(this.panel2);
            this.tabHome.Name = "tabHome";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtPesquisaLocacao);
            resources.ApplyResources(this.groupBox5, "groupBox5");
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.TabStop = false;
            // 
            // txtPesquisaLocacao
            // 
            resources.ApplyResources(this.txtPesquisaLocacao, "txtPesquisaLocacao");
            this.txtPesquisaLocacao.Name = "txtPesquisaLocacao";
            this.txtPesquisaLocacao.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.nudDeadline);
            resources.ApplyResources(this.groupBox4, "groupBox4");
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // nudDeadline
            // 
            resources.ApplyResources(this.nudDeadline, "nudDeadline");
            this.nudDeadline.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudDeadline.Name = "nudDeadline";
            this.nudDeadline.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudDeadline.ValueChanged += new System.EventHandler(this.nudDeadline_ValueChanged);
            // 
            // btnHistoricoLocacoes
            // 
            resources.ApplyResources(this.btnHistoricoLocacoes, "btnHistoricoLocacoes");
            this.btnHistoricoLocacoes.Name = "btnHistoricoLocacoes";
            this.btnHistoricoLocacoes.UseVisualStyleBackColor = true;
            this.btnHistoricoLocacoes.Click += new System.EventHandler(this.locaçõesAntigasToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // locacaoDataGridView
            // 
            resources.ApplyResources(this.locacaoDataGridView, "locacaoDataGridView");
            this.locacaoDataGridView.AllowUserToAddRows = false;
            this.locacaoDataGridView.AllowUserToDeleteRows = false;
            this.locacaoDataGridView.AllowUserToOrderColumns = true;
            this.locacaoDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.locacaoDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.locacaoDataGridView.AutoGenerateColumns = false;
            this.locacaoDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.locacaoDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.locacaoDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.locacaoDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.locacaoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.locacaoDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Atrasado,
            this.loc_Id,
            this.atendente,
            this.usr_Id,
            this.dep_Id,
            this.cliente,
            this.Dependente,
            this.loc_Atrasos,
            this.cli_Id,
            this.loc_ValorTotal,
            this.loc_Status,
            this.loc_DtLocacao,
            this.loc_Pago});
            this.locacaoDataGridView.ContextMenuStrip = this.cmsColunasLocacao;
            this.locacaoDataGridView.DataSource = this.locacaoBindingSource;
            this.locacaoDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.locacaoDataGridView.MultiSelect = false;
            this.locacaoDataGridView.Name = "locacaoDataGridView";
            this.locacaoDataGridView.ReadOnly = true;
            this.locacaoDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.locacaoDataGridView.RowHeadersVisible = false;
            this.locacaoDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.locacaoDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.locacaoDataGridView.TabStop = false;
            this.ttpDicas.SetToolTip(this.locacaoDataGridView, resources.GetString("locacaoDataGridView.ToolTip"));
            this.locacaoDataGridView.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.locacaoDataGridView_CellContentDoubleClick_1);
            this.locacaoDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.locacaoDataGridView_CellContentDoubleClick_1);
            this.locacaoDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.locacaoDataGridView_ColumnDisplayIndexChanged);
            this.locacaoDataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.locacaoDataGridView_ColumnHeaderMouseClick);
            // 
            // Atrasado
            // 
            resources.ApplyResources(this.Atrasado, "Atrasado");
            this.Atrasado.Image = ((System.Drawing.Image)(resources.GetObject("Atrasado.Image")));
            this.Atrasado.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.Atrasado.Name = "Atrasado";
            this.Atrasado.ReadOnly = true;
            this.Atrasado.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // loc_Id
            // 
            this.loc_Id.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.loc_Id.DataPropertyName = "loc_Id";
            resources.ApplyResources(this.loc_Id, "loc_Id");
            this.loc_Id.Name = "loc_Id";
            this.loc_Id.ReadOnly = true;
            // 
            // cmsColunasLocacaoCell
            // 
            this.cmsColunasLocacaoCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem13,
            this.toolStripMenuItem14,
            this.verDadosClienteToolStripMenuItem,
            this.verDadosDependenteToolStripMenuItem});
            this.cmsColunasLocacaoCell.Name = "cmsColunasLocacao";
            resources.ApplyResources(this.cmsColunasLocacaoCell, "cmsColunasLocacaoCell");
            // 
            // toolStripMenuItem13
            // 
            resources.ApplyResources(this.toolStripMenuItem13, "toolStripMenuItem13");
            this.toolStripMenuItem13.Name = "toolStripMenuItem13";
            this.toolStripMenuItem13.Click += new System.EventHandler(this.tsmFazerDevolucao_Click);
            // 
            // toolStripMenuItem14
            // 
            resources.ApplyResources(this.toolStripMenuItem14, "toolStripMenuItem14");
            this.toolStripMenuItem14.Name = "toolStripMenuItem14";
            this.toolStripMenuItem14.Click += new System.EventHandler(this.toolStripMenuItem14_Click);
            // 
            // verDadosClienteToolStripMenuItem
            // 
            resources.ApplyResources(this.verDadosClienteToolStripMenuItem, "verDadosClienteToolStripMenuItem");
            this.verDadosClienteToolStripMenuItem.Name = "verDadosClienteToolStripMenuItem";
            this.verDadosClienteToolStripMenuItem.Click += new System.EventHandler(this.verDadosClienteToolStripMenuItem_Click);
            // 
            // verDadosDependenteToolStripMenuItem
            // 
            resources.ApplyResources(this.verDadosDependenteToolStripMenuItem, "verDadosDependenteToolStripMenuItem");
            this.verDadosDependenteToolStripMenuItem.Name = "verDadosDependenteToolStripMenuItem";
            this.verDadosDependenteToolStripMenuItem.Click += new System.EventHandler(this.verDadosDependenteToolStripMenuItem_Click);
            // 
            // atendente
            // 
            this.atendente.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.atendente.DataPropertyName = "atendente";
            resources.ApplyResources(this.atendente, "atendente");
            this.atendente.Name = "atendente";
            this.atendente.ReadOnly = true;
            // 
            // usr_Id
            // 
            this.usr_Id.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.usr_Id.DataPropertyName = "usr_Id";
            resources.ApplyResources(this.usr_Id, "usr_Id");
            this.usr_Id.Name = "usr_Id";
            this.usr_Id.ReadOnly = true;
            // 
            // dep_Id
            // 
            this.dep_Id.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.dep_Id.DataPropertyName = "dep_Id";
            resources.ApplyResources(this.dep_Id, "dep_Id");
            this.dep_Id.Name = "dep_Id";
            this.dep_Id.ReadOnly = true;
            // 
            // cliente
            // 
            this.cliente.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.cliente.DataPropertyName = "cliente";
            resources.ApplyResources(this.cliente, "cliente");
            this.cliente.Name = "cliente";
            this.cliente.ReadOnly = true;
            // 
            // Dependente
            // 
            this.Dependente.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.Dependente.DataPropertyName = "dependente";
            resources.ApplyResources(this.Dependente, "Dependente");
            this.Dependente.Name = "Dependente";
            this.Dependente.ReadOnly = true;
            // 
            // loc_Atrasos
            // 
            this.loc_Atrasos.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.loc_Atrasos.DataPropertyName = "loc_Atrasos";
            resources.ApplyResources(this.loc_Atrasos, "loc_Atrasos");
            this.loc_Atrasos.Name = "loc_Atrasos";
            this.loc_Atrasos.ReadOnly = true;
            // 
            // cli_Id
            // 
            this.cli_Id.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.cli_Id.DataPropertyName = "cli_Id";
            resources.ApplyResources(this.cli_Id, "cli_Id");
            this.cli_Id.Name = "cli_Id";
            this.cli_Id.ReadOnly = true;
            // 
            // loc_ValorTotal
            // 
            this.loc_ValorTotal.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.loc_ValorTotal.DataPropertyName = "loc_ValorTotal";
            resources.ApplyResources(this.loc_ValorTotal, "loc_ValorTotal");
            this.loc_ValorTotal.Name = "loc_ValorTotal";
            this.loc_ValorTotal.ReadOnly = true;
            // 
            // loc_Status
            // 
            this.loc_Status.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.loc_Status.DataPropertyName = "loc_Status";
            resources.ApplyResources(this.loc_Status, "loc_Status");
            this.loc_Status.Name = "loc_Status";
            this.loc_Status.ReadOnly = true;
            // 
            // loc_DtLocacao
            // 
            this.loc_DtLocacao.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.loc_DtLocacao.DataPropertyName = "loc_DtLocacao";
            resources.ApplyResources(this.loc_DtLocacao, "loc_DtLocacao");
            this.loc_DtLocacao.Name = "loc_DtLocacao";
            this.loc_DtLocacao.ReadOnly = true;
            // 
            // loc_Pago
            // 
            this.loc_Pago.ContextMenuStrip = this.cmsColunasLocacaoCell;
            this.loc_Pago.DataPropertyName = "loc_Pago";
            resources.ApplyResources(this.loc_Pago, "loc_Pago");
            this.loc_Pago.Name = "loc_Pago";
            this.loc_Pago.ReadOnly = true;
            // 
            // cmsColunasLocacao
            // 
            this.cmsColunasLocacao.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmlocId,
            this.tsmlocDtLocacao,
            this.tsmlocPago,
            this.tsmlocAtrasos,
            this.tsmloccliNome,
            this.tsmlocValorTotal,
            this.dependenteToolStripMenuItem,
            this.usuarioToolStripMenuItem,
            this.statusToolStripMenuItem});
            this.cmsColunasLocacao.Name = "cmsColunasLocacao";
            resources.ApplyResources(this.cmsColunasLocacao, "cmsColunasLocacao");
            // 
            // tsmlocId
            // 
            this.tsmlocId.Checked = true;
            this.tsmlocId.CheckOnClick = true;
            this.tsmlocId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocId.Name = "tsmlocId";
            resources.ApplyResources(this.tsmlocId, "tsmlocId");
            this.tsmlocId.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocDtLocacao
            // 
            this.tsmlocDtLocacao.Checked = true;
            this.tsmlocDtLocacao.CheckOnClick = true;
            this.tsmlocDtLocacao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocDtLocacao.Name = "tsmlocDtLocacao";
            resources.ApplyResources(this.tsmlocDtLocacao, "tsmlocDtLocacao");
            this.tsmlocDtLocacao.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocPago
            // 
            this.tsmlocPago.Checked = true;
            this.tsmlocPago.CheckOnClick = true;
            this.tsmlocPago.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocPago.Name = "tsmlocPago";
            resources.ApplyResources(this.tsmlocPago, "tsmlocPago");
            this.tsmlocPago.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocAtrasos
            // 
            this.tsmlocAtrasos.Checked = true;
            this.tsmlocAtrasos.CheckOnClick = true;
            this.tsmlocAtrasos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocAtrasos.Name = "tsmlocAtrasos";
            resources.ApplyResources(this.tsmlocAtrasos, "tsmlocAtrasos");
            this.tsmlocAtrasos.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmloccliNome
            // 
            this.tsmloccliNome.Checked = true;
            this.tsmloccliNome.CheckOnClick = true;
            this.tsmloccliNome.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmloccliNome.Name = "tsmloccliNome";
            resources.ApplyResources(this.tsmloccliNome, "tsmloccliNome");
            this.tsmloccliNome.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocValorTotal
            // 
            this.tsmlocValorTotal.Checked = true;
            this.tsmlocValorTotal.CheckOnClick = true;
            this.tsmlocValorTotal.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocValorTotal.Name = "tsmlocValorTotal";
            resources.ApplyResources(this.tsmlocValorTotal, "tsmlocValorTotal");
            this.tsmlocValorTotal.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // dependenteToolStripMenuItem
            // 
            this.dependenteToolStripMenuItem.CheckOnClick = true;
            this.dependenteToolStripMenuItem.Name = "dependenteToolStripMenuItem";
            resources.ApplyResources(this.dependenteToolStripMenuItem, "dependenteToolStripMenuItem");
            this.dependenteToolStripMenuItem.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // usuarioToolStripMenuItem
            // 
            this.usuarioToolStripMenuItem.CheckOnClick = true;
            this.usuarioToolStripMenuItem.Name = "usuarioToolStripMenuItem";
            resources.ApplyResources(this.usuarioToolStripMenuItem, "usuarioToolStripMenuItem");
            this.usuarioToolStripMenuItem.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // statusToolStripMenuItem
            // 
            this.statusToolStripMenuItem.Checked = true;
            this.statusToolStripMenuItem.CheckOnClick = true;
            this.statusToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.statusToolStripMenuItem.Name = "statusToolStripMenuItem";
            resources.ApplyResources(this.statusToolStripMenuItem, "statusToolStripMenuItem");
            this.statusToolStripMenuItem.Click += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // locacaoBindingSource
            // 
            this.locacaoBindingSource.DataMember = "Locacao";
            this.locacaoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBox3
            // 
            resources.ApplyResources(this.groupBox3, "groupBox3");
            this.groupBox3.Controls.Add(this.rdbAtrasadas);
            this.groupBox3.Controls.Add(this.rdbTodas);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.TabStop = false;
            // 
            // rdbAtrasadas
            // 
            resources.ApplyResources(this.rdbAtrasadas, "rdbAtrasadas");
            this.rdbAtrasadas.Name = "rdbAtrasadas";
            this.ttpDicas.SetToolTip(this.rdbAtrasadas, resources.GetString("rdbAtrasadas.ToolTip"));
            this.rdbAtrasadas.UseVisualStyleBackColor = true;
            this.rdbAtrasadas.CheckedChanged += new System.EventHandler(this.rdbAtrasadas_CheckedChanged);
            // 
            // rdbTodas
            // 
            resources.ApplyResources(this.rdbTodas, "rdbTodas");
            this.rdbTodas.Checked = true;
            this.rdbTodas.Name = "rdbTodas";
            this.rdbTodas.TabStop = true;
            this.ttpDicas.SetToolTip(this.rdbTodas, resources.GetString("rdbTodas.ToolTip"));
            this.rdbTodas.UseVisualStyleBackColor = true;
            this.rdbTodas.CheckedChanged += new System.EventHandler(this.rdbTodas_CheckedChanged);
            // 
            // panCalendario
            // 
            resources.ApplyResources(this.panCalendario, "panCalendario");
            this.panCalendario.BackColor = System.Drawing.Color.Black;
            this.panCalendario.Controls.Add(this.lblDaHora);
            this.panCalendario.Controls.Add(this.monthCalendar1);
            this.panCalendario.Name = "panCalendario";
            // 
            // lblDaHora
            // 
            this.lblDaHora.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.lblDaHora, "lblDaHora");
            this.lblDaHora.ForeColor = System.Drawing.Color.Silver;
            this.lblDaHora.Name = "lblDaHora";
            this.lblDaHora.TextChanged += new System.EventHandler(this.lblDaHora_TextChanged);
            // 
            // monthCalendar1
            // 
            resources.ApplyResources(this.monthCalendar1, "monthCalendar1");
            this.monthCalendar1.MaxDate = new System.DateTime(2099, 12, 31, 0, 0, 0, 0);
            this.monthCalendar1.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.monthCalendar1.Name = "monthCalendar1";
            this.ttpDicas.SetToolTip(this.monthCalendar1, resources.GetString("monthCalendar1.ToolTip"));
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // tabClientes
            // 
            resources.ApplyResources(this.tabClientes, "tabClientes");
            this.tabClientes.BackColor = System.Drawing.Color.White;
            this.tabClientes.Controls.Add(this.chbPesqAutoCli);
            this.tabClientes.Controls.Add(this.btnAltCli);
            this.tabClientes.Controls.Add(this.pictureBox3);
            this.tabClientes.Controls.Add(this.btnDelCliente);
            this.tabClientes.Controls.Add(this.btnAddCli);
            this.tabClientes.Controls.Add(this.clienteDataGridView);
            this.tabClientes.Controls.Add(this.groupBox2);
            this.tabClientes.Controls.Add(this.panel4);
            this.tabClientes.Name = "tabClientes";
            // 
            // chbPesqAutoCli
            // 
            resources.ApplyResources(this.chbPesqAutoCli, "chbPesqAutoCli");
            this.chbPesqAutoCli.Name = "chbPesqAutoCli";
            this.chbPesqAutoCli.UseVisualStyleBackColor = true;
            this.chbPesqAutoCli.CheckedChanged += new System.EventHandler(this.chbPesqAutoCli_CheckedChanged);
            // 
            // btnAltCli
            // 
            resources.ApplyResources(this.btnAltCli, "btnAltCli");
            this.btnAltCli.BackColor = System.Drawing.Color.White;
            this.btnAltCli.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAltCli.FlatAppearance.BorderSize = 0;
            this.btnAltCli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAltCli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAltCli.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAltCli.Name = "btnAltCli";
            this.ttpDicas.SetToolTip(this.btnAltCli, resources.GetString("btnAltCli.ToolTip"));
            this.btnAltCli.UseVisualStyleBackColor = false;
            this.btnAltCli.Click += new System.EventHandler(this.btnAltCli_Click);
            this.btnAltCli.MouseEnter += new System.EventHandler(this.btnAltCli_MouseEnter);
            this.btnAltCli.MouseLeave += new System.EventHandler(this.btnAltCli_MouseLeave);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.pictureBox3, "pictureBox3");
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.TabStop = false;
            // 
            // btnDelCliente
            // 
            resources.ApplyResources(this.btnDelCliente, "btnDelCliente");
            this.btnDelCliente.BackColor = System.Drawing.Color.White;
            this.btnDelCliente.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnDelCliente.FlatAppearance.BorderSize = 0;
            this.btnDelCliente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDelCliente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDelCliente.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDelCliente.Name = "btnDelCliente";
            this.ttpDicas.SetToolTip(this.btnDelCliente, resources.GetString("btnDelCliente.ToolTip"));
            this.btnDelCliente.UseVisualStyleBackColor = false;
            this.btnDelCliente.Click += new System.EventHandler(this.btnDelCliente_Click);
            this.btnDelCliente.MouseEnter += new System.EventHandler(this.btnDelCliente_MouseEnter);
            this.btnDelCliente.MouseLeave += new System.EventHandler(this.btnDelCliente_MouseLeave);
            // 
            // btnAddCli
            // 
            resources.ApplyResources(this.btnAddCli, "btnAddCli");
            this.btnAddCli.BackColor = System.Drawing.Color.White;
            this.btnAddCli.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddCli.FlatAppearance.BorderSize = 0;
            this.btnAddCli.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAddCli.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAddCli.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddCli.Name = "btnAddCli";
            this.ttpDicas.SetToolTip(this.btnAddCli, resources.GetString("btnAddCli.ToolTip"));
            this.btnAddCli.UseVisualStyleBackColor = false;
            this.btnAddCli.Click += new System.EventHandler(this.btnAddCli_Click);
            this.btnAddCli.MouseEnter += new System.EventHandler(this.btnAddCli_MouseEnter);
            this.btnAddCli.MouseLeave += new System.EventHandler(this.btnAddCli_MouseLeave);
            // 
            // clienteDataGridView
            // 
            resources.ApplyResources(this.clienteDataGridView, "clienteDataGridView");
            this.clienteDataGridView.AllowUserToAddRows = false;
            this.clienteDataGridView.AllowUserToDeleteRows = false;
            this.clienteDataGridView.AllowUserToOrderColumns = true;
            this.clienteDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.AliceBlue;
            this.clienteDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.clienteDataGridView.AutoGenerateColumns = false;
            this.clienteDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.clienteDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clienteDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.clienteDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.clienteDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.clienteDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cli_Id0,
            this.cli_Apelido,
            this.cli_RG,
            this.cli_Nome,
            this.cli_CPF,
            this.cli_DtNascimento,
            this.cli_QtAlugados,
            this.cli_Email,
            this.cli_Fone,
            this.cli_Fone2,
            this.cli_Logradouro,
            this.cli_Bairro,
            this.cli_Cidade,
            this.cli_DtCadastro});
            this.clienteDataGridView.ContextMenuStrip = this.cmsColunasCliente;
            this.clienteDataGridView.DataSource = this.clienteBindingSource;
            this.clienteDataGridView.GridColor = System.Drawing.Color.CornflowerBlue;
            this.clienteDataGridView.MultiSelect = false;
            this.clienteDataGridView.Name = "clienteDataGridView";
            this.clienteDataGridView.ReadOnly = true;
            this.clienteDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.clienteDataGridView.RowHeadersVisible = false;
            this.clienteDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.MenuHighlight;
            this.clienteDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.clienteDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ttpDicas.SetToolTip(this.clienteDataGridView, resources.GetString("clienteDataGridView.ToolTip"));
            this.clienteDataGridView.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.clienteDataGridView_CellContentDoubleClick);
            this.clienteDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.locacaoDataGridView_ColumnDisplayIndexChanged);
            // 
            // cli_Id0
            // 
            this.cli_Id0.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Id0.DataPropertyName = "cli_Id";
            resources.ApplyResources(this.cli_Id0, "cli_Id0");
            this.cli_Id0.Name = "cli_Id0";
            this.cli_Id0.ReadOnly = true;
            // 
            // cmsClienteCell
            // 
            this.cmsClienteCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verDadosToolStripMenuItem,
            this.alterarToolStripMenuItem,
            this.novoToolStripMenuItem,
            this.excluirToolStripMenuItem,
            this.mostrarLocaçõesToolStripMenuItem});
            this.cmsClienteCell.Name = "cmsClienteCell";
            resources.ApplyResources(this.cmsClienteCell, "cmsClienteCell");
            // 
            // verDadosToolStripMenuItem
            // 
            resources.ApplyResources(this.verDadosToolStripMenuItem, "verDadosToolStripMenuItem");
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // alterarToolStripMenuItem
            // 
            resources.ApplyResources(this.alterarToolStripMenuItem, "alterarToolStripMenuItem");
            this.alterarToolStripMenuItem.Name = "alterarToolStripMenuItem";
            this.alterarToolStripMenuItem.Click += new System.EventHandler(this.btnAltCli_Click);
            // 
            // novoToolStripMenuItem
            // 
            resources.ApplyResources(this.novoToolStripMenuItem, "novoToolStripMenuItem");
            this.novoToolStripMenuItem.Name = "novoToolStripMenuItem";
            this.novoToolStripMenuItem.Click += new System.EventHandler(this.btnAddCli_Click);
            // 
            // excluirToolStripMenuItem
            // 
            resources.ApplyResources(this.excluirToolStripMenuItem, "excluirToolStripMenuItem");
            this.excluirToolStripMenuItem.Name = "excluirToolStripMenuItem";
            this.excluirToolStripMenuItem.Click += new System.EventHandler(this.btnDelCliente_Click);
            // 
            // mostrarLocaçõesToolStripMenuItem
            // 
            resources.ApplyResources(this.mostrarLocaçõesToolStripMenuItem, "mostrarLocaçõesToolStripMenuItem");
            this.mostrarLocaçõesToolStripMenuItem.Name = "mostrarLocaçõesToolStripMenuItem";
            this.mostrarLocaçõesToolStripMenuItem.Click += new System.EventHandler(this.mostrarLocaçõesToolStripMenuItem_Click);
            // 
            // cli_Apelido
            // 
            this.cli_Apelido.DataPropertyName = "cli_Apelido";
            resources.ApplyResources(this.cli_Apelido, "cli_Apelido");
            this.cli_Apelido.Name = "cli_Apelido";
            this.cli_Apelido.ReadOnly = true;
            // 
            // cli_RG
            // 
            this.cli_RG.ContextMenuStrip = this.cmsClienteCell;
            this.cli_RG.DataPropertyName = "cli_RG";
            resources.ApplyResources(this.cli_RG, "cli_RG");
            this.cli_RG.Name = "cli_RG";
            this.cli_RG.ReadOnly = true;
            // 
            // cli_Nome
            // 
            this.cli_Nome.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Nome.DataPropertyName = "cli_Nome";
            resources.ApplyResources(this.cli_Nome, "cli_Nome");
            this.cli_Nome.Name = "cli_Nome";
            this.cli_Nome.ReadOnly = true;
            // 
            // cli_CPF
            // 
            this.cli_CPF.ContextMenuStrip = this.cmsClienteCell;
            this.cli_CPF.DataPropertyName = "cli_CPF";
            resources.ApplyResources(this.cli_CPF, "cli_CPF");
            this.cli_CPF.Name = "cli_CPF";
            this.cli_CPF.ReadOnly = true;
            // 
            // cli_DtNascimento
            // 
            this.cli_DtNascimento.ContextMenuStrip = this.cmsClienteCell;
            this.cli_DtNascimento.DataPropertyName = "cli_DtNascimento";
            resources.ApplyResources(this.cli_DtNascimento, "cli_DtNascimento");
            this.cli_DtNascimento.Name = "cli_DtNascimento";
            this.cli_DtNascimento.ReadOnly = true;
            // 
            // cli_QtAlugados
            // 
            this.cli_QtAlugados.ContextMenuStrip = this.cmsClienteCell;
            this.cli_QtAlugados.DataPropertyName = "cli_QtAlugados";
            resources.ApplyResources(this.cli_QtAlugados, "cli_QtAlugados");
            this.cli_QtAlugados.Name = "cli_QtAlugados";
            this.cli_QtAlugados.ReadOnly = true;
            // 
            // cli_Email
            // 
            this.cli_Email.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Email.DataPropertyName = "cli_Email";
            resources.ApplyResources(this.cli_Email, "cli_Email");
            this.cli_Email.Name = "cli_Email";
            this.cli_Email.ReadOnly = true;
            // 
            // cli_Fone
            // 
            this.cli_Fone.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Fone.DataPropertyName = "cli_Fone";
            resources.ApplyResources(this.cli_Fone, "cli_Fone");
            this.cli_Fone.Name = "cli_Fone";
            this.cli_Fone.ReadOnly = true;
            // 
            // cli_Fone2
            // 
            this.cli_Fone2.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Fone2.DataPropertyName = "cli_Fone2";
            resources.ApplyResources(this.cli_Fone2, "cli_Fone2");
            this.cli_Fone2.Name = "cli_Fone2";
            this.cli_Fone2.ReadOnly = true;
            // 
            // cli_Logradouro
            // 
            this.cli_Logradouro.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Logradouro.DataPropertyName = "cli_Logradouro";
            resources.ApplyResources(this.cli_Logradouro, "cli_Logradouro");
            this.cli_Logradouro.Name = "cli_Logradouro";
            this.cli_Logradouro.ReadOnly = true;
            // 
            // cli_Bairro
            // 
            this.cli_Bairro.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Bairro.DataPropertyName = "cli_Bairro";
            resources.ApplyResources(this.cli_Bairro, "cli_Bairro");
            this.cli_Bairro.Name = "cli_Bairro";
            this.cli_Bairro.ReadOnly = true;
            // 
            // cli_Cidade
            // 
            this.cli_Cidade.ContextMenuStrip = this.cmsClienteCell;
            this.cli_Cidade.DataPropertyName = "cli_Cidade";
            resources.ApplyResources(this.cli_Cidade, "cli_Cidade");
            this.cli_Cidade.Name = "cli_Cidade";
            this.cli_Cidade.ReadOnly = true;
            // 
            // cli_DtCadastro
            // 
            this.cli_DtCadastro.ContextMenuStrip = this.cmsClienteCell;
            this.cli_DtCadastro.DataPropertyName = "cli_DtCadastro";
            resources.ApplyResources(this.cli_DtCadastro, "cli_DtCadastro");
            this.cli_DtCadastro.Name = "cli_DtCadastro";
            this.cli_DtCadastro.ReadOnly = true;
            // 
            // cmsColunasCliente
            // 
            this.cmsColunasCliente.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmcliId,
            this.tsmcliNome,
            this.tsmcliFone,
            this.tsmcliFone2,
            this.tsmcliBairro,
            this.tsmcliDtNascimento,
            this.tsmcliEmail,
            this.tsmcliCidade,
            this.tsmcliLogradouro,
            this.tsmcliDtCadastro,
            this.tsmcliCPF,
            this.tsmcliQtAlugados,
            this.tsmCliRg,
            this.apelidoToolStripMenuItem});
            this.cmsColunasCliente.Name = "cmsColunas";
            resources.ApplyResources(this.cmsColunasCliente, "cmsColunasCliente");
            // 
            // tsmcliId
            // 
            this.tsmcliId.CheckOnClick = true;
            this.tsmcliId.Name = "tsmcliId";
            resources.ApplyResources(this.tsmcliId, "tsmcliId");
            this.tsmcliId.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliNome
            // 
            this.tsmcliNome.CheckOnClick = true;
            this.tsmcliNome.Name = "tsmcliNome";
            resources.ApplyResources(this.tsmcliNome, "tsmcliNome");
            this.tsmcliNome.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliFone
            // 
            this.tsmcliFone.CheckOnClick = true;
            this.tsmcliFone.Name = "tsmcliFone";
            resources.ApplyResources(this.tsmcliFone, "tsmcliFone");
            this.tsmcliFone.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliFone2
            // 
            this.tsmcliFone2.CheckOnClick = true;
            this.tsmcliFone2.Name = "tsmcliFone2";
            resources.ApplyResources(this.tsmcliFone2, "tsmcliFone2");
            this.tsmcliFone2.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliBairro
            // 
            this.tsmcliBairro.CheckOnClick = true;
            this.tsmcliBairro.Name = "tsmcliBairro";
            resources.ApplyResources(this.tsmcliBairro, "tsmcliBairro");
            this.tsmcliBairro.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliDtNascimento
            // 
            this.tsmcliDtNascimento.CheckOnClick = true;
            this.tsmcliDtNascimento.Name = "tsmcliDtNascimento";
            resources.ApplyResources(this.tsmcliDtNascimento, "tsmcliDtNascimento");
            this.tsmcliDtNascimento.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliEmail
            // 
            this.tsmcliEmail.CheckOnClick = true;
            this.tsmcliEmail.Name = "tsmcliEmail";
            resources.ApplyResources(this.tsmcliEmail, "tsmcliEmail");
            this.tsmcliEmail.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliCidade
            // 
            this.tsmcliCidade.CheckOnClick = true;
            this.tsmcliCidade.Name = "tsmcliCidade";
            resources.ApplyResources(this.tsmcliCidade, "tsmcliCidade");
            this.tsmcliCidade.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliLogradouro
            // 
            this.tsmcliLogradouro.CheckOnClick = true;
            this.tsmcliLogradouro.Name = "tsmcliLogradouro";
            resources.ApplyResources(this.tsmcliLogradouro, "tsmcliLogradouro");
            this.tsmcliLogradouro.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliDtCadastro
            // 
            this.tsmcliDtCadastro.CheckOnClick = true;
            this.tsmcliDtCadastro.Name = "tsmcliDtCadastro";
            resources.ApplyResources(this.tsmcliDtCadastro, "tsmcliDtCadastro");
            this.tsmcliDtCadastro.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliCPF
            // 
            this.tsmcliCPF.CheckOnClick = true;
            this.tsmcliCPF.Name = "tsmcliCPF";
            resources.ApplyResources(this.tsmcliCPF, "tsmcliCPF");
            this.tsmcliCPF.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliQtAlugados
            // 
            this.tsmcliQtAlugados.CheckOnClick = true;
            this.tsmcliQtAlugados.Name = "tsmcliQtAlugados";
            resources.ApplyResources(this.tsmcliQtAlugados, "tsmcliQtAlugados");
            this.tsmcliQtAlugados.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmCliRg
            // 
            this.tsmCliRg.Checked = true;
            this.tsmCliRg.CheckOnClick = true;
            this.tsmCliRg.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmCliRg.Name = "tsmCliRg";
            resources.ApplyResources(this.tsmCliRg, "tsmCliRg");
            this.tsmCliRg.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // apelidoToolStripMenuItem
            // 
            this.apelidoToolStripMenuItem.Checked = true;
            this.apelidoToolStripMenuItem.CheckOnClick = true;
            this.apelidoToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.apelidoToolStripMenuItem.Name = "apelidoToolStripMenuItem";
            resources.ApplyResources(this.apelidoToolStripMenuItem, "apelidoToolStripMenuItem");
            this.apelidoToolStripMenuItem.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // clienteBindingSource
            // 
            this.clienteBindingSource.DataMember = "Cliente";
            this.clienteBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // groupBox2
            // 
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Controls.Add(this.btnOk);
            this.groupBox2.Controls.Add(this.cboPesquisaClientes);
            this.groupBox2.Controls.Add(this.txtPesquisaCliente);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // btnOk
            // 
            resources.ApplyResources(this.btnOk, "btnOk");
            this.btnOk.Name = "btnOk";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // cboPesquisaClientes
            // 
            resources.ApplyResources(this.cboPesquisaClientes, "cboPesquisaClientes");
            this.cboPesquisaClientes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPesquisaClientes.FormattingEnabled = true;
            this.cboPesquisaClientes.Items.AddRange(new object[] {
            resources.GetString("cboPesquisaClientes.Items"),
            resources.GetString("cboPesquisaClientes.Items1"),
            resources.GetString("cboPesquisaClientes.Items2"),
            resources.GetString("cboPesquisaClientes.Items3"),
            resources.GetString("cboPesquisaClientes.Items4"),
            resources.GetString("cboPesquisaClientes.Items5"),
            resources.GetString("cboPesquisaClientes.Items6"),
            resources.GetString("cboPesquisaClientes.Items7"),
            resources.GetString("cboPesquisaClientes.Items8"),
            resources.GetString("cboPesquisaClientes.Items9"),
            resources.GetString("cboPesquisaClientes.Items10")});
            this.cboPesquisaClientes.Name = "cboPesquisaClientes";
            this.ttpDicas.SetToolTip(this.cboPesquisaClientes, resources.GetString("cboPesquisaClientes.ToolTip"));
            this.cboPesquisaClientes.SelectedIndexChanged += new System.EventHandler(this.cboPesquisaClientes_SelectedIndexChanged);
            // 
            // txtPesquisaCliente
            // 
            resources.ApplyResources(this.txtPesquisaCliente, "txtPesquisaCliente");
            this.txtPesquisaCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPesquisaCliente.Name = "txtPesquisaCliente";
            this.ttpDicas.SetToolTip(this.txtPesquisaCliente, resources.GetString("txtPesquisaCliente.ToolTip"));
            this.txtPesquisaCliente.TextChanged += new System.EventHandler(this.txtPesquisaCliente_TextChanged);
            this.txtPesquisaCliente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPesquisaCliente_KeyPress);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Name = "panel4";
            // 
            // tabFilmes
            // 
            resources.ApplyResources(this.tabFilmes, "tabFilmes");
            this.tabFilmes.BackColor = System.Drawing.Color.White;
            this.tabFilmes.Controls.Add(this.chbPesqAutoFil);
            this.tabFilmes.Controls.Add(this.btnReservar);
            this.tabFilmes.Controls.Add(this.btnAltFilme);
            this.tabFilmes.Controls.Add(this.btnDelFilme);
            this.tabFilmes.Controls.Add(this.btnAddFilme);
            this.tabFilmes.Controls.Add(this.groupBox1);
            this.tabFilmes.Controls.Add(this.pictureBox2);
            this.tabFilmes.Controls.Add(this.panel3);
            this.tabFilmes.Controls.Add(this.dVDDataGridView);
            this.tabFilmes.Controls.Add(this.panDetalhesDVD);
            this.tabFilmes.Name = "tabFilmes";
            // 
            // chbPesqAutoFil
            // 
            resources.ApplyResources(this.chbPesqAutoFil, "chbPesqAutoFil");
            this.chbPesqAutoFil.Name = "chbPesqAutoFil";
            this.chbPesqAutoFil.UseVisualStyleBackColor = true;
            this.chbPesqAutoFil.CheckedChanged += new System.EventHandler(this.chbPesqAutoFil_CheckedChanged);
            // 
            // btnReservar
            // 
            resources.ApplyResources(this.btnReservar, "btnReservar");
            this.btnReservar.Name = "btnReservar";
            this.ttpDicas.SetToolTip(this.btnReservar, resources.GetString("btnReservar.ToolTip"));
            this.btnReservar.UseVisualStyleBackColor = true;
            this.btnReservar.Click += new System.EventHandler(this.btnReservar_Click);
            // 
            // btnAltFilme
            // 
            resources.ApplyResources(this.btnAltFilme, "btnAltFilme");
            this.btnAltFilme.BackColor = System.Drawing.Color.White;
            this.btnAltFilme.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAltFilme.FlatAppearance.BorderSize = 0;
            this.btnAltFilme.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAltFilme.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAltFilme.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAltFilme.Name = "btnAltFilme";
            this.ttpDicas.SetToolTip(this.btnAltFilme, resources.GetString("btnAltFilme.ToolTip"));
            this.btnAltFilme.UseVisualStyleBackColor = false;
            this.btnAltFilme.Click += new System.EventHandler(this.btnAltFilme_Click);
            this.btnAltFilme.MouseEnter += new System.EventHandler(this.btnAltFilme_MouseEnter);
            this.btnAltFilme.MouseLeave += new System.EventHandler(this.btnAltFilme_MouseLeave);
            // 
            // btnDelFilme
            // 
            resources.ApplyResources(this.btnDelFilme, "btnDelFilme");
            this.btnDelFilme.BackColor = System.Drawing.Color.White;
            this.btnDelFilme.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnDelFilme.FlatAppearance.BorderSize = 0;
            this.btnDelFilme.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDelFilme.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDelFilme.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDelFilme.Name = "btnDelFilme";
            this.ttpDicas.SetToolTip(this.btnDelFilme, resources.GetString("btnDelFilme.ToolTip"));
            this.btnDelFilme.UseVisualStyleBackColor = false;
            this.btnDelFilme.Click += new System.EventHandler(this.btnDelFilme_Click);
            this.btnDelFilme.MouseEnter += new System.EventHandler(this.btnDelFilme_MouseEnter);
            this.btnDelFilme.MouseLeave += new System.EventHandler(this.btnDelFilme_MouseLeave);
            // 
            // btnAddFilme
            // 
            resources.ApplyResources(this.btnAddFilme, "btnAddFilme");
            this.btnAddFilme.BackColor = System.Drawing.Color.White;
            this.btnAddFilme.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddFilme.FlatAppearance.BorderSize = 0;
            this.btnAddFilme.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAddFilme.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAddFilme.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddFilme.Name = "btnAddFilme";
            this.ttpDicas.SetToolTip(this.btnAddFilme, resources.GetString("btnAddFilme.ToolTip"));
            this.btnAddFilme.UseVisualStyleBackColor = false;
            this.btnAddFilme.Click += new System.EventHandler(this.btnAddFilme_Click);
            this.btnAddFilme.MouseEnter += new System.EventHandler(this.btnAddFilme_MouseEnter);
            this.btnAddFilme.MouseLeave += new System.EventHandler(this.btnAddFilme_MouseLeave);
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.btnOk2);
            this.groupBox1.Controls.Add(this.cboPesquisaFilmes);
            this.groupBox1.Controls.Add(this.txtPesquisaFilme);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // btnOk2
            // 
            resources.ApplyResources(this.btnOk2, "btnOk2");
            this.btnOk2.Name = "btnOk2";
            this.btnOk2.UseVisualStyleBackColor = true;
            this.btnOk2.Click += new System.EventHandler(this.btnOk2_Click);
            // 
            // cboPesquisaFilmes
            // 
            resources.ApplyResources(this.cboPesquisaFilmes, "cboPesquisaFilmes");
            this.cboPesquisaFilmes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPesquisaFilmes.FormattingEnabled = true;
            this.cboPesquisaFilmes.Items.AddRange(new object[] {
            resources.GetString("cboPesquisaFilmes.Items"),
            resources.GetString("cboPesquisaFilmes.Items1"),
            resources.GetString("cboPesquisaFilmes.Items2"),
            resources.GetString("cboPesquisaFilmes.Items3"),
            resources.GetString("cboPesquisaFilmes.Items4"),
            resources.GetString("cboPesquisaFilmes.Items5"),
            resources.GetString("cboPesquisaFilmes.Items6"),
            resources.GetString("cboPesquisaFilmes.Items7"),
            resources.GetString("cboPesquisaFilmes.Items8"),
            resources.GetString("cboPesquisaFilmes.Items9"),
            resources.GetString("cboPesquisaFilmes.Items10"),
            resources.GetString("cboPesquisaFilmes.Items11"),
            resources.GetString("cboPesquisaFilmes.Items12"),
            resources.GetString("cboPesquisaFilmes.Items13")});
            this.cboPesquisaFilmes.Name = "cboPesquisaFilmes";
            this.ttpDicas.SetToolTip(this.cboPesquisaFilmes, resources.GetString("cboPesquisaFilmes.ToolTip"));
            this.cboPesquisaFilmes.SelectedIndexChanged += new System.EventHandler(this.cboPesquisaFilmes_SelectedIndexChanged);
            // 
            // txtPesquisaFilme
            // 
            this.txtPesquisaFilme.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            resources.ApplyResources(this.txtPesquisaFilme, "txtPesquisaFilme");
            this.txtPesquisaFilme.Name = "txtPesquisaFilme";
            this.ttpDicas.SetToolTip(this.txtPesquisaFilme, resources.GetString("txtPesquisaFilme.ToolTip"));
            this.txtPesquisaFilme.TextChanged += new System.EventHandler(this.txtNomeFilme_TextChanged);
            this.txtPesquisaFilme.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPesquisaFilme_KeyPress);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.pictureBox2, "pictureBox2");
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
            // 
            // dVDDataGridView
            // 
            resources.ApplyResources(this.dVDDataGridView, "dVDDataGridView");
            this.dVDDataGridView.AccessibleRole = System.Windows.Forms.AccessibleRole.Cell;
            this.dVDDataGridView.AllowUserToAddRows = false;
            this.dVDDataGridView.AllowUserToDeleteRows = false;
            this.dVDDataGridView.AllowUserToOrderColumns = true;
            this.dVDDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dVDDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dVDDataGridView.AutoGenerateColumns = false;
            this.dVDDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dVDDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dVDDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dVDDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dVDDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dVDDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dvd_Id,
            this.dvd_Codigo,
            this.dvd_NomePt,
            this.dvd_NomeOr,
            this.dvd_Censura,
            this.dvd_Estrelas,
            this.dvd_Produtora,
            this.cat_Id,
            this.gen_Id,
            this.dvd_Duracao,
            this.dvd_Diretor,
            this.dvd_AnoLancamento,
            this.dvd_Status,
            this.dvd_NumeroLocacoes,
            this.dvd_DtCadastro,
            this.dvd_ImagemCensura,
            this.dvd_ImagemEstrelas});
            this.dVDDataGridView.ContextMenuStrip = this.cmsColunasFilme;
            this.dVDDataGridView.DataSource = this.dVDBindingSource;
            this.dVDDataGridView.GridColor = System.Drawing.Color.Silver;
            this.dVDDataGridView.MultiSelect = false;
            this.dVDDataGridView.Name = "dVDDataGridView";
            this.dVDDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dVDDataGridView.RowHeadersVisible = false;
            this.dVDDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dVDDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ttpDicas.SetToolTip(this.dVDDataGridView, resources.GetString("dVDDataGridView.ToolTip"));
            this.dVDDataGridView.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dVDDataGridView_CellContentDoubleClick);
            this.dVDDataGridView.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dVDDataGridView_CellValueChanged);
            this.dVDDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.locacaoDataGridView_ColumnDisplayIndexChanged);
            this.dVDDataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dVDDataGridView_ColumnHeaderMouseClick);
            this.dVDDataGridView.SelectionChanged += new System.EventHandler(this.dVDDataGridView_SelectionChanged);
            // 
            // dvd_Id
            // 
            this.dvd_Id.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Id.DataPropertyName = "dvd_Id";
            resources.ApplyResources(this.dvd_Id, "dvd_Id");
            this.dvd_Id.Name = "dvd_Id";
            this.dvd_Id.ReadOnly = true;
            // 
            // cmsFilmesCell
            // 
            this.cmsFilmesCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verDadosToolStripMenuItem1,
            this.excluirToolStripMenuItem1,
            this.alterarToolStripMenuItem1,
            this.novoToolStripMenuItem1,
            this.reservarToolStripMenuItem,
            this.mostrarLocaçõesToolStripMenuItem1});
            this.cmsFilmesCell.Name = "cmsFilmesCell";
            resources.ApplyResources(this.cmsFilmesCell, "cmsFilmesCell");
            // 
            // verDadosToolStripMenuItem1
            // 
            resources.ApplyResources(this.verDadosToolStripMenuItem1, "verDadosToolStripMenuItem1");
            this.verDadosToolStripMenuItem1.Name = "verDadosToolStripMenuItem1";
            this.verDadosToolStripMenuItem1.Click += new System.EventHandler(this.verDadosToolStripMenuItem1_Click);
            // 
            // excluirToolStripMenuItem1
            // 
            resources.ApplyResources(this.excluirToolStripMenuItem1, "excluirToolStripMenuItem1");
            this.excluirToolStripMenuItem1.Name = "excluirToolStripMenuItem1";
            this.excluirToolStripMenuItem1.Click += new System.EventHandler(this.btnDelFilme_Click);
            // 
            // alterarToolStripMenuItem1
            // 
            resources.ApplyResources(this.alterarToolStripMenuItem1, "alterarToolStripMenuItem1");
            this.alterarToolStripMenuItem1.Name = "alterarToolStripMenuItem1";
            this.alterarToolStripMenuItem1.Click += new System.EventHandler(this.btnAltFilme_Click);
            // 
            // novoToolStripMenuItem1
            // 
            resources.ApplyResources(this.novoToolStripMenuItem1, "novoToolStripMenuItem1");
            this.novoToolStripMenuItem1.Name = "novoToolStripMenuItem1";
            this.novoToolStripMenuItem1.Click += new System.EventHandler(this.btnAddFilme_Click);
            // 
            // reservarToolStripMenuItem
            // 
            resources.ApplyResources(this.reservarToolStripMenuItem, "reservarToolStripMenuItem");
            this.reservarToolStripMenuItem.Name = "reservarToolStripMenuItem";
            this.reservarToolStripMenuItem.Click += new System.EventHandler(this.btnReservar_Click);
            // 
            // mostrarLocaçõesToolStripMenuItem1
            // 
            resources.ApplyResources(this.mostrarLocaçõesToolStripMenuItem1, "mostrarLocaçõesToolStripMenuItem1");
            this.mostrarLocaçõesToolStripMenuItem1.Name = "mostrarLocaçõesToolStripMenuItem1";
            this.mostrarLocaçõesToolStripMenuItem1.Click += new System.EventHandler(this.mostrarLocaçõesToolStripMenuItem1_Click);
            // 
            // dvd_Codigo
            // 
            this.dvd_Codigo.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Codigo.DataPropertyName = "dvd_Codigo";
            resources.ApplyResources(this.dvd_Codigo, "dvd_Codigo");
            this.dvd_Codigo.Name = "dvd_Codigo";
            this.dvd_Codigo.ReadOnly = true;
            // 
            // dvd_NomePt
            // 
            this.dvd_NomePt.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_NomePt.DataPropertyName = "dvd_NomePt";
            resources.ApplyResources(this.dvd_NomePt, "dvd_NomePt");
            this.dvd_NomePt.Name = "dvd_NomePt";
            this.dvd_NomePt.ReadOnly = true;
            // 
            // dvd_NomeOr
            // 
            this.dvd_NomeOr.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_NomeOr.DataPropertyName = "dvd_NomeOr";
            resources.ApplyResources(this.dvd_NomeOr, "dvd_NomeOr");
            this.dvd_NomeOr.Name = "dvd_NomeOr";
            this.dvd_NomeOr.ReadOnly = true;
            // 
            // dvd_Censura
            // 
            this.dvd_Censura.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Censura.DataPropertyName = "dvd_Censura";
            resources.ApplyResources(this.dvd_Censura, "dvd_Censura");
            this.dvd_Censura.Name = "dvd_Censura";
            this.dvd_Censura.ReadOnly = true;
            // 
            // dvd_Estrelas
            // 
            this.dvd_Estrelas.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Estrelas.DataPropertyName = "dvd_Estrelas";
            resources.ApplyResources(this.dvd_Estrelas, "dvd_Estrelas");
            this.dvd_Estrelas.Name = "dvd_Estrelas";
            this.dvd_Estrelas.ReadOnly = true;
            // 
            // dvd_Produtora
            // 
            this.dvd_Produtora.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Produtora.DataPropertyName = "dvd_Produtora";
            resources.ApplyResources(this.dvd_Produtora, "dvd_Produtora");
            this.dvd_Produtora.Name = "dvd_Produtora";
            this.dvd_Produtora.ReadOnly = true;
            // 
            // cat_Id
            // 
            this.cat_Id.ContextMenuStrip = this.cmsFilmesCell;
            this.cat_Id.DataPropertyName = "cat_Id";
            this.cat_Id.DataSource = this.categoriaBindingSource1;
            this.cat_Id.DisplayMember = "cat_Descricao";
            resources.ApplyResources(this.cat_Id, "cat_Id");
            this.cat_Id.Name = "cat_Id";
            this.cat_Id.ValueMember = "cat_Id";
            // 
            // categoriaBindingSource1
            // 
            this.categoriaBindingSource1.DataMember = "Categoria";
            this.categoriaBindingSource1.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // gen_Id
            // 
            this.gen_Id.ContextMenuStrip = this.cmsFilmesCell;
            this.gen_Id.DataPropertyName = "gen_Id";
            this.gen_Id.DataSource = this.generoBindingSource;
            this.gen_Id.DisplayMember = "gen_Descricao";
            resources.ApplyResources(this.gen_Id, "gen_Id");
            this.gen_Id.Name = "gen_Id";
            this.gen_Id.ValueMember = "gen_Id";
            // 
            // generoBindingSource
            // 
            this.generoBindingSource.DataMember = "Genero";
            this.generoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dvd_Duracao
            // 
            this.dvd_Duracao.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Duracao.DataPropertyName = "dvd_Duracao";
            resources.ApplyResources(this.dvd_Duracao, "dvd_Duracao");
            this.dvd_Duracao.Name = "dvd_Duracao";
            this.dvd_Duracao.ReadOnly = true;
            // 
            // dvd_Diretor
            // 
            this.dvd_Diretor.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Diretor.DataPropertyName = "dvd_Diretor";
            resources.ApplyResources(this.dvd_Diretor, "dvd_Diretor");
            this.dvd_Diretor.Name = "dvd_Diretor";
            this.dvd_Diretor.ReadOnly = true;
            // 
            // dvd_AnoLancamento
            // 
            this.dvd_AnoLancamento.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_AnoLancamento.DataPropertyName = "dvd_AnoLancamento";
            resources.ApplyResources(this.dvd_AnoLancamento, "dvd_AnoLancamento");
            this.dvd_AnoLancamento.Name = "dvd_AnoLancamento";
            this.dvd_AnoLancamento.ReadOnly = true;
            // 
            // dvd_Status
            // 
            this.dvd_Status.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_Status.DataPropertyName = "dvd_Status";
            resources.ApplyResources(this.dvd_Status, "dvd_Status");
            this.dvd_Status.Name = "dvd_Status";
            this.dvd_Status.ReadOnly = true;
            // 
            // dvd_NumeroLocacoes
            // 
            this.dvd_NumeroLocacoes.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_NumeroLocacoes.DataPropertyName = "dvd_NumeroLocacoes";
            resources.ApplyResources(this.dvd_NumeroLocacoes, "dvd_NumeroLocacoes");
            this.dvd_NumeroLocacoes.Name = "dvd_NumeroLocacoes";
            this.dvd_NumeroLocacoes.ReadOnly = true;
            // 
            // dvd_DtCadastro
            // 
            this.dvd_DtCadastro.ContextMenuStrip = this.cmsFilmesCell;
            this.dvd_DtCadastro.DataPropertyName = "dvd_DtCadastro";
            resources.ApplyResources(this.dvd_DtCadastro, "dvd_DtCadastro");
            this.dvd_DtCadastro.Name = "dvd_DtCadastro";
            this.dvd_DtCadastro.ReadOnly = true;
            // 
            // dvd_ImagemCensura
            // 
            this.dvd_ImagemCensura.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dvd_ImagemCensura.ContextMenuStrip = this.cmsFilmesCell;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.NullValue = null;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            this.dvd_ImagemCensura.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.dvd_ImagemCensura, "dvd_ImagemCensura");
            this.dvd_ImagemCensura.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.dvd_ImagemCensura.Name = "dvd_ImagemCensura";
            this.dvd_ImagemCensura.ReadOnly = true;
            this.dvd_ImagemCensura.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // dvd_ImagemEstrelas
            // 
            this.dvd_ImagemEstrelas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dvd_ImagemEstrelas.ContextMenuStrip = this.cmsFilmesCell;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.NullValue = null;
            this.dvd_ImagemEstrelas.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.dvd_ImagemEstrelas, "dvd_ImagemEstrelas");
            this.dvd_ImagemEstrelas.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.dvd_ImagemEstrelas.Name = "dvd_ImagemEstrelas";
            this.dvd_ImagemEstrelas.ReadOnly = true;
            this.dvd_ImagemEstrelas.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // cmsColunasFilme
            // 
            this.cmsColunasFilme.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmdvdCodigo,
            this.tsmdvdNomePt,
            this.tsmdvdProdutora,
            this.tsmdvdDuracao,
            this.tsmdvdDiretor,
            this.tsmdvdAnoLancamento,
            this.tsmdvdStatus,
            this.tsmdvdEstrelas,
            this.tsmdvdNumeroLocacoes,
            this.tsmdvdDtCadastro,
            this.tsmdvdCatId,
            this.tsmdvdNomeOr,
            this.tsmdvdGenDescricao,
            this.tsmdvdImagemCensura});
            this.cmsColunasFilme.Name = "cmsColunasFilme";
            resources.ApplyResources(this.cmsColunasFilme, "cmsColunasFilme");
            // 
            // tsmdvdCodigo
            // 
            this.tsmdvdCodigo.Checked = true;
            this.tsmdvdCodigo.CheckOnClick = true;
            this.tsmdvdCodigo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdCodigo.Name = "tsmdvdCodigo";
            resources.ApplyResources(this.tsmdvdCodigo, "tsmdvdCodigo");
            this.tsmdvdCodigo.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdNomePt
            // 
            this.tsmdvdNomePt.Checked = true;
            this.tsmdvdNomePt.CheckOnClick = true;
            this.tsmdvdNomePt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdNomePt.Name = "tsmdvdNomePt";
            resources.ApplyResources(this.tsmdvdNomePt, "tsmdvdNomePt");
            this.tsmdvdNomePt.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdProdutora
            // 
            this.tsmdvdProdutora.Checked = true;
            this.tsmdvdProdutora.CheckOnClick = true;
            this.tsmdvdProdutora.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdProdutora.Name = "tsmdvdProdutora";
            resources.ApplyResources(this.tsmdvdProdutora, "tsmdvdProdutora");
            this.tsmdvdProdutora.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdDuracao
            // 
            this.tsmdvdDuracao.Checked = true;
            this.tsmdvdDuracao.CheckOnClick = true;
            this.tsmdvdDuracao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdDuracao.Name = "tsmdvdDuracao";
            resources.ApplyResources(this.tsmdvdDuracao, "tsmdvdDuracao");
            this.tsmdvdDuracao.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdDiretor
            // 
            this.tsmdvdDiretor.Checked = true;
            this.tsmdvdDiretor.CheckOnClick = true;
            this.tsmdvdDiretor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdDiretor.Name = "tsmdvdDiretor";
            resources.ApplyResources(this.tsmdvdDiretor, "tsmdvdDiretor");
            this.tsmdvdDiretor.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdAnoLancamento
            // 
            this.tsmdvdAnoLancamento.Checked = true;
            this.tsmdvdAnoLancamento.CheckOnClick = true;
            this.tsmdvdAnoLancamento.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdAnoLancamento.Name = "tsmdvdAnoLancamento";
            resources.ApplyResources(this.tsmdvdAnoLancamento, "tsmdvdAnoLancamento");
            this.tsmdvdAnoLancamento.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdStatus
            // 
            this.tsmdvdStatus.Checked = true;
            this.tsmdvdStatus.CheckOnClick = true;
            this.tsmdvdStatus.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdStatus.Name = "tsmdvdStatus";
            resources.ApplyResources(this.tsmdvdStatus, "tsmdvdStatus");
            this.tsmdvdStatus.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdEstrelas
            // 
            this.tsmdvdEstrelas.Checked = true;
            this.tsmdvdEstrelas.CheckOnClick = true;
            this.tsmdvdEstrelas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdEstrelas.Name = "tsmdvdEstrelas";
            resources.ApplyResources(this.tsmdvdEstrelas, "tsmdvdEstrelas");
            this.tsmdvdEstrelas.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdNumeroLocacoes
            // 
            this.tsmdvdNumeroLocacoes.Checked = true;
            this.tsmdvdNumeroLocacoes.CheckOnClick = true;
            this.tsmdvdNumeroLocacoes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdNumeroLocacoes.Name = "tsmdvdNumeroLocacoes";
            resources.ApplyResources(this.tsmdvdNumeroLocacoes, "tsmdvdNumeroLocacoes");
            this.tsmdvdNumeroLocacoes.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdDtCadastro
            // 
            this.tsmdvdDtCadastro.Checked = true;
            this.tsmdvdDtCadastro.CheckOnClick = true;
            this.tsmdvdDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdDtCadastro.Name = "tsmdvdDtCadastro";
            resources.ApplyResources(this.tsmdvdDtCadastro, "tsmdvdDtCadastro");
            this.tsmdvdDtCadastro.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdCatId
            // 
            this.tsmdvdCatId.Checked = true;
            this.tsmdvdCatId.CheckOnClick = true;
            this.tsmdvdCatId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdCatId.Name = "tsmdvdCatId";
            resources.ApplyResources(this.tsmdvdCatId, "tsmdvdCatId");
            this.tsmdvdCatId.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdNomeOr
            // 
            this.tsmdvdNomeOr.Checked = true;
            this.tsmdvdNomeOr.CheckOnClick = true;
            this.tsmdvdNomeOr.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdNomeOr.Name = "tsmdvdNomeOr";
            resources.ApplyResources(this.tsmdvdNomeOr, "tsmdvdNomeOr");
            this.tsmdvdNomeOr.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdGenDescricao
            // 
            this.tsmdvdGenDescricao.Checked = true;
            this.tsmdvdGenDescricao.CheckOnClick = true;
            this.tsmdvdGenDescricao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdGenDescricao.Name = "tsmdvdGenDescricao";
            resources.ApplyResources(this.tsmdvdGenDescricao, "tsmdvdGenDescricao");
            this.tsmdvdGenDescricao.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdImagemCensura
            // 
            this.tsmdvdImagemCensura.Checked = true;
            this.tsmdvdImagemCensura.CheckOnClick = true;
            this.tsmdvdImagemCensura.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdImagemCensura.Name = "tsmdvdImagemCensura";
            resources.ApplyResources(this.tsmdvdImagemCensura, "tsmdvdImagemCensura");
            this.tsmdvdImagemCensura.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // dVDBindingSource
            // 
            this.dVDBindingSource.DataMember = "DVD";
            this.dVDBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // panDetalhesDVD
            // 
            resources.ApplyResources(this.panDetalhesDVD, "panDetalhesDVD");
            this.panDetalhesDVD.Controls.Add(dvd_SinopseLabel);
            this.panDetalhesDVD.Controls.Add(this.dvd_SinopseTextBox);
            this.panDetalhesDVD.Controls.Add(this.dvd_NumeroLocacoesLabel1);
            this.panDetalhesDVD.Controls.Add(dvd_NumeroLocacoesLabel);
            this.panDetalhesDVD.Controls.Add(this.dvd_ImagemPictureBox);
            this.panDetalhesDVD.Name = "panDetalhesDVD";
            // 
            // dvd_SinopseTextBox
            // 
            this.dvd_SinopseTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Sinopse", true));
            resources.ApplyResources(this.dvd_SinopseTextBox, "dvd_SinopseTextBox");
            this.dvd_SinopseTextBox.Name = "dvd_SinopseTextBox";
            this.dvd_SinopseTextBox.ReadOnly = true;
            // 
            // dvd_NumeroLocacoesLabel1
            // 
            this.dvd_NumeroLocacoesLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_NumeroLocacoes", true));
            resources.ApplyResources(this.dvd_NumeroLocacoesLabel1, "dvd_NumeroLocacoesLabel1");
            this.dvd_NumeroLocacoesLabel1.Name = "dvd_NumeroLocacoesLabel1";
            // 
            // dvd_ImagemPictureBox
            // 
            this.dvd_ImagemPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.dVDBindingSource, "dvd_Imagem", true));
            resources.ApplyResources(this.dvd_ImagemPictureBox, "dvd_ImagemPictureBox");
            this.dvd_ImagemPictureBox.Name = "dvd_ImagemPictureBox";
            this.dvd_ImagemPictureBox.TabStop = false;
            // 
            // tabViewFil
            // 
            resources.ApplyResources(this.tabViewFil, "tabViewFil");
            this.tabViewFil.Controls.Add(this.livFilmes);
            this.tabViewFil.Controls.Add(this.cmbEscolhaList);
            this.tabViewFil.Controls.Add(this.elementHost2);
            this.tabViewFil.Controls.Add(this.pnlControleLista);
            this.tabViewFil.Name = "tabViewFil";
            this.tabViewFil.UseVisualStyleBackColor = true;
            // 
            // livFilmes
            // 
            resources.ApplyResources(this.livFilmes, "livFilmes");
            this.livFilmes.ContextMenuStrip = this.cmsFilmeLiv;
            this.livFilmes.LargeImageList = this.imlFilmesLargeIcon;
            this.livFilmes.MultiSelect = false;
            this.livFilmes.Name = "livFilmes";
            this.livFilmes.ShowItemToolTips = true;
            this.livFilmes.SmallImageList = this.imlSmallIcon;
            this.ttpDicas.SetToolTip(this.livFilmes, resources.GetString("livFilmes.ToolTip"));
            this.livFilmes.UseCompatibleStateImageBehavior = false;
            this.livFilmes.ItemMouseHover += new System.Windows.Forms.ListViewItemMouseHoverEventHandler(this.livFilmes_ItemMouseHover);
            this.livFilmes.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.livFilmes_ItemSelectionChanged);
            // 
            // cmsFilmeLiv
            // 
            this.cmsFilmeLiv.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.alterarToolStripMenuItem2,
            this.excluirToolStripMenuItem2,
            this.novoToolStripMenuItem2,
            this.reservarToolStripMenuItem1,
            this.mostrarLocaçõesToolStripMenuItem2});
            this.cmsFilmeLiv.Name = "cmsFilmesCell";
            resources.ApplyResources(this.cmsFilmeLiv, "cmsFilmeLiv");
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            resources.ApplyResources(this.toolStripMenuItem1, "toolStripMenuItem1");
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // alterarToolStripMenuItem2
            // 
            this.alterarToolStripMenuItem2.Name = "alterarToolStripMenuItem2";
            resources.ApplyResources(this.alterarToolStripMenuItem2, "alterarToolStripMenuItem2");
            this.alterarToolStripMenuItem2.Click += new System.EventHandler(this.alterarToolStripMenuItem2_Click);
            // 
            // excluirToolStripMenuItem2
            // 
            this.excluirToolStripMenuItem2.Name = "excluirToolStripMenuItem2";
            resources.ApplyResources(this.excluirToolStripMenuItem2, "excluirToolStripMenuItem2");
            this.excluirToolStripMenuItem2.Click += new System.EventHandler(this.excluirToolStripMenuItem2_Click);
            // 
            // novoToolStripMenuItem2
            // 
            this.novoToolStripMenuItem2.Name = "novoToolStripMenuItem2";
            resources.ApplyResources(this.novoToolStripMenuItem2, "novoToolStripMenuItem2");
            this.novoToolStripMenuItem2.Click += new System.EventHandler(this.novoToolStripMenuItem2_Click);
            // 
            // reservarToolStripMenuItem1
            // 
            this.reservarToolStripMenuItem1.Name = "reservarToolStripMenuItem1";
            resources.ApplyResources(this.reservarToolStripMenuItem1, "reservarToolStripMenuItem1");
            this.reservarToolStripMenuItem1.Click += new System.EventHandler(this.reservarToolStripMenuItem1_Click);
            // 
            // mostrarLocaçõesToolStripMenuItem2
            // 
            this.mostrarLocaçõesToolStripMenuItem2.Name = "mostrarLocaçõesToolStripMenuItem2";
            resources.ApplyResources(this.mostrarLocaçõesToolStripMenuItem2, "mostrarLocaçõesToolStripMenuItem2");
            this.mostrarLocaçõesToolStripMenuItem2.Click += new System.EventHandler(this.mostrarLocaçõesToolStripMenuItem2_Click);
            // 
            // imlFilmesLargeIcon
            // 
            this.imlFilmesLargeIcon.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            resources.ApplyResources(this.imlFilmesLargeIcon, "imlFilmesLargeIcon");
            this.imlFilmesLargeIcon.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imlSmallIcon
            // 
            this.imlSmallIcon.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            resources.ApplyResources(this.imlSmallIcon, "imlSmallIcon");
            this.imlSmallIcon.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // cmbEscolhaList
            // 
            resources.ApplyResources(this.cmbEscolhaList, "cmbEscolhaList");
            this.cmbEscolhaList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbEscolhaList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEscolhaList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEscolhaList.Items.AddRange(new object[] {
            resources.GetString("cmbEscolhaList.Items"),
            resources.GetString("cmbEscolhaList.Items1"),
            resources.GetString("cmbEscolhaList.Items2")});
            this.cmbEscolhaList.Name = "cmbEscolhaList";
            this.cmbEscolhaList.Sorted = true;
            this.ttpDicas.SetToolTip(this.cmbEscolhaList, resources.GetString("cmbEscolhaList.ToolTip"));
            this.cmbEscolhaList.SelectedValueChanged += new System.EventHandler(this.cmbEscolhaList_SelectedValueChanged);
            // 
            // elementHost2
            // 
            resources.ApplyResources(this.elementHost2, "elementHost2");
            this.elementHost2.Name = "elementHost2";
            this.elementHost2.Child = null;
            // 
            // pnlControleLista
            // 
            resources.ApplyResources(this.pnlControleLista, "pnlControleLista");
            this.pnlControleLista.Controls.Add(this.nudPg);
            this.pnlControleLista.Controls.Add(this.label1);
            this.pnlControleLista.Controls.Add(this.lblPgFim);
            this.pnlControleLista.Controls.Add(this.btnAnterior);
            this.pnlControleLista.Controls.Add(this.btnProxima);
            this.pnlControleLista.Name = "pnlControleLista";
            this.ttpDicas.SetToolTip(this.pnlControleLista, resources.GetString("pnlControleLista.ToolTip"));
            // 
            // nudPg
            // 
            resources.ApplyResources(this.nudPg, "nudPg");
            this.nudPg.Name = "nudPg";
            this.ttpDicas.SetToolTip(this.nudPg, resources.GetString("nudPg.ToolTip"));
            this.nudPg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.nudPg_KeyPress);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // lblPgFim
            // 
            resources.ApplyResources(this.lblPgFim, "lblPgFim");
            this.lblPgFim.Name = "lblPgFim";
            this.ttpDicas.SetToolTip(this.lblPgFim, resources.GetString("lblPgFim.ToolTip"));
            // 
            // btnAnterior
            // 
            resources.ApplyResources(this.btnAnterior, "btnAnterior");
            this.btnAnterior.Name = "btnAnterior";
            this.ttpDicas.SetToolTip(this.btnAnterior, resources.GetString("btnAnterior.ToolTip"));
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnProxima
            // 
            resources.ApplyResources(this.btnProxima, "btnProxima");
            this.btnProxima.Name = "btnProxima";
            this.ttpDicas.SetToolTip(this.btnProxima, resources.GetString("btnProxima.ToolTip"));
            this.btnProxima.UseVisualStyleBackColor = true;
            this.btnProxima.Click += new System.EventHandler(this.btnProxima_Click);
            // 
            // conexão3ToolStripMenuItem
            // 
            this.conexão3ToolStripMenuItem.CheckOnClick = true;
            this.conexão3ToolStripMenuItem.Name = "conexão3ToolStripMenuItem";
            resources.ApplyResources(this.conexão3ToolStripMenuItem, "conexão3ToolStripMenuItem");
            this.conexão3ToolStripMenuItem.Click += new System.EventHandler(this.conexão3ToolStripMenuItem_Click);
            // 
            // cmsMenuzinho
            // 
            this.cmsMenuzinho.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addDeptoolStripMenuItem1,
            this.adicionarClienteToolStripMenuItem,
            this.adicionarFilmeToolStripMenuItem,
            this.abrirMenuPricipalToolStripMenuItem,
            this.locacaotoolStripMenuItem1,
            this.logofftoolStripMenuItem1,
            this.sairToolStripMenuItem});
            this.cmsMenuzinho.Name = "cmsMenuzinho";
            resources.ApplyResources(this.cmsMenuzinho, "cmsMenuzinho");
            // 
            // addDeptoolStripMenuItem1
            // 
            resources.ApplyResources(this.addDeptoolStripMenuItem1, "addDeptoolStripMenuItem1");
            this.addDeptoolStripMenuItem1.Name = "addDeptoolStripMenuItem1";
            this.addDeptoolStripMenuItem1.Click += new System.EventHandler(this.dependentesToolStripMenuItem_Click);
            // 
            // adicionarClienteToolStripMenuItem
            // 
            resources.ApplyResources(this.adicionarClienteToolStripMenuItem, "adicionarClienteToolStripMenuItem");
            this.adicionarClienteToolStripMenuItem.Name = "adicionarClienteToolStripMenuItem";
            this.adicionarClienteToolStripMenuItem.Click += new System.EventHandler(this.adicionarClienteToolStripMenuItem_Click);
            // 
            // adicionarFilmeToolStripMenuItem
            // 
            resources.ApplyResources(this.adicionarFilmeToolStripMenuItem, "adicionarFilmeToolStripMenuItem");
            this.adicionarFilmeToolStripMenuItem.Name = "adicionarFilmeToolStripMenuItem";
            this.adicionarFilmeToolStripMenuItem.Click += new System.EventHandler(this.adicionarFilmeToolStripMenuItem_Click);
            // 
            // abrirMenuPricipalToolStripMenuItem
            // 
            resources.ApplyResources(this.abrirMenuPricipalToolStripMenuItem, "abrirMenuPricipalToolStripMenuItem");
            this.abrirMenuPricipalToolStripMenuItem.Name = "abrirMenuPricipalToolStripMenuItem";
            this.abrirMenuPricipalToolStripMenuItem.Click += new System.EventHandler(this.abrirMenuPricipalToolStripMenuItem_Click);
            // 
            // locacaotoolStripMenuItem1
            // 
            resources.ApplyResources(this.locacaotoolStripMenuItem1, "locacaotoolStripMenuItem1");
            this.locacaotoolStripMenuItem1.Name = "locacaotoolStripMenuItem1";
            this.locacaotoolStripMenuItem1.Click += new System.EventHandler(this.locaçãoToolStripMenuItem1_Click);
            // 
            // logofftoolStripMenuItem1
            // 
            resources.ApplyResources(this.logofftoolStripMenuItem1, "logofftoolStripMenuItem1");
            this.logofftoolStripMenuItem1.Name = "logofftoolStripMenuItem1";
            this.logofftoolStripMenuItem1.Click += new System.EventHandler(this.logoffToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            resources.ApplyResources(this.sairToolStripMenuItem, "sairToolStripMenuItem");
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // btnCliente
            // 
            resources.ApplyResources(this.btnCliente, "btnCliente");
            this.btnCliente.BackColor = System.Drawing.Color.Transparent;
            this.btnCliente.FlatAppearance.BorderSize = 0;
            this.btnCliente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCliente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCliente.ForeColor = System.Drawing.Color.Black;
            this.btnCliente.Name = "btnCliente";
            this.ttpDicas.SetToolTip(this.btnCliente, resources.GetString("btnCliente.ToolTip"));
            this.btnCliente.UseVisualStyleBackColor = false;
            this.btnCliente.Click += new System.EventHandler(this.btnCadCliente_Click);
            this.btnCliente.MouseEnter += new System.EventHandler(this.btnCliente_MouseEnter);
            this.btnCliente.MouseLeave += new System.EventHandler(this.btnCliente_MouseLeave);
            // 
            // btnFilme
            // 
            resources.ApplyResources(this.btnFilme, "btnFilme");
            this.btnFilme.BackColor = System.Drawing.Color.Transparent;
            this.btnFilme.FlatAppearance.BorderSize = 0;
            this.btnFilme.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnFilme.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnFilme.ForeColor = System.Drawing.Color.Black;
            this.btnFilme.Name = "btnFilme";
            this.ttpDicas.SetToolTip(this.btnFilme, resources.GetString("btnFilme.ToolTip"));
            this.btnFilme.UseVisualStyleBackColor = false;
            this.btnFilme.Click += new System.EventHandler(this.btnCadfilme_Click);
            this.btnFilme.MouseEnter += new System.EventHandler(this.btnFilme_MouseEnter);
            this.btnFilme.MouseLeave += new System.EventHandler(this.btnFilme_MouseLeave);
            // 
            // btnLocacao
            // 
            resources.ApplyResources(this.btnLocacao, "btnLocacao");
            this.btnLocacao.BackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLocacao.FlatAppearance.BorderSize = 0;
            this.btnLocacao.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.ForeColor = System.Drawing.Color.Olive;
            this.btnLocacao.Name = "btnLocacao";
            this.ttpDicas.SetToolTip(this.btnLocacao, resources.GetString("btnLocacao.ToolTip"));
            this.btnLocacao.UseVisualStyleBackColor = false;
            this.btnLocacao.Click += new System.EventHandler(this.btnLocacao_Click);
            this.btnLocacao.MouseEnter += new System.EventHandler(this.btnLocacao_MouseEnter);
            this.btnLocacao.MouseLeave += new System.EventHandler(this.btnLocacao_MouseLeave);
            // 
            // nfiBandeja
            // 
            this.nfiBandeja.ContextMenuStrip = this.cmsMenuzinho;
            resources.ApplyResources(this.nfiBandeja, "nfiBandeja");
            this.nfiBandeja.MouseClick += new System.Windows.Forms.MouseEventHandler(this.nfiBandeja_MouseClick);
            this.nfiBandeja.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.nfiBandeja_MouseDoubleClick);
            this.nfiBandeja.MouseDown += new System.Windows.Forms.MouseEventHandler(this.nfiBandeja_MouseDown);
            // 
            // timerTour
            // 
            this.timerTour.Interval = 10;
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.livNivers);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Controls.Add(this.btnLocacao);
            this.panel1.Controls.Add(this.btnFilme);
            this.panel1.Controls.Add(this.btnCliente);
            this.panel1.Name = "panel1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // livNivers
            // 
            resources.ApplyResources(this.livNivers, "livNivers");
            this.livNivers.GridLines = true;
            this.livNivers.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.livNivers.HideSelection = false;
            this.livNivers.MultiSelect = false;
            this.livNivers.Name = "livNivers";
            this.livNivers.ShowItemToolTips = true;
            this.ttpDicas.SetToolTip(this.livNivers, resources.GetString("livNivers.ToolTip"));
            this.livNivers.UseCompatibleStateImageBehavior = false;
            this.livNivers.View = System.Windows.Forms.View.SmallIcon;
            this.livNivers.ItemMouseHover += new System.Windows.Forms.ListViewItemMouseHoverEventHandler(this.livNivers_ItemMouseHover);
            this.livNivers.DoubleClick += new System.EventHandler(this.livNivers_DoubleClick);
            // 
            // menuStrip1
            // 
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opçõesToolStripMenuItem});
            this.menuStrip1.Name = "menuStrip1";
            // 
            // opçõesToolStripMenuItem
            // 
            resources.ApplyResources(this.opçõesToolStripMenuItem, "opçõesToolStripMenuItem");
            this.opçõesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fazerLogoffToolStripMenuItem,
            this.minimizarParaBandejaToolStripMenuItem,
            this.encerrarToolStripMenuItem});
            this.opçõesToolStripMenuItem.Name = "opçõesToolStripMenuItem";
            // 
            // fazerLogoffToolStripMenuItem
            // 
            this.fazerLogoffToolStripMenuItem.Name = "fazerLogoffToolStripMenuItem";
            resources.ApplyResources(this.fazerLogoffToolStripMenuItem, "fazerLogoffToolStripMenuItem");
            this.fazerLogoffToolStripMenuItem.Click += new System.EventHandler(this.fazerLogoffToolStripMenuItem_Click);
            // 
            // minimizarParaBandejaToolStripMenuItem
            // 
            this.minimizarParaBandejaToolStripMenuItem.Name = "minimizarParaBandejaToolStripMenuItem";
            resources.ApplyResources(this.minimizarParaBandejaToolStripMenuItem, "minimizarParaBandejaToolStripMenuItem");
            this.minimizarParaBandejaToolStripMenuItem.Click += new System.EventHandler(this.minimizarParaBandejaToolStripMenuItem_Click);
            // 
            // encerrarToolStripMenuItem
            // 
            this.encerrarToolStripMenuItem.Name = "encerrarToolStripMenuItem";
            resources.ApplyResources(this.encerrarToolStripMenuItem, "encerrarToolStripMenuItem");
            this.encerrarToolStripMenuItem.Click += new System.EventHandler(this.encerrarToolStripMenuItem_Click);
            // 
            // lblUser
            // 
            this.lblUser.BackColor = System.Drawing.Color.White;
            this.lblUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lblUser, "lblUser");
            this.lblUser.ForeColor = System.Drawing.Color.Black;
            this.lblUser.Name = "lblUser";
            // 
            // pcbUser
            // 
            resources.ApplyResources(this.pcbUser, "pcbUser");
            this.pcbUser.Name = "pcbUser";
            this.pcbUser.TabStop = false;
            // 
            // cadastrosToolStripMenuItem
            // 
            this.cadastrosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientesToolStripMenuItem,
            this.filmesToolStripMenuItem});
            this.cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            resources.ApplyResources(this.cadastrosToolStripMenuItem, "cadastrosToolStripMenuItem");
            // 
            // clientesToolStripMenuItem
            // 
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            resources.ApplyResources(this.clientesToolStripMenuItem, "clientesToolStripMenuItem");
            // 
            // filmesToolStripMenuItem
            // 
            this.filmesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.categoriasToolStripMenuItem,
            this.gênerosToolStripMenuItem});
            this.filmesToolStripMenuItem.Name = "filmesToolStripMenuItem";
            resources.ApplyResources(this.filmesToolStripMenuItem, "filmesToolStripMenuItem");
            // 
            // categoriasToolStripMenuItem
            // 
            this.categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            resources.ApplyResources(this.categoriasToolStripMenuItem, "categoriasToolStripMenuItem");
            this.categoriasToolStripMenuItem.Click += new System.EventHandler(this.categoriasToolStripMenuItem_Click);
            // 
            // gênerosToolStripMenuItem
            // 
            this.gênerosToolStripMenuItem.Name = "gênerosToolStripMenuItem";
            resources.ApplyResources(this.gênerosToolStripMenuItem, "gênerosToolStripMenuItem");
            this.gênerosToolStripMenuItem.Click += new System.EventHandler(this.gênerosToolStripMenuItem_Click);
            // 
            // consultasToolStripMenuItem
            // 
            this.consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            resources.ApplyResources(this.consultasToolStripMenuItem, "consultasToolStripMenuItem");
            // 
            // ffffToolStripMenuItem
            // 
            this.ffffToolStripMenuItem.Name = "ffffToolStripMenuItem";
            resources.ApplyResources(this.ffffToolStripMenuItem, "ffffToolStripMenuItem");
            // 
            // consultasToolStripMenuItem1
            // 
            this.consultasToolStripMenuItem1.Name = "consultasToolStripMenuItem1";
            resources.ApplyResources(this.consultasToolStripMenuItem1, "consultasToolStripMenuItem1");
            // 
            // clientesToolStripMenuItem1
            // 
            this.clientesToolStripMenuItem1.Name = "clientesToolStripMenuItem1";
            resources.ApplyResources(this.clientesToolStripMenuItem1, "clientesToolStripMenuItem1");
            // 
            // filmesToolStripMenuItem1
            // 
            this.filmesToolStripMenuItem1.Name = "filmesToolStripMenuItem1";
            resources.ApplyResources(this.filmesToolStripMenuItem1, "filmesToolStripMenuItem1");
            // 
            // categoriasToolStripMenuItem1
            // 
            this.categoriasToolStripMenuItem1.Name = "categoriasToolStripMenuItem1";
            resources.ApplyResources(this.categoriasToolStripMenuItem1, "categoriasToolStripMenuItem1");
            // 
            // gênerosToolStripMenuItem1
            // 
            this.gênerosToolStripMenuItem1.Name = "gênerosToolStripMenuItem1";
            resources.ApplyResources(this.gênerosToolStripMenuItem1, "gênerosToolStripMenuItem1");
            // 
            // filmesToolStripMenuItem2
            // 
            this.filmesToolStripMenuItem2.Name = "filmesToolStripMenuItem2";
            resources.ApplyResources(this.filmesToolStripMenuItem2, "filmesToolStripMenuItem2");
            // 
            // mnsMenu
            // 
            resources.ApplyResources(this.mnsMenu, "mnsMenu");
            this.mnsMenu.BackColor = System.Drawing.SystemColors.Control;
            this.mnsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.locaçãoToolStripMenuItem,
            this.consultaToolStripMenuItem1,
            this.cadastrosToolStripMenuItem1,
            this.ferramentasToolStripMenuItem,
            this.usuáriosToolStripMenuItem,
            this.ajudaToolStripMenuItem});
            this.mnsMenu.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.mnsMenu.Name = "mnsMenu";
            // 
            // locaçãoToolStripMenuItem
            // 
            this.locaçãoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.locaçãoToolStripMenuItem1});
            this.locaçãoToolStripMenuItem.Name = "locaçãoToolStripMenuItem";
            resources.ApplyResources(this.locaçãoToolStripMenuItem, "locaçãoToolStripMenuItem");
            // 
            // locaçãoToolStripMenuItem1
            // 
            resources.ApplyResources(this.locaçãoToolStripMenuItem1, "locaçãoToolStripMenuItem1");
            this.locaçãoToolStripMenuItem1.Name = "locaçãoToolStripMenuItem1";
            this.locaçãoToolStripMenuItem1.Click += new System.EventHandler(this.locaçãoToolStripMenuItem1_Click);
            // 
            // consultaToolStripMenuItem1
            // 
            this.consultaToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.filmesMaisAlugadosToolStripMenuItem,
            this.topClientesToolStripMenuItem,
            this.locaçõesAntigasToolStripMenuItem});
            this.consultaToolStripMenuItem1.Name = "consultaToolStripMenuItem1";
            resources.ApplyResources(this.consultaToolStripMenuItem1, "consultaToolStripMenuItem1");
            // 
            // filmesMaisAlugadosToolStripMenuItem
            // 
            this.filmesMaisAlugadosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maisAlugadosToolStripMenuItem,
            this.maisVotadosToolStripMenuItem});
            this.filmesMaisAlugadosToolStripMenuItem.Name = "filmesMaisAlugadosToolStripMenuItem";
            resources.ApplyResources(this.filmesMaisAlugadosToolStripMenuItem, "filmesMaisAlugadosToolStripMenuItem");
            // 
            // maisAlugadosToolStripMenuItem
            // 
            this.maisAlugadosToolStripMenuItem.Name = "maisAlugadosToolStripMenuItem";
            resources.ApplyResources(this.maisAlugadosToolStripMenuItem, "maisAlugadosToolStripMenuItem");
            this.maisAlugadosToolStripMenuItem.Click += new System.EventHandler(this.maisAlugadosToolStripMenuItem_Click);
            // 
            // maisVotadosToolStripMenuItem
            // 
            this.maisVotadosToolStripMenuItem.Name = "maisVotadosToolStripMenuItem";
            resources.ApplyResources(this.maisVotadosToolStripMenuItem, "maisVotadosToolStripMenuItem");
            this.maisVotadosToolStripMenuItem.Click += new System.EventHandler(this.maisVotadosToolStripMenuItem_Click);
            // 
            // topClientesToolStripMenuItem
            // 
            this.topClientesToolStripMenuItem.Name = "topClientesToolStripMenuItem";
            resources.ApplyResources(this.topClientesToolStripMenuItem, "topClientesToolStripMenuItem");
            this.topClientesToolStripMenuItem.Click += new System.EventHandler(this.topClientesToolStripMenuItem_Click);
            // 
            // locaçõesAntigasToolStripMenuItem
            // 
            this.locaçõesAntigasToolStripMenuItem.Name = "locaçõesAntigasToolStripMenuItem";
            resources.ApplyResources(this.locaçõesAntigasToolStripMenuItem, "locaçõesAntigasToolStripMenuItem");
            this.locaçõesAntigasToolStripMenuItem.Click += new System.EventHandler(this.locaçõesAntigasToolStripMenuItem_Click);
            // 
            // cadastrosToolStripMenuItem1
            // 
            this.cadastrosToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.categoriaToolStripMenuItem,
            this.filmesToolStripMenuItem6});
            this.cadastrosToolStripMenuItem1.Name = "cadastrosToolStripMenuItem1";
            resources.ApplyResources(this.cadastrosToolStripMenuItem1, "cadastrosToolStripMenuItem1");
            // 
            // categoriaToolStripMenuItem
            // 
            this.categoriaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientesToolStripMenuItem2,
            this.dependentesToolStripMenuItem});
            this.categoriaToolStripMenuItem.Name = "categoriaToolStripMenuItem";
            resources.ApplyResources(this.categoriaToolStripMenuItem, "categoriaToolStripMenuItem");
            // 
            // clientesToolStripMenuItem2
            // 
            resources.ApplyResources(this.clientesToolStripMenuItem2, "clientesToolStripMenuItem2");
            this.clientesToolStripMenuItem2.Name = "clientesToolStripMenuItem2";
            this.clientesToolStripMenuItem2.Click += new System.EventHandler(this.clientesToolStripMenuItem2_Click);
            // 
            // dependentesToolStripMenuItem
            // 
            resources.ApplyResources(this.dependentesToolStripMenuItem, "dependentesToolStripMenuItem");
            this.dependentesToolStripMenuItem.Name = "dependentesToolStripMenuItem";
            this.dependentesToolStripMenuItem.Click += new System.EventHandler(this.dependentesToolStripMenuItem_Click);
            // 
            // filmesToolStripMenuItem6
            // 
            this.filmesToolStripMenuItem6.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.categoriasToolStripMenuItem4,
            this.gêneroToolStripMenuItem,
            this.filmesToolStripMenuItem7});
            this.filmesToolStripMenuItem6.Name = "filmesToolStripMenuItem6";
            resources.ApplyResources(this.filmesToolStripMenuItem6, "filmesToolStripMenuItem6");
            // 
            // categoriasToolStripMenuItem4
            // 
            resources.ApplyResources(this.categoriasToolStripMenuItem4, "categoriasToolStripMenuItem4");
            this.categoriasToolStripMenuItem4.Name = "categoriasToolStripMenuItem4";
            this.categoriasToolStripMenuItem4.Click += new System.EventHandler(this.categoriasToolStripMenuItem4_Click);
            // 
            // gêneroToolStripMenuItem
            // 
            resources.ApplyResources(this.gêneroToolStripMenuItem, "gêneroToolStripMenuItem");
            this.gêneroToolStripMenuItem.Name = "gêneroToolStripMenuItem";
            this.gêneroToolStripMenuItem.Click += new System.EventHandler(this.gêneroToolStripMenuItem_Click);
            // 
            // filmesToolStripMenuItem7
            // 
            resources.ApplyResources(this.filmesToolStripMenuItem7, "filmesToolStripMenuItem7");
            this.filmesToolStripMenuItem7.Name = "filmesToolStripMenuItem7";
            this.filmesToolStripMenuItem7.Click += new System.EventHandler(this.filmesToolStripMenuItem7_Click);
            // 
            // ferramentasToolStripMenuItem
            // 
            this.ferramentasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salvarConfiguracõesToolStripMenuItem,
            this.resetarConfiguraçõesToolStripMenuItem,
            this.carregarMiniaturasToolStripMenuItem,
            this.avançadoToolStripMenuItem});
            this.ferramentasToolStripMenuItem.Name = "ferramentasToolStripMenuItem";
            resources.ApplyResources(this.ferramentasToolStripMenuItem, "ferramentasToolStripMenuItem");
            // 
            // salvarConfiguracõesToolStripMenuItem
            // 
            resources.ApplyResources(this.salvarConfiguracõesToolStripMenuItem, "salvarConfiguracõesToolStripMenuItem");
            this.salvarConfiguracõesToolStripMenuItem.Name = "salvarConfiguracõesToolStripMenuItem";
            this.salvarConfiguracõesToolStripMenuItem.Click += new System.EventHandler(this.salvarConfiguracõesToolStripMenuItem_Click);
            // 
            // resetarConfiguraçõesToolStripMenuItem
            // 
            resources.ApplyResources(this.resetarConfiguraçõesToolStripMenuItem, "resetarConfiguraçõesToolStripMenuItem");
            this.resetarConfiguraçõesToolStripMenuItem.Name = "resetarConfiguraçõesToolStripMenuItem";
            this.resetarConfiguraçõesToolStripMenuItem.Click += new System.EventHandler(this.resetarConfiguraçõesToolStripMenuItem_Click);
            // 
            // carregarMiniaturasToolStripMenuItem
            // 
            resources.ApplyResources(this.carregarMiniaturasToolStripMenuItem, "carregarMiniaturasToolStripMenuItem");
            this.carregarMiniaturasToolStripMenuItem.Name = "carregarMiniaturasToolStripMenuItem";
            this.carregarMiniaturasToolStripMenuItem.Click += new System.EventHandler(this.carregarMiniaturasToolStripMenuItem_Click);
            // 
            // avançadoToolStripMenuItem
            // 
            resources.ApplyResources(this.avançadoToolStripMenuItem, "avançadoToolStripMenuItem");
            this.avançadoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scripitNoToolStripMenuItem,
            this.conexãoBancoDeDadosToolStripMenuItem,
            this.backupERestauraçãoToolStripMenuItem});
            this.avançadoToolStripMenuItem.Name = "avançadoToolStripMenuItem";
            // 
            // scripitNoToolStripMenuItem
            // 
            this.scripitNoToolStripMenuItem.Name = "scripitNoToolStripMenuItem";
            resources.ApplyResources(this.scripitNoToolStripMenuItem, "scripitNoToolStripMenuItem");
            this.scripitNoToolStripMenuItem.Click += new System.EventHandler(this.scripitNoToolStripMenuItem_Click);
            // 
            // conexãoBancoDeDadosToolStripMenuItem
            // 
            this.conexãoBancoDeDadosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.conexão1ToolStripMenuItem,
            this.conexão2ToolStripMenuItem,
            this.conexão3ToolStripMenuItem,
            this.conexão4ToolStripMenuItem});
            this.conexãoBancoDeDadosToolStripMenuItem.Name = "conexãoBancoDeDadosToolStripMenuItem";
            resources.ApplyResources(this.conexãoBancoDeDadosToolStripMenuItem, "conexãoBancoDeDadosToolStripMenuItem");
            // 
            // conexão1ToolStripMenuItem
            // 
            this.conexão1ToolStripMenuItem.CheckOnClick = true;
            this.conexão1ToolStripMenuItem.Name = "conexão1ToolStripMenuItem";
            resources.ApplyResources(this.conexão1ToolStripMenuItem, "conexão1ToolStripMenuItem");
            this.conexão1ToolStripMenuItem.Click += new System.EventHandler(this.conexão1ToolStripMenuItem_Click);
            // 
            // conexão2ToolStripMenuItem
            // 
            this.conexão2ToolStripMenuItem.CheckOnClick = true;
            this.conexão2ToolStripMenuItem.Name = "conexão2ToolStripMenuItem";
            resources.ApplyResources(this.conexão2ToolStripMenuItem, "conexão2ToolStripMenuItem");
            this.conexão2ToolStripMenuItem.Click += new System.EventHandler(this.conexão2ToolStripMenuItem_Click);
            // 
            // conexão4ToolStripMenuItem
            // 
            this.conexão4ToolStripMenuItem.CheckOnClick = true;
            this.conexão4ToolStripMenuItem.Name = "conexão4ToolStripMenuItem";
            resources.ApplyResources(this.conexão4ToolStripMenuItem, "conexão4ToolStripMenuItem");
            this.conexão4ToolStripMenuItem.Click += new System.EventHandler(this.conexão4ToolStripMenuItem_Click);
            // 
            // backupERestauraçãoToolStripMenuItem
            // 
            this.backupERestauraçãoToolStripMenuItem.Name = "backupERestauraçãoToolStripMenuItem";
            resources.ApplyResources(this.backupERestauraçãoToolStripMenuItem, "backupERestauraçãoToolStripMenuItem");
            this.backupERestauraçãoToolStripMenuItem.Click += new System.EventHandler(this.backupERestauraçãoToolStripMenuItem_Click);
            // 
            // usuáriosToolStripMenuItem
            // 
            resources.ApplyResources(this.usuáriosToolStripMenuItem, "usuáriosToolStripMenuItem");
            this.usuáriosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadastroDeUsuarioToolStripMenuItem,
            this.alterarSenhaToolStripMenuItem});
            this.usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            // 
            // cadastroDeUsuarioToolStripMenuItem
            // 
            resources.ApplyResources(this.cadastroDeUsuarioToolStripMenuItem, "cadastroDeUsuarioToolStripMenuItem");
            this.cadastroDeUsuarioToolStripMenuItem.Name = "cadastroDeUsuarioToolStripMenuItem";
            this.cadastroDeUsuarioToolStripMenuItem.Click += new System.EventHandler(this.cadastroDeUsuarioToolStripMenuItem_Click);
            // 
            // alterarSenhaToolStripMenuItem
            // 
            resources.ApplyResources(this.alterarSenhaToolStripMenuItem, "alterarSenhaToolStripMenuItem");
            this.alterarSenhaToolStripMenuItem.Name = "alterarSenhaToolStripMenuItem";
            this.alterarSenhaToolStripMenuItem.Click += new System.EventHandler(this.alterarSenhaToolStripMenuItem_Click);
            // 
            // ajudaToolStripMenuItem
            // 
            this.ajudaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manualToolStripMenuItem,
            this.toolStripSeparator1,
            this.sobreOXDevolution20ToolStripMenuItem});
            this.ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            resources.ApplyResources(this.ajudaToolStripMenuItem, "ajudaToolStripMenuItem");
            // 
            // manualToolStripMenuItem
            // 
            this.manualToolStripMenuItem.Name = "manualToolStripMenuItem";
            resources.ApplyResources(this.manualToolStripMenuItem, "manualToolStripMenuItem");
            this.manualToolStripMenuItem.Click += new System.EventHandler(this.manualToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            // 
            // sobreOXDevolution20ToolStripMenuItem
            // 
            this.sobreOXDevolution20ToolStripMenuItem.Name = "sobreOXDevolution20ToolStripMenuItem";
            resources.ApplyResources(this.sobreOXDevolution20ToolStripMenuItem, "sobreOXDevolution20ToolStripMenuItem");
            this.sobreOXDevolution20ToolStripMenuItem.Click += new System.EventHandler(this.sobreOXDevolution20ToolStripMenuItem_Click);
            // 
            // cadastroToolStripMenuItem
            // 
            this.cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            resources.ApplyResources(this.cadastroToolStripMenuItem, "cadastroToolStripMenuItem");
            // 
            // clienteToolStripMenuItem
            // 
            this.clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            resources.ApplyResources(this.clienteToolStripMenuItem, "clienteToolStripMenuItem");
            // 
            // filmesToolStripMenuItem3
            // 
            this.filmesToolStripMenuItem3.Name = "filmesToolStripMenuItem3";
            resources.ApplyResources(this.filmesToolStripMenuItem3, "filmesToolStripMenuItem3");
            // 
            // categoriasToolStripMenuItem2
            // 
            this.categoriasToolStripMenuItem2.Name = "categoriasToolStripMenuItem2";
            resources.ApplyResources(this.categoriasToolStripMenuItem2, "categoriasToolStripMenuItem2");
            // 
            // gênerosToolStripMenuItem2
            // 
            this.gênerosToolStripMenuItem2.Name = "gênerosToolStripMenuItem2";
            resources.ApplyResources(this.gênerosToolStripMenuItem2, "gênerosToolStripMenuItem2");
            // 
            // filmesToolStripMenuItem4
            // 
            this.filmesToolStripMenuItem4.Name = "filmesToolStripMenuItem4";
            resources.ApplyResources(this.filmesToolStripMenuItem4, "filmesToolStripMenuItem4");
            // 
            // consultaToolStripMenuItem
            // 
            this.consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            resources.ApplyResources(this.consultaToolStripMenuItem, "consultaToolStripMenuItem");
            // 
            // cadastroToolStripMenuItem1
            // 
            this.cadastroToolStripMenuItem1.Name = "cadastroToolStripMenuItem1";
            resources.ApplyResources(this.cadastroToolStripMenuItem1, "cadastroToolStripMenuItem1");
            // 
            // filmesToolStripMenuItem5
            // 
            this.filmesToolStripMenuItem5.Name = "filmesToolStripMenuItem5";
            resources.ApplyResources(this.filmesToolStripMenuItem5, "filmesToolStripMenuItem5");
            // 
            // categoriasToolStripMenuItem3
            // 
            this.categoriasToolStripMenuItem3.Name = "categoriasToolStripMenuItem3";
            resources.ApplyResources(this.categoriasToolStripMenuItem3, "categoriasToolStripMenuItem3");
            // 
            // cadastroToolStripMenuItem2
            // 
            this.cadastroToolStripMenuItem2.Name = "cadastroToolStripMenuItem2";
            resources.ApplyResources(this.cadastroToolStripMenuItem2, "cadastroToolStripMenuItem2");
            // 
            // btnCafilme
            // 
            this.btnCafilme.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(this.btnCafilme, "btnCafilme");
            this.btnCafilme.FlatAppearance.BorderSize = 0;
            this.btnCafilme.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnCafilme.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Cyan;
            this.btnCafilme.ForeColor = System.Drawing.Color.White;
            this.btnCafilme.Name = "btnCafilme";
            this.btnCafilme.UseVisualStyleBackColor = false;
            this.btnCafilme.Click += new System.EventHandler(this.btnCadfilme_Click);
            // 
            // btnCadCliente
            // 
            this.btnCadCliente.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(this.btnCadCliente, "btnCadCliente");
            this.btnCadCliente.FlatAppearance.BorderSize = 0;
            this.btnCadCliente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Teal;
            this.btnCadCliente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Cyan;
            this.btnCadCliente.ForeColor = System.Drawing.Color.White;
            this.btnCadCliente.Name = "btnCadCliente";
            this.btnCadCliente.UseVisualStyleBackColor = false;
            this.btnCadCliente.Click += new System.EventHandler(this.btnCadCliente_Click);
            // 
            // tmrDaHora
            // 
            this.tmrDaHora.Enabled = true;
            this.tmrDaHora.Interval = 1000;
            this.tmrDaHora.Tick += new System.EventHandler(this.tmrDaHora_Tick);
            // 
            // bgwHora
            // 
            this.bgwHora.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwHora_DoWork);
            // 
            // totFilmes
            // 
            this.totFilmes.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.totFilmes.ToolTipTitle = "Dados do Filme:";
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = null;
            this.tableAdapterManager.ClienteTableAdapter = null;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.DependenteTableAdapter = null;
            this.tableAdapterManager.GeneroTableAdapter = null;
            this.tableAdapterManager.LocacaoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsuarioTableAdapter = null;
            // 
            // clienteTableAdapter
            // 
            this.clienteTableAdapter.ClearBeforeFill = true;
            // 
            // categoriaTableAdapter
            // 
            this.categoriaTableAdapter.ClearBeforeFill = true;
            // 
            // generoTableAdapter
            // 
            this.generoTableAdapter.ClearBeforeFill = true;
            // 
            // locacaoTableAdapter
            // 
            this.locacaoTableAdapter.ClearBeforeFill = true;
            // 
            // dVDTableAdapter
            // 
            this.dVDTableAdapter.ClearBeforeFill = true;
            // 
            // itemLocacaoTableAdapter
            // 
            this.itemLocacaoTableAdapter.ClearBeforeFill = true;
            // 
            // categoriaBindingSource
            // 
            this.categoriaBindingSource.DataMember = "Categoria";
            this.categoriaBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // depCliTableAdapter1
            // 
            this.depCliTableAdapter1.ClearBeforeFill = true;
            // 
            // frmMenu
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.mnsMenu);
            this.Controls.Add(this.tabMenu);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.pcbUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMenu";
            this.ttpDicas.SetToolTip(this, resources.GetString("$this.ToolTip"));
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMenu_FormClosing);
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.ResizeBegin += new System.EventHandler(this.frmMenu_Resize);
            this.ResizeEnd += new System.EventHandler(this.frmMenu_Resize);
            this.Resize += new System.EventHandler(this.frmMenu_Resize);
            this.tabMenu.ResumeLayout(false);
            this.tabHome.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeadline)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.locacaoDataGridView)).EndInit();
            this.cmsColunasLocacaoCell.ResumeLayout(false);
            this.cmsColunasLocacao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.locacaoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panCalendario.ResumeLayout(false);
            this.tabClientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteDataGridView)).EndInit();
            this.cmsClienteCell.ResumeLayout(false);
            this.cmsColunasCliente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabFilmes.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dVDDataGridView)).EndInit();
            this.cmsFilmesCell.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.generoBindingSource)).EndInit();
            this.cmsColunasFilme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingSource)).EndInit();
            this.panDetalhesDVD.ResumeLayout(false);
            this.panDetalhesDVD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_ImagemPictureBox)).EndInit();
            this.tabViewFil.ResumeLayout(false);
            this.cmsFilmeLiv.ResumeLayout(false);
            this.pnlControleLista.ResumeLayout(false);
            this.pnlControleLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPg)).EndInit();
            this.cmsMenuzinho.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbUser)).EndInit();
            this.mnsMenu.ResumeLayout(false);
            this.mnsMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public System.Windows.Forms.DataGridView locacaoDataGridView;
        public System.Windows.Forms.ToolTip totFilmes;
        public System.Windows.Forms.ComboBox cmbEscolhaList;
        public System.Windows.Forms.TabControl tabMenu;
        public System.Windows.Forms.TabPage tabHome;
        public System.Windows.Forms.TabPage tabFilmes;
        public System.Windows.Forms.TextBox txtPesquisaFilme;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.TabPage tabClientes;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.TextBox txtPesquisaCliente;
        public System.Windows.Forms.MonthCalendar monthCalendar1;
        public System.Windows.Forms.Button btnLocacao;
        public System.Windows.Forms.Button btnFilme;
        public System.Windows.Forms.Button btnCliente;
        public System.Windows.Forms.NotifyIcon nfiBandeja;
        public System.Windows.Forms.ContextMenuStrip cmsMenuzinho;
        public System.Windows.Forms.ToolStripMenuItem adicionarClienteToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem adicionarFilmeToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        public System.Windows.Forms.ContextMenuStrip cmsColunasCliente;
        public System.Windows.Forms.ToolStripMenuItem tsmcliId;
        public System.Windows.Forms.ToolStripMenuItem tsmcliNome;
        public System.Windows.Forms.ToolStripMenuItem tsmcliFone;
        public System.Windows.Forms.ToolStripMenuItem tsmcliFone2;
        public System.Windows.Forms.ToolStripMenuItem tsmcliBairro;
        public System.Windows.Forms.ToolStripMenuItem tsmcliDtNascimento;
        public System.Windows.Forms.ToolStripMenuItem tsmcliEmail;
        public System.Windows.Forms.ToolStripMenuItem tsmcliCidade;
        public System.Windows.Forms.ToolStripMenuItem tsmcliLogradouro;
        public System.Windows.Forms.ContextMenuStrip cmsColunasFilme;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdEstrelas;
        public System.Windows.Forms.BindingSource dVDBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dVDTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.BindingSource clienteBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter clienteTableAdapter;
        public System.Windows.Forms.DataGridView clienteDataGridView;
        public System.Windows.Forms.DataGridView dVDDataGridView;
        public System.Windows.Forms.BindingSource categoriaBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.CategoriaTableAdapter categoriaTableAdapter;
        public System.Windows.Forms.BindingSource generoBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.GeneroTableAdapter generoTableAdapter;
        public System.Windows.Forms.BindingSource locacaoBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter itemLocacaoTableAdapter;
        public System.Windows.Forms.BindingSource categoriaBindingSource1;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdGenDescricao;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdCodigo;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdNomePt;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdProdutora;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdDuracao;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdDiretor;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdAnoLancamento;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdStatus;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdNumeroLocacoes;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdDtCadastro;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdCatId;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdNomeOr;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdImagemCensura;
        public System.Windows.Forms.ToolStripMenuItem tsmcliDtCadastro;
        public System.Windows.Forms.ToolStripMenuItem tsmcliCPF;
        public System.Windows.Forms.ToolStripMenuItem tsmcliQtAlugados;
        public System.Windows.Forms.ContextMenuStrip cmsColunasLocacao;
        public System.Windows.Forms.ToolStripMenuItem tsmlocId;
        public System.Windows.Forms.ToolStripMenuItem tsmlocDtLocacao;
        public System.Windows.Forms.ToolStripMenuItem tsmlocPago;
        public System.Windows.Forms.ToolStripMenuItem tsmlocAtrasos;
        public System.Windows.Forms.ToolStripMenuItem tsmloccliNome;
        public System.Windows.Forms.ToolStripMenuItem tsmlocValorTotal;
        public System.Windows.Forms.Timer timerTour;
        public System.Windows.Forms.ToolStripMenuItem abrirMenuPricipalToolStripMenuItem;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ToolStripMenuItem cadastrosToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem gênerosToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem consultasToolStripMenuItem;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.GroupBox groupBox3;
        public System.Windows.Forms.RadioButton rdbAtrasadas;
        public System.Windows.Forms.RadioButton rdbTodas;
        public System.Windows.Forms.PictureBox pictureBox2;
        public System.Windows.Forms.PictureBox pictureBox3;
        public System.Windows.Forms.Button btnAltCli;
        public System.Windows.Forms.Button btnDelCliente;
        public System.Windows.Forms.Button btnAddCli;
        public System.Windows.Forms.ToolStripMenuItem ffffToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem gênerosToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem2;
        public System.Windows.Forms.ToolStripMenuItem consultasToolStripMenuItem1;
        public System.Windows.Forms.MenuStrip mnsMenu;
        public System.Windows.Forms.ToolStripMenuItem cadastroToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem clienteToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem3;
        public System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem2;
        public System.Windows.Forms.ToolStripMenuItem gênerosToolStripMenuItem2;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem4;
        public System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem cadastroToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem5;
        public System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem3;
        public System.Windows.Forms.ToolStripMenuItem cadastroToolStripMenuItem2;
        public System.Windows.Forms.Button btnCafilme;
        public System.Windows.Forms.Button btnCadCliente;
        public System.Windows.Forms.ToolStripMenuItem cadastrosToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem categoriaToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem6;
        public System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem4;
        public System.Windows.Forms.ToolStripMenuItem gêneroToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem filmesToolStripMenuItem7;
        public System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem locaçãoToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem locaçãoToolStripMenuItem1;
        public System.Windows.Forms.Label lblDaHora;
        public System.Windows.Forms.Timer tmrDaHora;
        public System.Windows.Forms.PictureBox dvd_ImagemPictureBox;
        public System.Windows.Forms.Button btnAltFilme;
        public System.Windows.Forms.Button btnDelFilme;
        public System.Windows.Forms.Button btnAddFilme;
        public System.Windows.Forms.Label dvd_NumeroLocacoesLabel1;
        public System.Windows.Forms.TabPage tabViewFil;
        public System.Windows.Forms.ListView livFilmes;
        public System.Windows.Forms.ImageList imlFilmesLargeIcon;
        public System.Windows.Forms.Panel panCalendario;
        public System.Windows.Forms.Panel panDetalhesDVD;
        public System.Windows.Forms.ContextMenuStrip cmsColunasLocacaoCell;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem14;
        public System.Windows.Forms.ImageList imlSmallIcon;
        public System.Windows.Forms.ToolStripMenuItem ferramentasToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem salvarConfiguracõesToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem resetarConfiguraçõesToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem usuáriosToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem cadastroDeUsuarioToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem alterarSenhaToolStripMenuItem;
        public System.ComponentModel.BackgroundWorker bgwHora;
        public System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.TextBox dvd_SinopseTextBox;
        public System.Windows.Forms.Button btnReservar;
        public System.Windows.Forms.ContextMenuStrip cmsClienteCell;
        public System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem alterarToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem;
        public System.Windows.Forms.ContextMenuStrip cmsFilmesCell;
        public System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem alterarToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem2;
        public System.Windows.Forms.ToolStripMenuItem dependentesToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem tsmCliRg;
        public System.Windows.Forms.ToolStripMenuItem carregarMiniaturasToolStripMenuItem;
        public System.Windows.Forms.Integration.ElementHost elementHost2;
        public System.Windows.Forms.ToolStripMenuItem avançadoToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem scripitNoToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem conexãoBancoDeDadosToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem conexão3ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem conexão1ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem conexão2ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem conexão4ToolStripMenuItem;
        public System.Windows.Forms.Panel pnlControleLista;
        public System.Windows.Forms.NumericUpDown nudPg;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label lblPgFim;
        public System.Windows.Forms.Button btnAnterior;
        public System.Windows.Forms.Button btnProxima;
        public System.Windows.Forms.ToolStripMenuItem dependenteToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem usuarioToolStripMenuItem;
        public System.Windows.Forms.ListView livNivers;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.ComboBox cboPesquisaClientes;
        public System.Windows.Forms.ComboBox cboPesquisaFilmes;
        public System.Windows.Forms.CheckBox chbPesqAutoCli;
        public System.Windows.Forms.CheckBox chbPesqAutoFil;
        public System.Windows.Forms.ToolTip ttpDicas;
        public System.Windows.Forms.ToolStripMenuItem addDeptoolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem locacaotoolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem logofftoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem verDadosClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verDadosDependenteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reservarToolStripMenuItem;
        public System.Windows.Forms.ContextMenuStrip cmsFilmeLiv;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem filmesMaisAlugadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem topClientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem locaçõesAntigasToolStripMenuItem;
        private System.Windows.Forms.Button btnHistoricoLocacoes;
        private System.Windows.Forms.ToolStripMenuItem maisAlugadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem maisVotadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem apelidoToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Id0;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Apelido;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_RG;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_CPF;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_DtNascimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_QtAlugados;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Fone;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Fone2;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Logradouro;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Bairro;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Cidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_DtCadastro;
        private System.Windows.Forms.ToolStripMenuItem mostrarLocaçõesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mostrarLocaçõesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem alterarToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem reservarToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mostrarLocaçõesToolStripMenuItem2;
        private Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter depCliTableAdapter1;
        private System.Windows.Forms.ToolStripMenuItem statusToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem backupERestauraçãoToolStripMenuItem;
        private System.Windows.Forms.DataGridViewImageColumn Atrasado;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn atendente;
        private System.Windows.Forms.DataGridViewTextBoxColumn usr_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dependente;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_Atrasos;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_ValorTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_DtLocacao;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_Pago;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnOk2;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NomePt;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NomeOr;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Censura;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Estrelas;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Produtora;
        private System.Windows.Forms.DataGridViewComboBoxColumn cat_Id;
        private System.Windows.Forms.DataGridViewComboBoxColumn gen_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Duracao;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Diretor;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_AnoLancamento;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NumeroLocacoes;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_DtCadastro;
        private System.Windows.Forms.DataGridViewImageColumn dvd_ImagemCensura;
        private System.Windows.Forms.DataGridViewImageColumn dvd_ImagemEstrelas;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudDeadline;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtPesquisaLocacao;
        private System.Windows.Forms.PictureBox pcbUser;
        private System.Windows.Forms.ToolStripMenuItem ajudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manualToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem sobreOXDevolution20ToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opçõesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fazerLogoffToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem minimizarParaBandejaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem encerrarToolStripMenuItem;
    }
}