namespace XDEvolution.DVD.Filme
{
    partial class frmCadFilme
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
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label dvd_CodigoLabel;
            System.Windows.Forms.Label dvd_NomePtLabel;
            System.Windows.Forms.Label dvd_ProdutoraLabel;
            System.Windows.Forms.Label dvd_DiretorLabel;
            System.Windows.Forms.Label dvd_AnoLancamentoLabel;
            System.Windows.Forms.Label dvd_DuracaoLabel;
            System.Windows.Forms.Label dvd_CensuraLabel;
            System.Windows.Forms.Label dvd_NumeroLocacoesLabel;
            System.Windows.Forms.Label dvd_SinopseLabel;
            System.Windows.Forms.Label dvd_NomeOrLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadFilme));
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.dVDBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dVDTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.categoriaTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.CategoriaTableAdapter();
            this.generoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.GeneroTableAdapter();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.dvd_IdLabel1 = new System.Windows.Forms.Label();
            this.dvd_CodigoNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.dvd_NomePtTextBox = new System.Windows.Forms.TextBox();
            this.dvd_ProdutoraTextBox = new System.Windows.Forms.TextBox();
            this.dvd_DiretorTextBox = new System.Windows.Forms.TextBox();
            this.dvd_AnoLancamentoNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.dvd_EstrelasLabel1 = new System.Windows.Forms.Label();
            this.dvd_DuracaoNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.gpbDadosPrincipais = new System.Windows.Forms.GroupBox();
            this.btnNovaCat = new System.Windows.Forms.Button();
            this.btnNovoGen = new System.Windows.Forms.Button();
            this.dvd_NomeOrTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dvdGenero_cbo = new System.Windows.Forms.ComboBox();
            this.generoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dvdcategoria_cbo = new System.Windows.Forms.ComboBox();
            this.categoriaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gpbDadosAdicionais = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pcbEstrelas = new System.Windows.Forms.PictureBox();
            this.dvd_StatusLabel1 = new System.Windows.Forms.Label();
            this.pcbCensura = new System.Windows.Forms.PictureBox();
            this.dvd_NumeroLocacoesLabel1 = new System.Windows.Forms.Label();
            this.dvd_CensuraDomainUpDown = new System.Windows.Forms.DomainUpDown();
            this.dvd_SinopseTextBox = new System.Windows.Forms.TextBox();
            this.dvd_ImagemPictureBox = new System.Windows.Forms.PictureBox();
            this.btnSourceImg = new System.Windows.Forms.Button();
            this.prbCarregandoDados = new System.Windows.Forms.ProgressBar();
            this.btnImagemNaInternet = new System.Windows.Forms.Button();
            this.ofdEscolheImagem = new System.Windows.Forms.OpenFileDialog();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dVDBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorCountItem1 = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem1 = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem1 = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem1 = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem1 = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem1 = new System.Windows.Forms.ToolStripButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.bgwCarregandoDdos = new System.ComponentModel.BackgroundWorker();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmidadosNaInternet = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiInterfilmescom = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiadorocinemacombr = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCinepop = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblProgress = new System.Windows.Forms.Label();
            this.itemLocacaoTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter();
            this.listaEsperaTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter();
            dvd_CodigoLabel = new System.Windows.Forms.Label();
            dvd_NomePtLabel = new System.Windows.Forms.Label();
            dvd_ProdutoraLabel = new System.Windows.Forms.Label();
            dvd_DiretorLabel = new System.Windows.Forms.Label();
            dvd_AnoLancamentoLabel = new System.Windows.Forms.Label();
            dvd_DuracaoLabel = new System.Windows.Forms.Label();
            dvd_CensuraLabel = new System.Windows.Forms.Label();
            dvd_NumeroLocacoesLabel = new System.Windows.Forms.Label();
            dvd_SinopseLabel = new System.Windows.Forms.Label();
            dvd_NomeOrLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_CodigoNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_AnoLancamentoNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_DuracaoNumericUpDown)).BeginInit();
            this.gpbDadosPrincipais.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.generoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).BeginInit();
            this.gpbDadosAdicionais.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbEstrelas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbCensura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_ImagemPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingNavigator)).BeginInit();
            this.dVDBindingNavigator.SuspendLayout();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dvd_CodigoLabel
            // 
            dvd_CodigoLabel.AutoSize = true;
            dvd_CodigoLabel.ForeColor = System.Drawing.Color.Black;
            dvd_CodigoLabel.Location = new System.Drawing.Point(248, 15);
            dvd_CodigoLabel.Name = "dvd_CodigoLabel";
            dvd_CodigoLabel.Size = new System.Drawing.Size(43, 13);
            dvd_CodigoLabel.TabIndex = 3;
            dvd_CodigoLabel.Text = "Código:";
            // 
            // dvd_NomePtLabel
            // 
            dvd_NomePtLabel.AutoSize = true;
            dvd_NomePtLabel.ForeColor = System.Drawing.Color.Black;
            dvd_NomePtLabel.Location = new System.Drawing.Point(6, 15);
            dvd_NomePtLabel.Name = "dvd_NomePtLabel";
            dvd_NomePtLabel.Size = new System.Drawing.Size(38, 13);
            dvd_NomePtLabel.TabIndex = 5;
            dvd_NomePtLabel.Text = "Título:";
            // 
            // dvd_ProdutoraLabel
            // 
            dvd_ProdutoraLabel.AutoSize = true;
            dvd_ProdutoraLabel.ForeColor = System.Drawing.Color.Black;
            dvd_ProdutoraLabel.Location = new System.Drawing.Point(6, 16);
            dvd_ProdutoraLabel.Name = "dvd_ProdutoraLabel";
            dvd_ProdutoraLabel.Size = new System.Drawing.Size(56, 13);
            dvd_ProdutoraLabel.TabIndex = 7;
            dvd_ProdutoraLabel.Text = "Produtora:";
            // 
            // dvd_DiretorLabel
            // 
            dvd_DiretorLabel.AutoSize = true;
            dvd_DiretorLabel.ForeColor = System.Drawing.Color.Black;
            dvd_DiretorLabel.Location = new System.Drawing.Point(155, 16);
            dvd_DiretorLabel.Name = "dvd_DiretorLabel";
            dvd_DiretorLabel.Size = new System.Drawing.Size(41, 13);
            dvd_DiretorLabel.TabIndex = 11;
            dvd_DiretorLabel.Text = "Diretor:";
            dvd_DiretorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dvd_AnoLancamentoLabel
            // 
            dvd_AnoLancamentoLabel.AutoSize = true;
            dvd_AnoLancamentoLabel.ForeColor = System.Drawing.Color.Black;
            dvd_AnoLancamentoLabel.Location = new System.Drawing.Point(325, 16);
            dvd_AnoLancamentoLabel.Name = "dvd_AnoLancamentoLabel";
            dvd_AnoLancamentoLabel.Size = new System.Drawing.Size(29, 13);
            dvd_AnoLancamentoLabel.TabIndex = 15;
            dvd_AnoLancamentoLabel.Text = "Ano:";
            // 
            // dvd_DuracaoLabel
            // 
            dvd_DuracaoLabel.AutoSize = true;
            dvd_DuracaoLabel.ForeColor = System.Drawing.Color.Black;
            dvd_DuracaoLabel.Location = new System.Drawing.Point(277, 56);
            dvd_DuracaoLabel.Name = "dvd_DuracaoLabel";
            dvd_DuracaoLabel.Size = new System.Drawing.Size(77, 13);
            dvd_DuracaoLabel.TabIndex = 30;
            dvd_DuracaoLabel.Text = "Duração (Min):";
            // 
            // dvd_CensuraLabel
            // 
            dvd_CensuraLabel.AutoSize = true;
            dvd_CensuraLabel.ForeColor = System.Drawing.Color.Black;
            dvd_CensuraLabel.Location = new System.Drawing.Point(390, 16);
            dvd_CensuraLabel.Name = "dvd_CensuraLabel";
            dvd_CensuraLabel.Size = new System.Drawing.Size(49, 13);
            dvd_CensuraLabel.TabIndex = 31;
            dvd_CensuraLabel.Text = "Censura:";
            // 
            // dvd_NumeroLocacoesLabel
            // 
            dvd_NumeroLocacoesLabel.AutoSize = true;
            dvd_NumeroLocacoesLabel.ForeColor = System.Drawing.Color.Black;
            dvd_NumeroLocacoesLabel.Location = new System.Drawing.Point(105, 56);
            dvd_NumeroLocacoesLabel.Name = "dvd_NumeroLocacoesLabel";
            dvd_NumeroLocacoesLabel.Size = new System.Drawing.Size(57, 13);
            dvd_NumeroLocacoesLabel.TabIndex = 45;
            dvd_NumeroLocacoesLabel.Text = "Locações:";
            // 
            // dvd_SinopseLabel
            // 
            dvd_SinopseLabel.AutoSize = true;
            dvd_SinopseLabel.ForeColor = System.Drawing.Color.Black;
            dvd_SinopseLabel.Location = new System.Drawing.Point(6, 102);
            dvd_SinopseLabel.Name = "dvd_SinopseLabel";
            dvd_SinopseLabel.Size = new System.Drawing.Size(48, 13);
            dvd_SinopseLabel.TabIndex = 48;
            dvd_SinopseLabel.Text = "Sinopse:";
            // 
            // dvd_NomeOrLabel
            // 
            dvd_NomeOrLabel.AutoSize = true;
            dvd_NomeOrLabel.ForeColor = System.Drawing.Color.Black;
            dvd_NomeOrLabel.Location = new System.Drawing.Point(6, 59);
            dvd_NomeOrLabel.Name = "dvd_NomeOrLabel";
            dvd_NomeOrLabel.Size = new System.Drawing.Size(76, 13);
            dvd_NomeOrLabel.TabIndex = 10;
            dvd_NomeOrLabel.Text = "Título Original:";
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dVDBindingSource
            // 
            this.dVDBindingSource.DataMember = "DVD";
            this.dVDBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dVDTableAdapter
            // 
            this.dVDTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = this.categoriaTableAdapter;
            this.tableAdapterManager.ClienteTableAdapter = null;
            this.tableAdapterManager.DependenteTableAdapter = null;
            this.tableAdapterManager.GeneroTableAdapter = this.generoTableAdapter;
            this.tableAdapterManager.LocacaoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsuarioTableAdapter = null;
            // 
            // categoriaTableAdapter
            // 
            this.categoriaTableAdapter.ClearBeforeFill = true;
            // 
            // generoTableAdapter
            // 
            this.generoTableAdapter.ClearBeforeFill = true;
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Enabled = false;
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.bindingNavigatorCountItem.Text = "of 0";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Enabled = false;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Enabled = false;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Enabled = false;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Enabled = false;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Enabled = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // dvd_IdLabel1
            // 
            this.dvd_IdLabel1.AutoSize = true;
            this.dvd_IdLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Id", true));
            this.dvd_IdLabel1.Location = new System.Drawing.Point(8, 7);
            this.dvd_IdLabel1.Name = "dvd_IdLabel1";
            this.dvd_IdLabel1.Size = new System.Drawing.Size(31, 13);
            this.dvd_IdLabel1.TabIndex = 0;
            this.dvd_IdLabel1.Text = "0000";
            this.dvd_IdLabel1.TextChanged += new System.EventHandler(this.dvd_IdLabel1_TextChanged_1);
            // 
            // dvd_CodigoNumericUpDown
            // 
            this.dvd_CodigoNumericUpDown.AccessibleName = "1";
            this.dvd_CodigoNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.dVDBindingSource, "dvd_Codigo", true));
            this.dvd_CodigoNumericUpDown.Location = new System.Drawing.Point(251, 32);
            this.dvd_CodigoNumericUpDown.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.dvd_CodigoNumericUpDown.Name = "dvd_CodigoNumericUpDown";
            this.dvd_CodigoNumericUpDown.Size = new System.Drawing.Size(56, 20);
            this.dvd_CodigoNumericUpDown.TabIndex = 1;
            this.ttpDicas.SetToolTip(this.dvd_CodigoNumericUpDown, "Código");
            // 
            // dvd_NomePtTextBox
            // 
            this.dvd_NomePtTextBox.AccessibleName = "1";
            this.dvd_NomePtTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.dvd_NomePtTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_NomePt", true));
            this.dvd_NomePtTextBox.Location = new System.Drawing.Point(9, 32);
            this.dvd_NomePtTextBox.MaxLength = 75;
            this.dvd_NomePtTextBox.Name = "dvd_NomePtTextBox";
            this.dvd_NomePtTextBox.Size = new System.Drawing.Size(206, 20);
            this.dvd_NomePtTextBox.TabIndex = 0;
            this.ttpDicas.SetToolTip(this.dvd_NomePtTextBox, "Titulo do Filme em Português");
            // 
            // dvd_ProdutoraTextBox
            // 
            this.dvd_ProdutoraTextBox.AccessibleName = "1";
            this.dvd_ProdutoraTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.dvd_ProdutoraTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.dvd_ProdutoraTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.dvd_ProdutoraTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Produtora", true));
            this.dvd_ProdutoraTextBox.Location = new System.Drawing.Point(9, 33);
            this.dvd_ProdutoraTextBox.MaxLength = 25;
            this.dvd_ProdutoraTextBox.Name = "dvd_ProdutoraTextBox";
            this.dvd_ProdutoraTextBox.Size = new System.Drawing.Size(122, 20);
            this.dvd_ProdutoraTextBox.TabIndex = 7;
            this.ttpDicas.SetToolTip(this.dvd_ProdutoraTextBox, "Produtora");
            // 
            // dvd_DiretorTextBox
            // 
            this.dvd_DiretorTextBox.AccessibleName = "1";
            this.dvd_DiretorTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.dvd_DiretorTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.dvd_DiretorTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.dvd_DiretorTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Diretor", true));
            this.dvd_DiretorTextBox.Location = new System.Drawing.Point(157, 33);
            this.dvd_DiretorTextBox.MaxLength = 25;
            this.dvd_DiretorTextBox.Name = "dvd_DiretorTextBox";
            this.dvd_DiretorTextBox.Size = new System.Drawing.Size(149, 20);
            this.dvd_DiretorTextBox.TabIndex = 8;
            this.ttpDicas.SetToolTip(this.dvd_DiretorTextBox, "Diretor");
            // 
            // dvd_AnoLancamentoNumericUpDown
            // 
            this.dvd_AnoLancamentoNumericUpDown.AccessibleName = "1";
            this.dvd_AnoLancamentoNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.dVDBindingSource, "dvd_AnoLancamento", true));
            this.dvd_AnoLancamentoNumericUpDown.Location = new System.Drawing.Point(325, 33);
            this.dvd_AnoLancamentoNumericUpDown.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.dvd_AnoLancamentoNumericUpDown.Name = "dvd_AnoLancamentoNumericUpDown";
            this.dvd_AnoLancamentoNumericUpDown.Size = new System.Drawing.Size(49, 20);
            this.dvd_AnoLancamentoNumericUpDown.TabIndex = 9;
            this.ttpDicas.SetToolTip(this.dvd_AnoLancamentoNumericUpDown, "Ano de Lançamento");
            // 
            // dvd_EstrelasLabel1
            // 
            this.dvd_EstrelasLabel1.AutoSize = true;
            this.dvd_EstrelasLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Estrelas", true));
            this.dvd_EstrelasLabel1.Location = new System.Drawing.Point(231, 79);
            this.dvd_EstrelasLabel1.Name = "dvd_EstrelasLabel1";
            this.dvd_EstrelasLabel1.Size = new System.Drawing.Size(35, 13);
            this.dvd_EstrelasLabel1.TabIndex = 20;
            this.dvd_EstrelasLabel1.Text = "label1";
            this.dvd_EstrelasLabel1.TextChanged += new System.EventHandler(this.dvd_EstrelasLabel1_TextChanged);
            // 
            // dvd_DuracaoNumericUpDown
            // 
            this.dvd_DuracaoNumericUpDown.AccessibleName = "1";
            this.dvd_DuracaoNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.dVDBindingSource, "dvd_Duracao", true));
            this.dvd_DuracaoNumericUpDown.Location = new System.Drawing.Point(325, 74);
            this.dvd_DuracaoNumericUpDown.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.dvd_DuracaoNumericUpDown.Name = "dvd_DuracaoNumericUpDown";
            this.dvd_DuracaoNumericUpDown.Size = new System.Drawing.Size(49, 20);
            this.dvd_DuracaoNumericUpDown.TabIndex = 11;
            this.ttpDicas.SetToolTip(this.dvd_DuracaoNumericUpDown, "Tempo de Duração");
            // 
            // gpbDadosPrincipais
            // 
            this.gpbDadosPrincipais.AccessibleName = "c";
            this.gpbDadosPrincipais.Controls.Add(this.btnNovaCat);
            this.gpbDadosPrincipais.Controls.Add(this.btnNovoGen);
            this.gpbDadosPrincipais.Controls.Add(dvd_NomeOrLabel);
            this.gpbDadosPrincipais.Controls.Add(this.dvd_NomeOrTextBox);
            this.gpbDadosPrincipais.Controls.Add(this.label2);
            this.gpbDadosPrincipais.Controls.Add(this.label1);
            this.gpbDadosPrincipais.Controls.Add(this.dvdGenero_cbo);
            this.gpbDadosPrincipais.Controls.Add(this.dvdcategoria_cbo);
            this.gpbDadosPrincipais.Controls.Add(this.dvd_NomePtTextBox);
            this.gpbDadosPrincipais.Controls.Add(dvd_CodigoLabel);
            this.gpbDadosPrincipais.Controls.Add(dvd_NomePtLabel);
            this.gpbDadosPrincipais.Controls.Add(this.dvd_CodigoNumericUpDown);
            this.gpbDadosPrincipais.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpbDadosPrincipais.Location = new System.Drawing.Point(12, 154);
            this.gpbDadosPrincipais.Name = "gpbDadosPrincipais";
            this.gpbDadosPrincipais.Size = new System.Drawing.Size(483, 117);
            this.gpbDadosPrincipais.TabIndex = 32;
            this.gpbDadosPrincipais.TabStop = false;
            this.gpbDadosPrincipais.Text = "Dados Principais";
            // 
            // btnNovaCat
            // 
            this.btnNovaCat.Location = new System.Drawing.Point(448, 75);
            this.btnNovaCat.Name = "btnNovaCat";
            this.btnNovaCat.Size = new System.Drawing.Size(24, 23);
            this.btnNovaCat.TabIndex = 6;
            this.btnNovaCat.Text = "...";
            this.ttpDicas.SetToolTip(this.btnNovaCat, "Cadastrar uma Nova Categoria");
            this.btnNovaCat.UseVisualStyleBackColor = true;
            this.btnNovaCat.Click += new System.EventHandler(this.btnNovaCat_Click);
            // 
            // btnNovoGen
            // 
            this.btnNovoGen.Location = new System.Drawing.Point(448, 31);
            this.btnNovoGen.Name = "btnNovoGen";
            this.btnNovoGen.Size = new System.Drawing.Size(24, 22);
            this.btnNovoGen.TabIndex = 3;
            this.btnNovoGen.Text = "...";
            this.ttpDicas.SetToolTip(this.btnNovoGen, "Cadastrar um Novo Gênero");
            this.btnNovoGen.UseVisualStyleBackColor = true;
            this.btnNovoGen.Click += new System.EventHandler(this.btnNovoGen_Click);
            // 
            // dvd_NomeOrTextBox
            // 
            this.dvd_NomeOrTextBox.AccessibleName = "1";
            this.dvd_NomeOrTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.dvd_NomeOrTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_NomeOr", true));
            this.dvd_NomeOrTextBox.Location = new System.Drawing.Point(9, 76);
            this.dvd_NomeOrTextBox.MaxLength = 75;
            this.dvd_NomeOrTextBox.Name = "dvd_NomeOrTextBox";
            this.dvd_NomeOrTextBox.Size = new System.Drawing.Size(206, 20);
            this.dvd_NomeOrTextBox.TabIndex = 4;
            this.ttpDicas.SetToolTip(this.dvd_NomeOrTextBox, "Título Original");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(231, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Categoria:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(317, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Gênero:";
            // 
            // dvdGenero_cbo
            // 
            this.dvdGenero_cbo.AccessibleName = "1";
            this.dvdGenero_cbo.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.dVDBindingSource, "gen_Id", true));
            this.dvdGenero_cbo.DataSource = this.generoBindingSource;
            this.dvdGenero_cbo.DisplayMember = "gen_Descricao";
            this.dvdGenero_cbo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dvdGenero_cbo.FormattingEnabled = true;
            this.dvdGenero_cbo.Location = new System.Drawing.Point(321, 32);
            this.dvdGenero_cbo.Name = "dvdGenero_cbo";
            this.dvdGenero_cbo.Size = new System.Drawing.Size(121, 21);
            this.dvdGenero_cbo.TabIndex = 2;
            this.ttpDicas.SetToolTip(this.dvdGenero_cbo, "Escolha um Gênero");
            this.dvdGenero_cbo.ValueMember = "gen_Id";
            // 
            // generoBindingSource
            // 
            this.generoBindingSource.DataMember = "Genero";
            this.generoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dvdcategoria_cbo
            // 
            this.dvdcategoria_cbo.AccessibleName = "1";
            this.dvdcategoria_cbo.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.dVDBindingSource, "cat_Id", true));
            this.dvdcategoria_cbo.DataSource = this.categoriaBindingSource;
            this.dvdcategoria_cbo.DisplayMember = "cat_Descricao";
            this.dvdcategoria_cbo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dvdcategoria_cbo.FormattingEnabled = true;
            this.dvdcategoria_cbo.Location = new System.Drawing.Point(234, 76);
            this.dvdcategoria_cbo.Name = "dvdcategoria_cbo";
            this.dvdcategoria_cbo.Size = new System.Drawing.Size(208, 21);
            this.dvdcategoria_cbo.TabIndex = 5;
            this.ttpDicas.SetToolTip(this.dvdcategoria_cbo, "Selecione uma Categoria");
            this.dvdcategoria_cbo.ValueMember = "cat_Id";
            // 
            // categoriaBindingSource
            // 
            this.categoriaBindingSource.DataMember = "Categoria";
            this.categoriaBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // gpbDadosAdicionais
            // 
            this.gpbDadosAdicionais.AccessibleName = "c";
            this.gpbDadosAdicionais.Controls.Add(this.label4);
            this.gpbDadosAdicionais.Controls.Add(dvd_SinopseLabel);
            this.gpbDadosAdicionais.Controls.Add(this.label3);
            this.gpbDadosAdicionais.Controls.Add(this.pcbEstrelas);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_StatusLabel1);
            this.gpbDadosAdicionais.Controls.Add(dvd_NumeroLocacoesLabel);
            this.gpbDadosAdicionais.Controls.Add(this.pcbCensura);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_NumeroLocacoesLabel1);
            this.gpbDadosAdicionais.Controls.Add(dvd_CensuraLabel);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_CensuraDomainUpDown);
            this.gpbDadosAdicionais.Controls.Add(dvd_ProdutoraLabel);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_ProdutoraTextBox);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_DuracaoNumericUpDown);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_EstrelasLabel1);
            this.gpbDadosAdicionais.Controls.Add(dvd_DuracaoLabel);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_DiretorTextBox);
            this.gpbDadosAdicionais.Controls.Add(dvd_DiretorLabel);
            this.gpbDadosAdicionais.Controls.Add(dvd_AnoLancamentoLabel);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_AnoLancamentoNumericUpDown);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_SinopseTextBox);
            this.gpbDadosAdicionais.Controls.Add(this.dvd_ImagemPictureBox);
            this.gpbDadosAdicionais.Controls.Add(this.btnSourceImg);
            this.gpbDadosAdicionais.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpbDadosAdicionais.Location = new System.Drawing.Point(12, 277);
            this.gpbDadosAdicionais.Name = "gpbDadosAdicionais";
            this.gpbDadosAdicionais.Size = new System.Drawing.Size(483, 297);
            this.gpbDadosAdicionais.TabIndex = 34;
            this.gpbDadosAdicionais.TabStop = false;
            this.gpbDadosAdicionais.Text = "Dados Adicionais";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(177, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 13);
            this.label4.TabIndex = 51;
            this.label4.Text = "Classificação:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(6, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 48;
            this.label3.Text = "Status:";
            // 
            // pcbEstrelas
            // 
            this.pcbEstrelas.AccessibleName = "1";
            this.pcbEstrelas.BackColor = System.Drawing.Color.Transparent;
            this.pcbEstrelas.Location = new System.Drawing.Point(196, 74);
            this.pcbEstrelas.Name = "pcbEstrelas";
            this.pcbEstrelas.Size = new System.Drawing.Size(81, 20);
            this.pcbEstrelas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbEstrelas.TabIndex = 38;
            this.pcbEstrelas.TabStop = false;
            this.ttpDicas.SetToolTip(this.pcbEstrelas, "Quantidade de estrelas");
            // 
            // dvd_StatusLabel1
            // 
            this.dvd_StatusLabel1.AutoSize = true;
            this.dvd_StatusLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Status", true));
            this.dvd_StatusLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvd_StatusLabel1.ForeColor = System.Drawing.Color.Red;
            this.dvd_StatusLabel1.Location = new System.Drawing.Point(9, 74);
            this.dvd_StatusLabel1.Name = "dvd_StatusLabel1";
            this.dvd_StatusLabel1.Size = new System.Drawing.Size(47, 20);
            this.dvd_StatusLabel1.TabIndex = 44;
            this.dvd_StatusLabel1.Text = "Livre";
            this.dvd_StatusLabel1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.ttpDicas.SetToolTip(this.dvd_StatusLabel1, "Status Atual desse Filme");
            // 
            // pcbCensura
            // 
            this.pcbCensura.AccessibleName = "1";
            this.pcbCensura.Location = new System.Drawing.Point(393, 32);
            this.pcbCensura.Name = "pcbCensura";
            this.pcbCensura.Size = new System.Drawing.Size(64, 62);
            this.pcbCensura.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbCensura.TabIndex = 33;
            this.pcbCensura.TabStop = false;
            this.ttpDicas.SetToolTip(this.pcbCensura, "Imagem da Censura");
            // 
            // dvd_NumeroLocacoesLabel1
            // 
            this.dvd_NumeroLocacoesLabel1.AutoSize = true;
            this.dvd_NumeroLocacoesLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_NumeroLocacoes", true));
            this.dvd_NumeroLocacoesLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvd_NumeroLocacoesLabel1.ForeColor = System.Drawing.Color.Black;
            this.dvd_NumeroLocacoesLabel1.Location = new System.Drawing.Point(112, 73);
            this.dvd_NumeroLocacoesLabel1.Name = "dvd_NumeroLocacoesLabel1";
            this.dvd_NumeroLocacoesLabel1.Size = new System.Drawing.Size(59, 20);
            this.dvd_NumeroLocacoesLabel1.TabIndex = 46;
            this.dvd_NumeroLocacoesLabel1.Text = "00000";
            this.dvd_NumeroLocacoesLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ttpDicas.SetToolTip(this.dvd_NumeroLocacoesLabel1, "Número de Locações");
            // 
            // dvd_CensuraDomainUpDown
            // 
            this.dvd_CensuraDomainUpDown.DataBindings.Add(new System.Windows.Forms.Binding("SelectedItem", this.dVDBindingSource, "dvd_Censura", true));
            this.dvd_CensuraDomainUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvd_CensuraDomainUpDown.Items.Add("Max");
            this.dvd_CensuraDomainUpDown.Items.Add("18 Anos");
            this.dvd_CensuraDomainUpDown.Items.Add("16 Anos");
            this.dvd_CensuraDomainUpDown.Items.Add("14 Anos");
            this.dvd_CensuraDomainUpDown.Items.Add("12 Anos");
            this.dvd_CensuraDomainUpDown.Items.Add("10 Anos");
            this.dvd_CensuraDomainUpDown.Items.Add("Livre");
            this.dvd_CensuraDomainUpDown.Items.Add("Recomendado");
            this.dvd_CensuraDomainUpDown.Items.Add("Min");
            this.dvd_CensuraDomainUpDown.Location = new System.Drawing.Point(393, 32);
            this.dvd_CensuraDomainUpDown.Name = "dvd_CensuraDomainUpDown";
            this.dvd_CensuraDomainUpDown.ReadOnly = true;
            this.dvd_CensuraDomainUpDown.Size = new System.Drawing.Size(81, 62);
            this.dvd_CensuraDomainUpDown.TabIndex = 10;
            this.dvd_CensuraDomainUpDown.SelectedItemChanged += new System.EventHandler(this.dvd_CensuraDomainUpDown_SelectedItemChanged);
            // 
            // dvd_SinopseTextBox
            // 
            this.dvd_SinopseTextBox.AccessibleName = "1";
            this.dvd_SinopseTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dVDBindingSource, "dvd_Sinopse", true));
            this.dvd_SinopseTextBox.Location = new System.Drawing.Point(9, 120);
            this.dvd_SinopseTextBox.Multiline = true;
            this.dvd_SinopseTextBox.Name = "dvd_SinopseTextBox";
            this.dvd_SinopseTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dvd_SinopseTextBox.Size = new System.Drawing.Size(344, 169);
            this.dvd_SinopseTextBox.TabIndex = 12;
            this.ttpDicas.SetToolTip(this.dvd_SinopseTextBox, "Sinopse do Filme");
            // 
            // dvd_ImagemPictureBox
            // 
            this.dvd_ImagemPictureBox.AccessibleName = "1";
            this.dvd_ImagemPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.dvd_ImagemPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.dVDBindingSource, "dvd_Imagem", true));
            this.dvd_ImagemPictureBox.Location = new System.Drawing.Point(359, 120);
            this.dvd_ImagemPictureBox.Name = "dvd_ImagemPictureBox";
            this.dvd_ImagemPictureBox.Size = new System.Drawing.Size(115, 140);
            this.dvd_ImagemPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.dvd_ImagemPictureBox.TabIndex = 37;
            this.dvd_ImagemPictureBox.TabStop = false;
            this.dvd_ImagemPictureBox.Click += new System.EventHandler(this.dvd_ImagemPictureBox_DoubleClick);
            this.dvd_ImagemPictureBox.DoubleClick += new System.EventHandler(this.dvd_ImagemPictureBox_DoubleClick);
            // 
            // btnSourceImg
            // 
            this.btnSourceImg.AccessibleName = "1";
            this.btnSourceImg.ForeColor = System.Drawing.Color.Black;
            this.btnSourceImg.Location = new System.Drawing.Point(359, 266);
            this.btnSourceImg.Name = "btnSourceImg";
            this.btnSourceImg.Size = new System.Drawing.Size(115, 23);
            this.btnSourceImg.TabIndex = 13;
            this.btnSourceImg.Text = "Procurar Imagem";
            this.ttpDicas.SetToolTip(this.btnSourceImg, "Click para encontrar uma imagem no compitador");
            this.btnSourceImg.UseVisualStyleBackColor = true;
            this.btnSourceImg.Click += new System.EventHandler(this.button1_Click);
            // 
            // prbCarregandoDados
            // 
            this.prbCarregandoDados.Location = new System.Drawing.Point(120, 581);
            this.prbCarregandoDados.Name = "prbCarregandoDados";
            this.prbCarregandoDados.Size = new System.Drawing.Size(245, 10);
            this.prbCarregandoDados.TabIndex = 44;
            // 
            // btnImagemNaInternet
            // 
            this.btnImagemNaInternet.AccessibleName = "1";
            this.btnImagemNaInternet.Location = new System.Drawing.Point(371, 574);
            this.btnImagemNaInternet.Name = "btnImagemNaInternet";
            this.btnImagemNaInternet.Size = new System.Drawing.Size(115, 23);
            this.btnImagemNaInternet.TabIndex = 14;
            this.btnImagemNaInternet.Text = "Imagem da Internet";
            this.ttpDicas.SetToolTip(this.btnImagemNaInternet, "Pesquisar imagem na internet");
            this.btnImagemNaInternet.UseVisualStyleBackColor = true;
            this.btnImagemNaInternet.Click += new System.EventHandler(this.btnImagemNaInternet_Click);
            // 
            // ofdEscolheImagem
            // 
            this.ofdEscolheImagem.Filter = resources.GetString("ofdEscolheImagem.Filter");
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Navy;
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(498, 53);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 38;
            this.pictureBox2.TabStop = false;
            // 
            // btnSalvar
            // 
            this.btnSalvar.AccessibleName = "1";
            this.btnSalvar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSalvar.BackgroundImage")));
            this.btnSalvar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Location = new System.Drawing.Point(219, 7);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(50, 50);
            this.btnSalvar.TabIndex = 17;
            this.ttpDicas.SetToolTip(this.btnSalvar, "Salvar Filme");
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            this.btnSalvar.MouseEnter += new System.EventHandler(this.btnSalvar_MouseEnter);
            this.btnSalvar.MouseLeave += new System.EventHandler(this.btnSalvar_MouseLeave);
            // 
            // btnDel
            // 
            this.btnDel.AccessibleName = "2";
            this.btnDel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDel.BackgroundImage")));
            this.btnDel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDel.FlatAppearance.BorderSize = 0;
            this.btnDel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Location = new System.Drawing.Point(275, 12);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 45);
            this.btnDel.TabIndex = 18;
            this.ttpDicas.SetToolTip(this.btnDel, "Excluir Filme Atual");
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            this.btnDel.MouseEnter += new System.EventHandler(this.btnDel_MouseEnter);
            this.btnDel.MouseLeave += new System.EventHandler(this.btnDel_MouseLeave);
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleName = "1";
            this.btnAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAdd.BackgroundImage")));
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(168, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 16;
            this.ttpDicas.SetToolTip(this.btnAdd, "Novo Filme");
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // dVDBindingNavigator
            // 
            this.dVDBindingNavigator.AccessibleName = "c";
            this.dVDBindingNavigator.AddNewItem = null;
            this.dVDBindingNavigator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dVDBindingNavigator.AutoSize = false;
            this.dVDBindingNavigator.BackColor = System.Drawing.Color.White;
            this.dVDBindingNavigator.BindingSource = this.dVDBindingSource;
            this.dVDBindingNavigator.CanOverflow = false;
            this.dVDBindingNavigator.CountItem = this.bindingNavigatorCountItem1;
            this.dVDBindingNavigator.CountItemFormat = "de {0}";
            this.dVDBindingNavigator.DeleteItem = null;
            this.dVDBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.dVDBindingNavigator.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.dVDBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem1,
            this.bindingNavigatorMovePreviousItem1,
            this.bindingNavigatorSeparator3,
            this.bindingNavigatorPositionItem1,
            this.bindingNavigatorCountItem1,
            this.bindingNavigatorSeparator4,
            this.bindingNavigatorMoveNextItem1,
            this.bindingNavigatorMoveLastItem1});
            this.dVDBindingNavigator.Location = new System.Drawing.Point(147, 60);
            this.dVDBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem1;
            this.dVDBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem1;
            this.dVDBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem1;
            this.dVDBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem1;
            this.dVDBindingNavigator.Name = "dVDBindingNavigator";
            this.dVDBindingNavigator.PositionItem = this.bindingNavigatorPositionItem1;
            this.dVDBindingNavigator.Size = new System.Drawing.Size(213, 25);
            this.dVDBindingNavigator.TabIndex = 19;
            this.dVDBindingNavigator.TabStop = true;
            this.dVDBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorCountItem1
            // 
            this.bindingNavigatorCountItem1.AccessibleName = "0";
            this.bindingNavigatorCountItem1.Name = "bindingNavigatorCountItem1";
            this.bindingNavigatorCountItem1.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem1.Text = "de {0}";
            this.bindingNavigatorCountItem1.ToolTipText = "Total";
            // 
            // bindingNavigatorMoveFirstItem1
            // 
            this.bindingNavigatorMoveFirstItem1.AccessibleName = "0";
            this.bindingNavigatorMoveFirstItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem1.Image")));
            this.bindingNavigatorMoveFirstItem1.Name = "bindingNavigatorMoveFirstItem1";
            this.bindingNavigatorMoveFirstItem1.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem1.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem1.Text = "Move first";
            this.bindingNavigatorMoveFirstItem1.ToolTipText = "Primeiro";
            // 
            // bindingNavigatorMovePreviousItem1
            // 
            this.bindingNavigatorMovePreviousItem1.AccessibleName = "0";
            this.bindingNavigatorMovePreviousItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem1.Image")));
            this.bindingNavigatorMovePreviousItem1.Name = "bindingNavigatorMovePreviousItem1";
            this.bindingNavigatorMovePreviousItem1.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem1.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem1.Text = "Move previous";
            this.bindingNavigatorMovePreviousItem1.ToolTipText = "Anterior";
            // 
            // bindingNavigatorSeparator3
            // 
            this.bindingNavigatorSeparator3.Name = "bindingNavigatorSeparator3";
            this.bindingNavigatorSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem1
            // 
            this.bindingNavigatorPositionItem1.AccessibleName = "0";
            this.bindingNavigatorPositionItem1.AutoSize = false;
            this.bindingNavigatorPositionItem1.Name = "bindingNavigatorPositionItem1";
            this.bindingNavigatorPositionItem1.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem1.Text = "0";
            this.bindingNavigatorPositionItem1.ToolTipText = "Atual";
            // 
            // bindingNavigatorSeparator4
            // 
            this.bindingNavigatorSeparator4.Name = "bindingNavigatorSeparator4";
            this.bindingNavigatorSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem1
            // 
            this.bindingNavigatorMoveNextItem1.AccessibleName = "0";
            this.bindingNavigatorMoveNextItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem1.Image")));
            this.bindingNavigatorMoveNextItem1.Name = "bindingNavigatorMoveNextItem1";
            this.bindingNavigatorMoveNextItem1.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem1.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem1.Text = "Move next";
            this.bindingNavigatorMoveNextItem1.ToolTipText = "Próximo";
            // 
            // bindingNavigatorMoveLastItem1
            // 
            this.bindingNavigatorMoveLastItem1.AccessibleName = "0";
            this.bindingNavigatorMoveLastItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem1.Image")));
            this.bindingNavigatorMoveLastItem1.Name = "bindingNavigatorMoveLastItem1";
            this.bindingNavigatorMoveLastItem1.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem1.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem1.Text = "Move last";
            this.bindingNavigatorMoveLastItem1.ToolTipText = "Último";
            // 
            // panel1
            // 
            this.panel1.AccessibleName = "c";
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.dVDBindingNavigator);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnSalvar);
            this.panel1.Controls.Add(this.dvd_IdLabel1);
            this.panel1.Controls.Add(this.btnDel);
            this.panel1.Location = new System.Drawing.Point(0, 51);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(498, 87);
            this.panel1.TabIndex = 43;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(3, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(131, 24);
            this.lblStatus.TabIndex = 43;
            this.lblStatus.Text = "Consultando...";
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            // 
            // bgwCarregandoDdos
            // 
            this.bgwCarregandoDdos.WorkerReportsProgress = true;
            this.bgwCarregandoDdos.WorkerSupportsCancellation = true;
            this.bgwCarregandoDdos.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwCarregandoDdos_DoWork);
            this.bgwCarregandoDdos.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgwCarregandoDdos_ProgressChanged);
            this.bgwCarregandoDdos.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgwCarregandoDdos_RunWorkerCompleted);
            // 
            // menuStrip1
            // 
            this.menuStrip1.AccessibleName = "c";
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.menuStrip1.ImeMode = System.Windows.Forms.ImeMode.HangulFull;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmidadosNaInternet});
            this.menuStrip1.Location = new System.Drawing.Point(0, 574);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.ShowItemToolTips = true;
            this.menuStrip1.Size = new System.Drawing.Size(498, 24);
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.TabStop = true;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsmidadosNaInternet
            // 
            this.tsmidadosNaInternet.AccessibleName = "1";
            this.tsmidadosNaInternet.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiInterfilmescom,
            this.tsmiadorocinemacombr,
            this.tsmiCinepop,
            this.toolStripMenuItem1,
            this.toolStripMenuItem2,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.toolStripMenuItem7,
            this.toolStripMenuItem8,
            this.toolStripMenuItem9});
            this.tsmidadosNaInternet.Name = "tsmidadosNaInternet";
            this.tsmidadosNaInternet.Size = new System.Drawing.Size(112, 20);
            this.tsmidadosNaInternet.Text = "Dados na Internet";
            this.tsmidadosNaInternet.ToolTipText = "Escolha um site e pesquise os dados na internet";
            // 
            // tsmiInterfilmescom
            // 
            this.tsmiInterfilmescom.Name = "tsmiInterfilmescom";
            this.tsmiInterfilmescom.Size = new System.Drawing.Size(215, 22);
            this.tsmiInterfilmescom.Text = "www.interfilmes.com";
            this.tsmiInterfilmescom.Click += new System.EventHandler(this.tsmiInterfilmescom_Click);
            // 
            // tsmiadorocinemacombr
            // 
            this.tsmiadorocinemacombr.Name = "tsmiadorocinemacombr";
            this.tsmiadorocinemacombr.Size = new System.Drawing.Size(215, 22);
            this.tsmiadorocinemacombr.Text = "www.adorocinema.com.br";
            this.tsmiadorocinemacombr.Click += new System.EventHandler(this.tsmiadorocinemacombr_Click);
            // 
            // tsmiCinepop
            // 
            this.tsmiCinepop.Name = "tsmiCinepop";
            this.tsmiCinepop.Size = new System.Drawing.Size(215, 22);
            this.tsmiCinepop.Text = "www.cinepop.com.br";
            this.tsmiCinepop.Click += new System.EventHandler(this.tsmiCinepop_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem1.Text = "www.allcenter.com.br";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem2.Text = "animeblade.com.br";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem3.Text = "www.animeforces.com";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem4.Text = "www.animes.adv.br";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem5.Text = "cinemaemcena.com.br";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem6.Text = "cineplayers.com";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem7.Text = "epipoca.uol.com.br";
            this.toolStripMenuItem7.Click += new System.EventHandler(this.toolStripMenuItem7_Click);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem8.Text = "www.imdb.pt";
            this.toolStripMenuItem8.Click += new System.EventHandler(this.toolStripMenuItem8_Click);
            // 
            // toolStripMenuItem9
            // 
            this.toolStripMenuItem9.Name = "toolStripMenuItem9";
            this.toolStripMenuItem9.Size = new System.Drawing.Size(215, 22);
            this.toolStripMenuItem9.Text = "www.netmovies.com.br";
            this.toolStripMenuItem9.Click += new System.EventHandler(this.toolStripMenuItem9_Click);
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(121, 571);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(0, 13);
            this.lblProgress.TabIndex = 48;
            // 
            // itemLocacaoTableAdapter1
            // 
            this.itemLocacaoTableAdapter1.ClearBeforeFill = true;
            // 
            // listaEsperaTableAdapter1
            // 
            this.listaEsperaTableAdapter1.ClearBeforeFill = true;
            // 
            // frmCadFilme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(498, 598);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.btnImagemNaInternet);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.prbCarregandoDados);
            this.Controls.Add(this.gpbDadosPrincipais);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.gpbDadosAdicionais);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "frmCadFilme";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Filmes";
            this.Load += new System.EventHandler(this.frmCadFilme_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_CodigoNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_AnoLancamentoNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_DuracaoNumericUpDown)).EndInit();
            this.gpbDadosPrincipais.ResumeLayout(false);
            this.gpbDadosPrincipais.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.generoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).EndInit();
            this.gpbDadosAdicionais.ResumeLayout(false);
            this.gpbDadosAdicionais.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbEstrelas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbCensura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvd_ImagemPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingNavigator)).EndInit();
            this.dVDBindingNavigator.ResumeLayout(false);
            this.dVDBindingNavigator.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label dvd_IdLabel1;
        public System.Windows.Forms.BindingSource dVDBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dVDTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public System.Windows.Forms.Label lblStatus;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        public System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        public System.Windows.Forms.NumericUpDown dvd_CodigoNumericUpDown;
        public System.Windows.Forms.TextBox dvd_NomePtTextBox;
        public System.Windows.Forms.TextBox dvd_ProdutoraTextBox;
        public System.Windows.Forms.TextBox dvd_DiretorTextBox;
        public System.Windows.Forms.NumericUpDown dvd_AnoLancamentoNumericUpDown;
        public System.Windows.Forms.Label dvd_EstrelasLabel1;
        public System.Windows.Forms.NumericUpDown dvd_DuracaoNumericUpDown;
        public System.Windows.Forms.GroupBox gpbDadosPrincipais;
        public System.Windows.Forms.GroupBox gpbDadosAdicionais;
        public System.Windows.Forms.Button btnSourceImg;
        public System.Windows.Forms.OpenFileDialog ofdEscolheImagem;
        public System.Windows.Forms.PictureBox dvd_ImagemPictureBox;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.CategoriaTableAdapter categoriaTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.GeneroTableAdapter generoTableAdapter;
        public System.Windows.Forms.ComboBox dvdcategoria_cbo;
        public System.Windows.Forms.BindingSource generoBindingSource;
        public System.Windows.Forms.ComboBox dvdGenero_cbo;
        public System.Windows.Forms.BindingSource categoriaBindingSource;
        public System.Windows.Forms.PictureBox pictureBox2;
        public System.Windows.Forms.Button btnSalvar;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.DomainUpDown dvd_CensuraDomainUpDown;
        public System.Windows.Forms.PictureBox pcbCensura;
        public System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem1;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem1;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem1;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator3;
        public System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem1;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator4;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem1;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem1;
        public System.Windows.Forms.BindingNavigator dVDBindingNavigator;
        public System.Windows.Forms.PictureBox pcbEstrelas;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label dvd_StatusLabel1;
        public System.Windows.Forms.Label dvd_NumeroLocacoesLabel1;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ToolTip ttpDicas;
        public System.Windows.Forms.Button btnImagemNaInternet;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox dvd_SinopseTextBox;
        public System.Windows.Forms.TextBox dvd_NomeOrTextBox;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.ProgressBar prbCarregandoDados;
        public System.ComponentModel.BackgroundWorker bgwCarregandoDdos;
        public System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripMenuItem tsmidadosNaInternet;
        public System.Windows.Forms.ToolStripMenuItem tsmiCinepop;
        public System.Windows.Forms.ToolStripMenuItem tsmiadorocinemacombr;
        public System.Windows.Forms.ToolStripMenuItem tsmiInterfilmescom;
        public System.Windows.Forms.Label lblProgress;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter itemLocacaoTableAdapter1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter listaEsperaTableAdapter1;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        public System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9;
        private System.Windows.Forms.Button btnNovaCat;
        private System.Windows.Forms.Button btnNovoGen;

    }
}