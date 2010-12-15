namespace XDEvolution.Locacao
{
    partial class frmLoc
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoc));
            this.tabLocacao = new System.Windows.Forms.TabControl();
            this.tabAddCliente = new System.Windows.Forms.TabPage();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCadCli = new System.Windows.Forms.Button();
            this.btnAddLocador = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPesquisaCliente = new System.Windows.Forms.TextBox();
            this.clienteDataGridView = new System.Windows.Forms.DataGridView();
            this.cli_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_RG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Apelido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_CPF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Logradouro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Bairro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Cidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Fone2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_DtNascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_QtAlugados = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cli_Fone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCliente = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmcliId = new System.Windows.Forms.ToolStripMenuItem();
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
            this.tsmcliRG = new System.Windows.Forms.ToolStripMenuItem();
            this.apelidoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.TabAddFilmes = new System.Windows.Forms.TabPage();
            this.btnOk2 = new System.Windows.Forms.Button();
            this.btnCadFilme = new System.Windows.Forms.Button();
            this.radPesquisaNome = new System.Windows.Forms.RadioButton();
            this.radPesquisaCod = new System.Windows.Forms.RadioButton();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPesquisaFilme = new System.Windows.Forms.TextBox();
            this.dVDDataGridView = new System.Windows.Forms.DataGridView();
            this.dvd_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsFilmeCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adicionarÀLocaçãoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoFilmeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mostrarLocaçõesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dvd_NomeOr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Codigo0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_NomePt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_ImagemCensura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.preco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prazo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_NumeroLocacoes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Produtora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Duracao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Diretor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Censura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_AnoLancamento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Estrelas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gen_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cat_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasFilme = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmdvdCodigo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdNomePt = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdDuracao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdDiretor = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdCensura = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdAnoLancamento = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdEstrelas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdGenId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdCatId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdNomeOr = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdPrazo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdPreco = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdvdStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.dVDBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.itemLocacaoDataGridView = new System.Windows.Forms.DataGridView();
            this.dvd_Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsItemCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.excluirItemSelecionadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosFilmeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dvd_Id0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ite_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DVD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DtDevolucao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ite_Valor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasItemLocação = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmlocId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocdvdCodigo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocDVDNome = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlocDtDevolucao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlociteStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlociteValor = new System.Windows.Forms.ToolStripMenuItem();
            this.itemLocacaoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cboPago = new System.Windows.Forms.ComboBox();
            this.loc_IdLabel = new System.Windows.Forms.Label();
            this.cli_NomeLabel = new System.Windows.Forms.Label();
            this.nudTotal = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpDataLocacao = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.btnDelItem = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.clienteTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
            this.dataSetDadosDoBancoAllBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dVDTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
            this.itemLocacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter();
            this.locacaoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.locacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.listaEsperaTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter();
            this.cboDependente = new System.Windows.Forms.ComboBox();
            this.dependenteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.depCliBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.depCliTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter();
            this.chbDependente = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblAtendente = new System.Windows.Forms.Label();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.btnEscolheDep = new System.Windows.Forms.Button();
            this.pcbENiver = new System.Windows.Forms.PictureBox();
            this.pcbNiverDep = new System.Windows.Forms.PictureBox();
            this.cmsClienteCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adicionarÀLocaçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novoClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mostrarLocaçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chbNotinha = new System.Windows.Forms.CheckBox();
            this.chbPesquisaAuto = new System.Windows.Forms.CheckBox();
            this.tabLocacao.SuspendLayout();
            this.tabAddCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clienteDataGridView)).BeginInit();
            this.cmsColunasCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            this.TabAddFilmes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dVDDataGridView)).BeginInit();
            this.cmsFilmeCell.SuspendLayout();
            this.cmsColunasFilme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoDataGridView)).BeginInit();
            this.cmsItemCell.SuspendLayout();
            this.cmsColunasItemLocação.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetDadosDoBancoAllBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.locacaoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depCliBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbENiver)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbNiverDep)).BeginInit();
            this.cmsClienteCell.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabLocacao
            // 
            this.tabLocacao.AccessibleName = "c";
            this.tabLocacao.Controls.Add(this.tabAddCliente);
            this.tabLocacao.Controls.Add(this.TabAddFilmes);
            this.tabLocacao.Location = new System.Drawing.Point(12, 56);
            this.tabLocacao.Name = "tabLocacao";
            this.tabLocacao.SelectedIndex = 0;
            this.tabLocacao.Size = new System.Drawing.Size(440, 186);
            this.tabLocacao.TabIndex = 4;
            // 
            // tabAddCliente
            // 
            this.tabAddCliente.AccessibleName = "c";
            this.tabAddCliente.BackColor = System.Drawing.Color.White;
            this.tabAddCliente.Controls.Add(this.btnOk);
            this.tabAddCliente.Controls.Add(this.btnCadCli);
            this.tabAddCliente.Controls.Add(this.btnAddLocador);
            this.tabAddCliente.Controls.Add(this.label1);
            this.tabAddCliente.Controls.Add(this.txtPesquisaCliente);
            this.tabAddCliente.Controls.Add(this.clienteDataGridView);
            this.tabAddCliente.Location = new System.Drawing.Point(4, 22);
            this.tabAddCliente.Name = "tabAddCliente";
            this.tabAddCliente.Padding = new System.Windows.Forms.Padding(3);
            this.tabAddCliente.Size = new System.Drawing.Size(432, 160);
            this.tabAddCliente.TabIndex = 0;
            this.tabAddCliente.Text = "Cliente";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(212, 28);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(31, 20);
            this.btnOk.TabIndex = 9;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCadCli
            // 
            this.btnCadCli.AccessibleName = "0";
            this.btnCadCli.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadCli.Location = new System.Drawing.Point(377, 28);
            this.btnCadCli.Name = "btnCadCli";
            this.btnCadCli.Size = new System.Drawing.Size(26, 20);
            this.btnCadCli.TabIndex = 2;
            this.btnCadCli.Text = "+";
            this.ttpDicas.SetToolTip(this.btnCadCli, "Cadastrar novo Cliente");
            this.btnCadCli.UseVisualStyleBackColor = true;
            this.btnCadCli.Click += new System.EventHandler(this.btnCadCli_Click);
            // 
            // btnAddLocador
            // 
            this.btnAddLocador.AccessibleName = "1";
            this.btnAddLocador.Location = new System.Drawing.Point(249, 28);
            this.btnAddLocador.Name = "btnAddLocador";
            this.btnAddLocador.Size = new System.Drawing.Size(122, 20);
            this.btnAddLocador.TabIndex = 1;
            this.btnAddLocador.Text = "Adicionar à Locação";
            this.btnAddLocador.UseVisualStyleBackColor = true;
            this.btnAddLocador.Click += new System.EventHandler(this.btnAddLocador_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(3, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Pesquisar por...";
            // 
            // txtPesquisaCliente
            // 
            this.txtPesquisaCliente.AccessibleName = "0";
            this.txtPesquisaCliente.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.txtPesquisaCliente.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtPesquisaCliente.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPesquisaCliente.Location = new System.Drawing.Point(6, 28);
            this.txtPesquisaCliente.MaxLength = 50;
            this.txtPesquisaCliente.Name = "txtPesquisaCliente";
            this.txtPesquisaCliente.Size = new System.Drawing.Size(200, 20);
            this.txtPesquisaCliente.TabIndex = 0;
            this.ttpDicas.SetToolTip(this.txtPesquisaCliente, "Digite o Nome do Cliente desejado");
            this.txtPesquisaCliente.TextChanged += new System.EventHandler(this.txtPesquisaCliente_TextChanged);
            this.txtPesquisaCliente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPesquisaCliente_KeyPress);
            // 
            // clienteDataGridView
            // 
            this.clienteDataGridView.AccessibleName = "1";
            this.clienteDataGridView.AllowUserToAddRows = false;
            this.clienteDataGridView.AllowUserToDeleteRows = false;
            this.clienteDataGridView.AllowUserToOrderColumns = true;
            this.clienteDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.clienteDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.clienteDataGridView.AutoGenerateColumns = false;
            this.clienteDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.clienteDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clienteDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.clienteDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.clienteDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.clienteDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cli_Id,
            this.cli_RG,
            this.cli_Apelido,
            this.cli_Nome,
            this.cli_CPF,
            this.cli_Logradouro,
            this.cli_Bairro,
            this.cli_Cidade,
            this.cli_Email,
            this.cli_Fone2,
            this.cli_DtNascimento,
            this.cli_QtAlugados,
            this.cli_DtCadastro,
            this.cli_Fone});
            this.clienteDataGridView.ContextMenuStrip = this.cmsColunasCliente;
            this.clienteDataGridView.DataSource = this.clienteBindingSource;
            this.clienteDataGridView.Location = new System.Drawing.Point(5, 55);
            this.clienteDataGridView.Name = "clienteDataGridView";
            this.clienteDataGridView.ReadOnly = true;
            this.clienteDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.clienteDataGridView.RowHeadersVisible = false;
            this.clienteDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.clienteDataGridView.Size = new System.Drawing.Size(421, 100);
            this.clienteDataGridView.TabIndex = 3;
            this.ttpDicas.SetToolTip(this.clienteDataGridView, "Duplo-clique Para Adicionar este Cliente");
            this.clienteDataGridView.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.clienteDataGridView_CellContentDoubleClick);
            this.clienteDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.clienteDataGridView_CellContentDoubleClick);
            this.clienteDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.clienteDataGridView_ColumnDisplayIndexChanged);
            // 
            // cli_Id
            // 
            this.cli_Id.DataPropertyName = "cli_Id";
            this.cli_Id.HeaderText = "ID";
            this.cli_Id.Name = "cli_Id";
            this.cli_Id.ReadOnly = true;
            this.cli_Id.Width = 50;
            // 
            // cli_RG
            // 
            this.cli_RG.DataPropertyName = "cli_RG";
            this.cli_RG.HeaderText = "RG";
            this.cli_RG.Name = "cli_RG";
            this.cli_RG.ReadOnly = true;
            this.cli_RG.Visible = false;
            // 
            // cli_Apelido
            // 
            this.cli_Apelido.DataPropertyName = "cli_Apelido";
            this.cli_Apelido.HeaderText = "Apelido";
            this.cli_Apelido.Name = "cli_Apelido";
            this.cli_Apelido.ReadOnly = true;
            this.cli_Apelido.Visible = false;
            // 
            // cli_Nome
            // 
            this.cli_Nome.DataPropertyName = "cli_Nome";
            this.cli_Nome.HeaderText = "Nome";
            this.cli_Nome.Name = "cli_Nome";
            this.cli_Nome.ReadOnly = true;
            this.cli_Nome.Width = 250;
            // 
            // cli_CPF
            // 
            this.cli_CPF.DataPropertyName = "cli_CPF";
            this.cli_CPF.HeaderText = "CPF";
            this.cli_CPF.Name = "cli_CPF";
            this.cli_CPF.ReadOnly = true;
            this.cli_CPF.Visible = false;
            // 
            // cli_Logradouro
            // 
            this.cli_Logradouro.DataPropertyName = "cli_Logradouro";
            this.cli_Logradouro.HeaderText = "Logradouro";
            this.cli_Logradouro.Name = "cli_Logradouro";
            this.cli_Logradouro.ReadOnly = true;
            this.cli_Logradouro.Visible = false;
            // 
            // cli_Bairro
            // 
            this.cli_Bairro.DataPropertyName = "cli_Bairro";
            this.cli_Bairro.HeaderText = "Bairro";
            this.cli_Bairro.Name = "cli_Bairro";
            this.cli_Bairro.ReadOnly = true;
            this.cli_Bairro.Visible = false;
            // 
            // cli_Cidade
            // 
            this.cli_Cidade.DataPropertyName = "cli_Cidade";
            this.cli_Cidade.HeaderText = "Cidade";
            this.cli_Cidade.Name = "cli_Cidade";
            this.cli_Cidade.ReadOnly = true;
            this.cli_Cidade.Visible = false;
            // 
            // cli_Email
            // 
            this.cli_Email.DataPropertyName = "cli_Email";
            this.cli_Email.HeaderText = "Email";
            this.cli_Email.Name = "cli_Email";
            this.cli_Email.ReadOnly = true;
            this.cli_Email.Visible = false;
            // 
            // cli_Fone2
            // 
            this.cli_Fone2.DataPropertyName = "cli_Fone2";
            this.cli_Fone2.HeaderText = "Celular";
            this.cli_Fone2.Name = "cli_Fone2";
            this.cli_Fone2.ReadOnly = true;
            this.cli_Fone2.Visible = false;
            // 
            // cli_DtNascimento
            // 
            this.cli_DtNascimento.DataPropertyName = "cli_DtNascimento";
            this.cli_DtNascimento.HeaderText = "Dt Nascimento";
            this.cli_DtNascimento.Name = "cli_DtNascimento";
            this.cli_DtNascimento.ReadOnly = true;
            this.cli_DtNascimento.Visible = false;
            // 
            // cli_QtAlugados
            // 
            this.cli_QtAlugados.DataPropertyName = "cli_QtAlugados";
            this.cli_QtAlugados.HeaderText = "Qt Locações";
            this.cli_QtAlugados.Name = "cli_QtAlugados";
            this.cli_QtAlugados.ReadOnly = true;
            // 
            // cli_DtCadastro
            // 
            this.cli_DtCadastro.DataPropertyName = "cli_DtCadastro";
            this.cli_DtCadastro.HeaderText = "Dt Cadastro";
            this.cli_DtCadastro.Name = "cli_DtCadastro";
            this.cli_DtCadastro.ReadOnly = true;
            this.cli_DtCadastro.Visible = false;
            // 
            // cli_Fone
            // 
            this.cli_Fone.DataPropertyName = "cli_Fone";
            this.cli_Fone.HeaderText = "Telefone";
            this.cli_Fone.Name = "cli_Fone";
            this.cli_Fone.ReadOnly = true;
            this.cli_Fone.Visible = false;
            // 
            // cmsColunasCliente
            // 
            this.cmsColunasCliente.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmcliId,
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
            this.tsmcliRG,
            this.apelidoToolStripMenuItem});
            this.cmsColunasCliente.Name = "cmsColunas";
            this.cmsColunasCliente.Size = new System.Drawing.Size(182, 290);
            // 
            // tsmcliId
            // 
            this.tsmcliId.Checked = true;
            this.tsmcliId.CheckOnClick = true;
            this.tsmcliId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliId.Name = "tsmcliId";
            this.tsmcliId.Size = new System.Drawing.Size(181, 22);
            this.tsmcliId.Text = "ID";
            this.tsmcliId.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliFone
            // 
            this.tsmcliFone.Checked = true;
            this.tsmcliFone.CheckOnClick = true;
            this.tsmcliFone.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliFone.Name = "tsmcliFone";
            this.tsmcliFone.Size = new System.Drawing.Size(181, 22);
            this.tsmcliFone.Text = "Telefone";
            this.tsmcliFone.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliFone2
            // 
            this.tsmcliFone2.Checked = true;
            this.tsmcliFone2.CheckOnClick = true;
            this.tsmcliFone2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliFone2.Name = "tsmcliFone2";
            this.tsmcliFone2.Size = new System.Drawing.Size(181, 22);
            this.tsmcliFone2.Text = "Celular";
            this.tsmcliFone2.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliBairro
            // 
            this.tsmcliBairro.Checked = true;
            this.tsmcliBairro.CheckOnClick = true;
            this.tsmcliBairro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliBairro.Name = "tsmcliBairro";
            this.tsmcliBairro.Size = new System.Drawing.Size(181, 22);
            this.tsmcliBairro.Text = "Bairro";
            this.tsmcliBairro.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliDtNascimento
            // 
            this.tsmcliDtNascimento.Checked = true;
            this.tsmcliDtNascimento.CheckOnClick = true;
            this.tsmcliDtNascimento.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliDtNascimento.Name = "tsmcliDtNascimento";
            this.tsmcliDtNascimento.Size = new System.Drawing.Size(181, 22);
            this.tsmcliDtNascimento.Text = "Data de Nascimento";
            this.tsmcliDtNascimento.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliEmail
            // 
            this.tsmcliEmail.Checked = true;
            this.tsmcliEmail.CheckOnClick = true;
            this.tsmcliEmail.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliEmail.Name = "tsmcliEmail";
            this.tsmcliEmail.Size = new System.Drawing.Size(181, 22);
            this.tsmcliEmail.Text = "Email";
            this.tsmcliEmail.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliCidade
            // 
            this.tsmcliCidade.Checked = true;
            this.tsmcliCidade.CheckOnClick = true;
            this.tsmcliCidade.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliCidade.Name = "tsmcliCidade";
            this.tsmcliCidade.Size = new System.Drawing.Size(181, 22);
            this.tsmcliCidade.Text = "Cidade";
            this.tsmcliCidade.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliLogradouro
            // 
            this.tsmcliLogradouro.Checked = true;
            this.tsmcliLogradouro.CheckOnClick = true;
            this.tsmcliLogradouro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliLogradouro.Name = "tsmcliLogradouro";
            this.tsmcliLogradouro.Size = new System.Drawing.Size(181, 22);
            this.tsmcliLogradouro.Text = "Logradouro";
            this.tsmcliLogradouro.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliDtCadastro
            // 
            this.tsmcliDtCadastro.Checked = true;
            this.tsmcliDtCadastro.CheckOnClick = true;
            this.tsmcliDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliDtCadastro.Name = "tsmcliDtCadastro";
            this.tsmcliDtCadastro.Size = new System.Drawing.Size(181, 22);
            this.tsmcliDtCadastro.Text = "Data Cadastro";
            this.tsmcliDtCadastro.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliCPF
            // 
            this.tsmcliCPF.Checked = true;
            this.tsmcliCPF.CheckOnClick = true;
            this.tsmcliCPF.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliCPF.Name = "tsmcliCPF";
            this.tsmcliCPF.Size = new System.Drawing.Size(181, 22);
            this.tsmcliCPF.Text = "Cpf";
            this.tsmcliCPF.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliQtAlugados
            // 
            this.tsmcliQtAlugados.Checked = true;
            this.tsmcliQtAlugados.CheckOnClick = true;
            this.tsmcliQtAlugados.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliQtAlugados.Name = "tsmcliQtAlugados";
            this.tsmcliQtAlugados.Size = new System.Drawing.Size(181, 22);
            this.tsmcliQtAlugados.Text = "Qt. Alugados";
            this.tsmcliQtAlugados.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            // 
            // tsmcliRG
            // 
            this.tsmcliRG.Checked = true;
            this.tsmcliRG.CheckOnClick = true;
            this.tsmcliRG.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcliRG.Name = "tsmcliRG";
            this.tsmcliRG.Size = new System.Drawing.Size(181, 22);
            this.tsmcliRG.Text = "Rg";
            this.tsmcliRG.CheckedChanged += new System.EventHandler(this.tsmcliId_CheckedChanged);
            this.tsmcliRG.Click += new System.EventHandler(this.rgToolStripMenuItem_Click);
            // 
            // apelidoToolStripMenuItem
            // 
            this.apelidoToolStripMenuItem.Checked = true;
            this.apelidoToolStripMenuItem.CheckOnClick = true;
            this.apelidoToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.apelidoToolStripMenuItem.Name = "apelidoToolStripMenuItem";
            this.apelidoToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.apelidoToolStripMenuItem.Text = "Apelido";
            // 
            // clienteBindingSource
            // 
            this.clienteBindingSource.DataMember = "Cliente";
            this.clienteBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // TabAddFilmes
            // 
            this.TabAddFilmes.AccessibleName = "c";
            this.TabAddFilmes.AutoScroll = true;
            this.TabAddFilmes.Controls.Add(this.btnOk2);
            this.TabAddFilmes.Controls.Add(this.btnCadFilme);
            this.TabAddFilmes.Controls.Add(this.radPesquisaNome);
            this.TabAddFilmes.Controls.Add(this.radPesquisaCod);
            this.TabAddFilmes.Controls.Add(this.btnAddItem);
            this.TabAddFilmes.Controls.Add(this.label2);
            this.TabAddFilmes.Controls.Add(this.txtPesquisaFilme);
            this.TabAddFilmes.Controls.Add(this.dVDDataGridView);
            this.TabAddFilmes.Location = new System.Drawing.Point(4, 22);
            this.TabAddFilmes.Name = "TabAddFilmes";
            this.TabAddFilmes.Padding = new System.Windows.Forms.Padding(3);
            this.TabAddFilmes.Size = new System.Drawing.Size(432, 160);
            this.TabAddFilmes.TabIndex = 1;
            this.TabAddFilmes.Text = "Filmes";
            this.TabAddFilmes.UseVisualStyleBackColor = true;
            // 
            // btnOk2
            // 
            this.btnOk2.Location = new System.Drawing.Point(212, 29);
            this.btnOk2.Name = "btnOk2";
            this.btnOk2.Size = new System.Drawing.Size(31, 20);
            this.btnOk2.TabIndex = 20;
            this.btnOk2.Text = "OK";
            this.btnOk2.UseVisualStyleBackColor = true;
            this.btnOk2.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnCadFilme
            // 
            this.btnCadFilme.AccessibleName = "0";
            this.btnCadFilme.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadFilme.Location = new System.Drawing.Point(379, 29);
            this.btnCadFilme.Name = "btnCadFilme";
            this.btnCadFilme.Size = new System.Drawing.Size(26, 20);
            this.btnCadFilme.TabIndex = 18;
            this.btnCadFilme.Text = "+";
            this.ttpDicas.SetToolTip(this.btnCadFilme, "Cadastrar novo Filme");
            this.btnCadFilme.UseVisualStyleBackColor = true;
            this.btnCadFilme.Click += new System.EventHandler(this.btnCadFilme_Click);
            // 
            // radPesquisaNome
            // 
            this.radPesquisaNome.AccessibleName = "1";
            this.radPesquisaNome.AutoSize = true;
            this.radPesquisaNome.Location = new System.Drawing.Point(153, 9);
            this.radPesquisaNome.Name = "radPesquisaNome";
            this.radPesquisaNome.Size = new System.Drawing.Size(53, 17);
            this.radPesquisaNome.TabIndex = 15;
            this.radPesquisaNome.Text = "Título";
            this.ttpDicas.SetToolTip(this.radPesquisaNome, "Selecione o tipo de pesquisa");
            this.radPesquisaNome.UseVisualStyleBackColor = true;
            // 
            // radPesquisaCod
            // 
            this.radPesquisaCod.AccessibleName = "1";
            this.radPesquisaCod.AutoSize = true;
            this.radPesquisaCod.Checked = true;
            this.radPesquisaCod.Location = new System.Drawing.Point(89, 9);
            this.radPesquisaCod.Name = "radPesquisaCod";
            this.radPesquisaCod.Size = new System.Drawing.Size(58, 17);
            this.radPesquisaCod.TabIndex = 14;
            this.radPesquisaCod.TabStop = true;
            this.radPesquisaCod.Text = "Código";
            this.ttpDicas.SetToolTip(this.radPesquisaCod, "Selecione o tipo de pesquisa");
            this.radPesquisaCod.UseVisualStyleBackColor = true;
            // 
            // btnAddItem
            // 
            this.btnAddItem.AccessibleName = "1";
            this.btnAddItem.Location = new System.Drawing.Point(249, 29);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(123, 20);
            this.btnAddItem.TabIndex = 17;
            this.btnAddItem.Text = "Adicionar à Locação";
            this.ttpDicas.SetToolTip(this.btnAddItem, "Adicione o item selecionado a locação");
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Pesquisar por...";
            // 
            // txtPesquisaFilme
            // 
            this.txtPesquisaFilme.AccessibleName = "0";
            this.txtPesquisaFilme.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPesquisaFilme.Location = new System.Drawing.Point(6, 29);
            this.txtPesquisaFilme.MaxLength = 50;
            this.txtPesquisaFilme.Name = "txtPesquisaFilme";
            this.txtPesquisaFilme.Size = new System.Drawing.Size(200, 20);
            this.txtPesquisaFilme.TabIndex = 16;
            this.txtPesquisaFilme.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            this.txtPesquisaFilme.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPesquisaFilme_KeyPress);
            // 
            // dVDDataGridView
            // 
            this.dVDDataGridView.AccessibleName = "0";
            this.dVDDataGridView.AllowUserToAddRows = false;
            this.dVDDataGridView.AllowUserToDeleteRows = false;
            this.dVDDataGridView.AllowUserToOrderColumns = true;
            this.dVDDataGridView.AllowUserToResizeRows = false;
            this.dVDDataGridView.AutoGenerateColumns = false;
            this.dVDDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dVDDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dVDDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dVDDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dVDDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dVDDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dvd_Id,
            this.dvd_NomeOr,
            this.dvd_Codigo0,
            this.dvd_NomePt,
            this.dvd_ImagemCensura,
            this.dvd_Status,
            this.preco,
            this.prazo,
            this.dvd_NumeroLocacoes,
            this.dvd_Produtora,
            this.dvd_Duracao,
            this.dvd_Diretor,
            this.dvd_Censura,
            this.dvd_AnoLancamento,
            this.dvd_Estrelas,
            this.dvd_DtCadastro,
            this.gen_Id,
            this.cat_Id});
            this.dVDDataGridView.ContextMenuStrip = this.cmsColunasFilme;
            this.dVDDataGridView.DataSource = this.dVDBindingSource;
            this.dVDDataGridView.Location = new System.Drawing.Point(6, 56);
            this.dVDDataGridView.Name = "dVDDataGridView";
            this.dVDDataGridView.ReadOnly = true;
            this.dVDDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dVDDataGridView.RowHeadersVisible = false;
            this.dVDDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dVDDataGridView.Size = new System.Drawing.Size(420, 100);
            this.dVDDataGridView.TabIndex = 19;
            this.ttpDicas.SetToolTip(this.dVDDataGridView, "Duplo-clique sobre um Item\r\npara adicioná-lo à Lista de Locação");
            this.dVDDataGridView.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dVDDataGridView_CellContentDoubleClick);
            this.dVDDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.clienteDataGridView_ColumnDisplayIndexChanged);
            // 
            // dvd_Id
            // 
            this.dvd_Id.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Id.DataPropertyName = "dvd_Id";
            this.dvd_Id.HeaderText = "ID DVD";
            this.dvd_Id.Name = "dvd_Id";
            this.dvd_Id.ReadOnly = true;
            this.dvd_Id.Visible = false;
            // 
            // cmsFilmeCell
            // 
            this.cmsFilmeCell.AccessibleName = "0";
            this.cmsFilmeCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adicionarÀLocaçãoToolStripMenuItem1,
            this.verDadosToolStripMenuItem2,
            this.novoFilmeToolStripMenuItem,
            this.mostrarLocaçõesToolStripMenuItem1});
            this.cmsFilmeCell.Name = "cmsFilmeCell";
            this.cmsFilmeCell.Size = new System.Drawing.Size(182, 92);
            // 
            // adicionarÀLocaçãoToolStripMenuItem1
            // 
            this.adicionarÀLocaçãoToolStripMenuItem1.AccessibleName = "1";
            this.adicionarÀLocaçãoToolStripMenuItem1.Name = "adicionarÀLocaçãoToolStripMenuItem1";
            this.adicionarÀLocaçãoToolStripMenuItem1.Size = new System.Drawing.Size(181, 22);
            this.adicionarÀLocaçãoToolStripMenuItem1.Text = "Adicionar à Locação";
            this.adicionarÀLocaçãoToolStripMenuItem1.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // verDadosToolStripMenuItem2
            // 
            this.verDadosToolStripMenuItem2.AccessibleName = "0";
            this.verDadosToolStripMenuItem2.Name = "verDadosToolStripMenuItem2";
            this.verDadosToolStripMenuItem2.Size = new System.Drawing.Size(181, 22);
            this.verDadosToolStripMenuItem2.Text = "Ver Dados";
            this.verDadosToolStripMenuItem2.Click += new System.EventHandler(this.verDadosToolStripMenuItem2_Click);
            // 
            // novoFilmeToolStripMenuItem
            // 
            this.novoFilmeToolStripMenuItem.AccessibleName = "1";
            this.novoFilmeToolStripMenuItem.Name = "novoFilmeToolStripMenuItem";
            this.novoFilmeToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.novoFilmeToolStripMenuItem.Text = "Novo Filme";
            this.novoFilmeToolStripMenuItem.Click += new System.EventHandler(this.btnCadFilme_Click);
            // 
            // mostrarLocaçõesToolStripMenuItem1
            // 
            this.mostrarLocaçõesToolStripMenuItem1.Name = "mostrarLocaçõesToolStripMenuItem1";
            this.mostrarLocaçõesToolStripMenuItem1.Size = new System.Drawing.Size(181, 22);
            this.mostrarLocaçõesToolStripMenuItem1.Text = "Mostrar Locações";
            this.mostrarLocaçõesToolStripMenuItem1.Click += new System.EventHandler(this.mostrarLocaçõesToolStripMenuItem1_Click);
            // 
            // dvd_NomeOr
            // 
            this.dvd_NomeOr.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_NomeOr.DataPropertyName = "dvd_NomeOr";
            this.dvd_NomeOr.HeaderText = "Nome Original";
            this.dvd_NomeOr.Name = "dvd_NomeOr";
            this.dvd_NomeOr.ReadOnly = true;
            this.dvd_NomeOr.Visible = false;
            // 
            // dvd_Codigo0
            // 
            this.dvd_Codigo0.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Codigo0.DataPropertyName = "dvd_Codigo";
            this.dvd_Codigo0.HeaderText = "Código";
            this.dvd_Codigo0.Name = "dvd_Codigo0";
            this.dvd_Codigo0.ReadOnly = true;
            this.dvd_Codigo0.Width = 50;
            // 
            // dvd_NomePt
            // 
            this.dvd_NomePt.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_NomePt.DataPropertyName = "dvd_NomePt";
            this.dvd_NomePt.HeaderText = "Nome";
            this.dvd_NomePt.Name = "dvd_NomePt";
            this.dvd_NomePt.ReadOnly = true;
            this.dvd_NomePt.Width = 200;
            // 
            // dvd_ImagemCensura
            // 
            this.dvd_ImagemCensura.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_ImagemCensura.HeaderText = "Censura";
            this.dvd_ImagemCensura.Name = "dvd_ImagemCensura";
            this.dvd_ImagemCensura.ReadOnly = true;
            this.dvd_ImagemCensura.Visible = false;
            // 
            // dvd_Status
            // 
            this.dvd_Status.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Status.DataPropertyName = "dvd_Status";
            this.dvd_Status.HeaderText = "Status";
            this.dvd_Status.Name = "dvd_Status";
            this.dvd_Status.ReadOnly = true;
            this.dvd_Status.Width = 75;
            // 
            // preco
            // 
            this.preco.ContextMenuStrip = this.cmsFilmeCell;
            this.preco.DataPropertyName = "preco";
            this.preco.HeaderText = "Preço";
            this.preco.Name = "preco";
            this.preco.ReadOnly = true;
            this.preco.Visible = false;
            // 
            // prazo
            // 
            this.prazo.ContextMenuStrip = this.cmsFilmeCell;
            this.prazo.DataPropertyName = "prazo";
            this.prazo.HeaderText = "Prazo";
            this.prazo.Name = "prazo";
            this.prazo.ReadOnly = true;
            this.prazo.Width = 75;
            // 
            // dvd_NumeroLocacoes
            // 
            this.dvd_NumeroLocacoes.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_NumeroLocacoes.DataPropertyName = "dvd_NumeroLocacoes";
            this.dvd_NumeroLocacoes.HeaderText = "Nº Locações";
            this.dvd_NumeroLocacoes.Name = "dvd_NumeroLocacoes";
            this.dvd_NumeroLocacoes.ReadOnly = true;
            this.dvd_NumeroLocacoes.Visible = false;
            // 
            // dvd_Produtora
            // 
            this.dvd_Produtora.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Produtora.DataPropertyName = "dvd_Produtora";
            this.dvd_Produtora.HeaderText = "Produtora";
            this.dvd_Produtora.Name = "dvd_Produtora";
            this.dvd_Produtora.ReadOnly = true;
            this.dvd_Produtora.Visible = false;
            // 
            // dvd_Duracao
            // 
            this.dvd_Duracao.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Duracao.DataPropertyName = "dvd_Duracao";
            this.dvd_Duracao.HeaderText = "Duração";
            this.dvd_Duracao.Name = "dvd_Duracao";
            this.dvd_Duracao.ReadOnly = true;
            this.dvd_Duracao.Visible = false;
            // 
            // dvd_Diretor
            // 
            this.dvd_Diretor.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Diretor.DataPropertyName = "dvd_Diretor";
            this.dvd_Diretor.HeaderText = "Diretor";
            this.dvd_Diretor.Name = "dvd_Diretor";
            this.dvd_Diretor.ReadOnly = true;
            this.dvd_Diretor.Visible = false;
            // 
            // dvd_Censura
            // 
            this.dvd_Censura.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Censura.DataPropertyName = "dvd_Censura";
            this.dvd_Censura.HeaderText = "Censura";
            this.dvd_Censura.Name = "dvd_Censura";
            this.dvd_Censura.ReadOnly = true;
            this.dvd_Censura.Visible = false;
            // 
            // dvd_AnoLancamento
            // 
            this.dvd_AnoLancamento.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_AnoLancamento.DataPropertyName = "dvd_AnoLancamento";
            this.dvd_AnoLancamento.HeaderText = "Ano Lançamento";
            this.dvd_AnoLancamento.Name = "dvd_AnoLancamento";
            this.dvd_AnoLancamento.ReadOnly = true;
            this.dvd_AnoLancamento.Visible = false;
            // 
            // dvd_Estrelas
            // 
            this.dvd_Estrelas.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_Estrelas.DataPropertyName = "dvd_Estrelas";
            this.dvd_Estrelas.HeaderText = "Estrelas";
            this.dvd_Estrelas.Name = "dvd_Estrelas";
            this.dvd_Estrelas.ReadOnly = true;
            this.dvd_Estrelas.Visible = false;
            // 
            // dvd_DtCadastro
            // 
            this.dvd_DtCadastro.ContextMenuStrip = this.cmsFilmeCell;
            this.dvd_DtCadastro.DataPropertyName = "dvd_DtCadastro";
            this.dvd_DtCadastro.HeaderText = "Dt Cadastro";
            this.dvd_DtCadastro.Name = "dvd_DtCadastro";
            this.dvd_DtCadastro.ReadOnly = true;
            this.dvd_DtCadastro.Visible = false;
            // 
            // gen_Id
            // 
            this.gen_Id.ContextMenuStrip = this.cmsFilmeCell;
            this.gen_Id.DataPropertyName = "gen_Id";
            this.gen_Id.HeaderText = "Gênero";
            this.gen_Id.Name = "gen_Id";
            this.gen_Id.ReadOnly = true;
            this.gen_Id.Visible = false;
            // 
            // cat_Id
            // 
            this.cat_Id.ContextMenuStrip = this.cmsFilmeCell;
            this.cat_Id.DataPropertyName = "cat_Id";
            this.cat_Id.HeaderText = "Categoria";
            this.cat_Id.Name = "cat_Id";
            this.cat_Id.ReadOnly = true;
            this.cat_Id.Visible = false;
            // 
            // cmsColunasFilme
            // 
            this.cmsColunasFilme.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmdvdCodigo,
            this.tsmdvdNomePt,
            this.tsmdvdDuracao,
            this.tsmdvdDiretor,
            this.tsmdvdCensura,
            this.tsmdvdAnoLancamento,
            this.tsmdvdEstrelas,
            this.tsmdvdDtCadastro,
            this.tsmdvdId,
            this.tsmdvdGenId,
            this.tsmdvdCatId,
            this.tsmdvdNomeOr,
            this.tsmdvdPrazo,
            this.tsmdvdPreco,
            this.tsmdvdStatus});
            this.cmsColunasFilme.Name = "cmsColunasFilme";
            this.cmsColunasFilme.Size = new System.Drawing.Size(185, 334);
            // 
            // tsmdvdCodigo
            // 
            this.tsmdvdCodigo.Checked = true;
            this.tsmdvdCodigo.CheckOnClick = true;
            this.tsmdvdCodigo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdCodigo.Name = "tsmdvdCodigo";
            this.tsmdvdCodigo.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdCodigo.Text = "Código";
            this.tsmdvdCodigo.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdNomePt
            // 
            this.tsmdvdNomePt.Checked = true;
            this.tsmdvdNomePt.CheckOnClick = true;
            this.tsmdvdNomePt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdNomePt.Name = "tsmdvdNomePt";
            this.tsmdvdNomePt.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdNomePt.Text = "Nome em Português";
            this.tsmdvdNomePt.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdDuracao
            // 
            this.tsmdvdDuracao.Checked = true;
            this.tsmdvdDuracao.CheckOnClick = true;
            this.tsmdvdDuracao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdDuracao.Name = "tsmdvdDuracao";
            this.tsmdvdDuracao.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdDuracao.Text = "Duração";
            this.tsmdvdDuracao.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdDiretor
            // 
            this.tsmdvdDiretor.Checked = true;
            this.tsmdvdDiretor.CheckOnClick = true;
            this.tsmdvdDiretor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdDiretor.Name = "tsmdvdDiretor";
            this.tsmdvdDiretor.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdDiretor.Text = "Diretor";
            this.tsmdvdDiretor.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdCensura
            // 
            this.tsmdvdCensura.Checked = true;
            this.tsmdvdCensura.CheckOnClick = true;
            this.tsmdvdCensura.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdCensura.Name = "tsmdvdCensura";
            this.tsmdvdCensura.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdCensura.Text = "Censura";
            this.tsmdvdCensura.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdAnoLancamento
            // 
            this.tsmdvdAnoLancamento.Checked = true;
            this.tsmdvdAnoLancamento.CheckOnClick = true;
            this.tsmdvdAnoLancamento.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdAnoLancamento.Name = "tsmdvdAnoLancamento";
            this.tsmdvdAnoLancamento.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdAnoLancamento.Text = "Ano Lançamento";
            this.tsmdvdAnoLancamento.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdEstrelas
            // 
            this.tsmdvdEstrelas.Checked = true;
            this.tsmdvdEstrelas.CheckOnClick = true;
            this.tsmdvdEstrelas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdEstrelas.Name = "tsmdvdEstrelas";
            this.tsmdvdEstrelas.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdEstrelas.Text = "Estrelas";
            this.tsmdvdEstrelas.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdDtCadastro
            // 
            this.tsmdvdDtCadastro.Checked = true;
            this.tsmdvdDtCadastro.CheckOnClick = true;
            this.tsmdvdDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdDtCadastro.Name = "tsmdvdDtCadastro";
            this.tsmdvdDtCadastro.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdDtCadastro.Text = "Data Cadastro";
            this.tsmdvdDtCadastro.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdId
            // 
            this.tsmdvdId.Checked = true;
            this.tsmdvdId.CheckOnClick = true;
            this.tsmdvdId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdId.Name = "tsmdvdId";
            this.tsmdvdId.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdId.Text = "Identidade";
            this.tsmdvdId.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdGenId
            // 
            this.tsmdvdGenId.Checked = true;
            this.tsmdvdGenId.CheckOnClick = true;
            this.tsmdvdGenId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdGenId.Name = "tsmdvdGenId";
            this.tsmdvdGenId.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdGenId.Text = "Gênero";
            this.tsmdvdGenId.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdCatId
            // 
            this.tsmdvdCatId.Checked = true;
            this.tsmdvdCatId.CheckOnClick = true;
            this.tsmdvdCatId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdCatId.Name = "tsmdvdCatId";
            this.tsmdvdCatId.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdCatId.Text = "Categoria";
            this.tsmdvdCatId.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdNomeOr
            // 
            this.tsmdvdNomeOr.Checked = true;
            this.tsmdvdNomeOr.CheckOnClick = true;
            this.tsmdvdNomeOr.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdNomeOr.Name = "tsmdvdNomeOr";
            this.tsmdvdNomeOr.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdNomeOr.Text = "Nome Original";
            this.tsmdvdNomeOr.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdPrazo
            // 
            this.tsmdvdPrazo.Checked = true;
            this.tsmdvdPrazo.CheckOnClick = true;
            this.tsmdvdPrazo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdPrazo.Name = "tsmdvdPrazo";
            this.tsmdvdPrazo.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdPrazo.Text = "Prazo";
            this.tsmdvdPrazo.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdPreco
            // 
            this.tsmdvdPreco.Checked = true;
            this.tsmdvdPreco.CheckOnClick = true;
            this.tsmdvdPreco.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdPreco.Name = "tsmdvdPreco";
            this.tsmdvdPreco.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdPreco.Text = "Preço";
            this.tsmdvdPreco.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // tsmdvdStatus
            // 
            this.tsmdvdStatus.Checked = true;
            this.tsmdvdStatus.CheckOnClick = true;
            this.tsmdvdStatus.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdvdStatus.Name = "tsmdvdStatus";
            this.tsmdvdStatus.Size = new System.Drawing.Size(184, 22);
            this.tsmdvdStatus.Text = "Status";
            this.tsmdvdStatus.CheckedChanged += new System.EventHandler(this.tsmdvdCodigo_CheckedChanged);
            // 
            // dVDBindingSource
            // 
            this.dVDBindingSource.DataMember = "DVD";
            this.dVDBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // itemLocacaoDataGridView
            // 
            this.itemLocacaoDataGridView.AccessibleName = "1";
            this.itemLocacaoDataGridView.AllowUserToAddRows = false;
            this.itemLocacaoDataGridView.AllowUserToDeleteRows = false;
            this.itemLocacaoDataGridView.AllowUserToOrderColumns = true;
            this.itemLocacaoDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.itemLocacaoDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.itemLocacaoDataGridView.AutoGenerateColumns = false;
            this.itemLocacaoDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.itemLocacaoDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.itemLocacaoDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.itemLocacaoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemLocacaoDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dvd_Codigo,
            this.dvd_Id0,
            this.ite_Id,
            this.DVD,
            this.DtDevolucao,
            this.ite_Valor,
            this.loc_Id});
            this.itemLocacaoDataGridView.ContextMenuStrip = this.cmsColunasItemLocação;
            this.itemLocacaoDataGridView.DataSource = this.itemLocacaoBindingSource;
            this.itemLocacaoDataGridView.GridColor = System.Drawing.Color.CornflowerBlue;
            this.itemLocacaoDataGridView.Location = new System.Drawing.Point(15, 358);
            this.itemLocacaoDataGridView.Name = "itemLocacaoDataGridView";
            this.itemLocacaoDataGridView.ReadOnly = true;
            this.itemLocacaoDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.itemLocacaoDataGridView.RowHeadersVisible = false;
            this.itemLocacaoDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemLocacaoDataGridView.Size = new System.Drawing.Size(433, 170);
            this.itemLocacaoDataGridView.TabIndex = 10;
            this.ttpDicas.SetToolTip(this.itemLocacaoDataGridView, "Lista de Itens da Locação");
            this.itemLocacaoDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.clienteDataGridView_ColumnDisplayIndexChanged);
            // 
            // dvd_Codigo
            // 
            this.dvd_Codigo.ContextMenuStrip = this.cmsItemCell;
            this.dvd_Codigo.DataPropertyName = "Codigo";
            this.dvd_Codigo.HeaderText = "Código";
            this.dvd_Codigo.Name = "dvd_Codigo";
            this.dvd_Codigo.ReadOnly = true;
            this.dvd_Codigo.Width = 50;
            // 
            // cmsItemCell
            // 
            this.cmsItemCell.AccessibleName = "0";
            this.cmsItemCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.excluirItemSelecionadoToolStripMenuItem,
            this.verDadosToolStripMenuItem1,
            this.verDadosFilmeToolStripMenuItem});
            this.cmsItemCell.Name = "cmsItemCell";
            this.cmsItemCell.Size = new System.Drawing.Size(160, 70);
            // 
            // excluirItemSelecionadoToolStripMenuItem
            // 
            this.excluirItemSelecionadoToolStripMenuItem.AccessibleName = "1";
            this.excluirItemSelecionadoToolStripMenuItem.Name = "excluirItemSelecionadoToolStripMenuItem";
            this.excluirItemSelecionadoToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.excluirItemSelecionadoToolStripMenuItem.Text = "Excluir Item";
            this.excluirItemSelecionadoToolStripMenuItem.Click += new System.EventHandler(this.btnDelItem_Click);
            // 
            // verDadosToolStripMenuItem1
            // 
            this.verDadosToolStripMenuItem1.AccessibleName = "1";
            this.verDadosToolStripMenuItem1.Name = "verDadosToolStripMenuItem1";
            this.verDadosToolStripMenuItem1.Size = new System.Drawing.Size(159, 22);
            this.verDadosToolStripMenuItem1.Text = "Ver Dados Item";
            this.verDadosToolStripMenuItem1.Click += new System.EventHandler(this.verDadosToolStripMenuItem1_Click);
            // 
            // verDadosFilmeToolStripMenuItem
            // 
            this.verDadosFilmeToolStripMenuItem.AccessibleName = "0";
            this.verDadosFilmeToolStripMenuItem.Name = "verDadosFilmeToolStripMenuItem";
            this.verDadosFilmeToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.verDadosFilmeToolStripMenuItem.Text = "Ver Dados Filme";
            this.verDadosFilmeToolStripMenuItem.Click += new System.EventHandler(this.verDadosFilmeToolStripMenuItem_Click);
            // 
            // dvd_Id0
            // 
            this.dvd_Id0.ContextMenuStrip = this.cmsItemCell;
            this.dvd_Id0.DataPropertyName = "dvd_Id";
            this.dvd_Id0.HeaderText = "dvd_Id";
            this.dvd_Id0.Name = "dvd_Id0";
            this.dvd_Id0.ReadOnly = true;
            this.dvd_Id0.Visible = false;
            // 
            // ite_Id
            // 
            this.ite_Id.ContextMenuStrip = this.cmsItemCell;
            this.ite_Id.DataPropertyName = "ite_Id";
            this.ite_Id.HeaderText = "ite_Id";
            this.ite_Id.Name = "ite_Id";
            this.ite_Id.ReadOnly = true;
            this.ite_Id.Visible = false;
            // 
            // DVD
            // 
            this.DVD.ContextMenuStrip = this.cmsItemCell;
            this.DVD.DataPropertyName = "DVD";
            this.DVD.HeaderText = "DVD";
            this.DVD.Name = "DVD";
            this.DVD.ReadOnly = true;
            this.DVD.Width = 200;
            // 
            // DtDevolucao
            // 
            this.DtDevolucao.ContextMenuStrip = this.cmsItemCell;
            this.DtDevolucao.DataPropertyName = "ite_DtDevolucao";
            this.DtDevolucao.HeaderText = "Dt Devolução";
            this.DtDevolucao.Name = "DtDevolucao";
            this.DtDevolucao.ReadOnly = true;
            this.DtDevolucao.Width = 110;
            // 
            // ite_Valor
            // 
            this.ite_Valor.ContextMenuStrip = this.cmsItemCell;
            this.ite_Valor.DataPropertyName = "ite_Valor";
            this.ite_Valor.HeaderText = "Valor";
            this.ite_Valor.Name = "ite_Valor";
            this.ite_Valor.ReadOnly = true;
            this.ite_Valor.Width = 50;
            // 
            // loc_Id
            // 
            this.loc_Id.ContextMenuStrip = this.cmsItemCell;
            this.loc_Id.DataPropertyName = "loc_Id";
            this.loc_Id.HeaderText = "Locação Nº";
            this.loc_Id.Name = "loc_Id";
            this.loc_Id.ReadOnly = true;
            this.loc_Id.Visible = false;
            // 
            // cmsColunasItemLocação
            // 
            this.cmsColunasItemLocação.AccessibleName = "0";
            this.cmsColunasItemLocação.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmlocId,
            this.tsmlocdvdCodigo,
            this.tsmlocDVDNome,
            this.tsmlocDtDevolucao,
            this.tsmlociteStatus,
            this.tsmlociteValor});
            this.cmsColunasItemLocação.Name = "cmsColunasItemLocação";
            this.cmsColunasItemLocação.Size = new System.Drawing.Size(158, 136);
            // 
            // tsmlocId
            // 
            this.tsmlocId.AccessibleName = "0";
            this.tsmlocId.Checked = true;
            this.tsmlocId.CheckOnClick = true;
            this.tsmlocId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocId.Name = "tsmlocId";
            this.tsmlocId.Size = new System.Drawing.Size(157, 22);
            this.tsmlocId.Text = "Locação Nº";
            this.tsmlocId.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocdvdCodigo
            // 
            this.tsmlocdvdCodigo.AccessibleName = "0";
            this.tsmlocdvdCodigo.Checked = true;
            this.tsmlocdvdCodigo.CheckOnClick = true;
            this.tsmlocdvdCodigo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocdvdCodigo.Name = "tsmlocdvdCodigo";
            this.tsmlocdvdCodigo.Size = new System.Drawing.Size(157, 22);
            this.tsmlocdvdCodigo.Text = "Código";
            this.tsmlocdvdCodigo.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocDVDNome
            // 
            this.tsmlocDVDNome.AccessibleName = "0";
            this.tsmlocDVDNome.Checked = true;
            this.tsmlocDVDNome.CheckOnClick = true;
            this.tsmlocDVDNome.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocDVDNome.Name = "tsmlocDVDNome";
            this.tsmlocDVDNome.Size = new System.Drawing.Size(157, 22);
            this.tsmlocDVDNome.Text = "Nome";
            this.tsmlocDVDNome.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlocDtDevolucao
            // 
            this.tsmlocDtDevolucao.AccessibleName = "0";
            this.tsmlocDtDevolucao.Checked = true;
            this.tsmlocDtDevolucao.CheckOnClick = true;
            this.tsmlocDtDevolucao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocDtDevolucao.Name = "tsmlocDtDevolucao";
            this.tsmlocDtDevolucao.Size = new System.Drawing.Size(157, 22);
            this.tsmlocDtDevolucao.Text = "Data Devolução";
            this.tsmlocDtDevolucao.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlociteStatus
            // 
            this.tsmlociteStatus.AccessibleName = "0";
            this.tsmlociteStatus.Checked = true;
            this.tsmlociteStatus.CheckOnClick = true;
            this.tsmlociteStatus.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlociteStatus.Name = "tsmlociteStatus";
            this.tsmlociteStatus.Size = new System.Drawing.Size(157, 22);
            this.tsmlociteStatus.Text = "Status";
            this.tsmlociteStatus.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlociteValor
            // 
            this.tsmlociteValor.AccessibleName = "0";
            this.tsmlociteValor.Checked = true;
            this.tsmlociteValor.CheckOnClick = true;
            this.tsmlociteValor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlociteValor.Name = "tsmlociteValor";
            this.tsmlociteValor.Size = new System.Drawing.Size(157, 22);
            this.tsmlociteValor.Text = "Valor";
            this.tsmlociteValor.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // itemLocacaoBindingSource
            // 
            this.itemLocacaoBindingSource.DataMember = "ItemLocacao";
            this.itemLocacaoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // cboPago
            // 
            this.cboPago.AccessibleName = "1";
            this.cboPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPago.FormattingEnabled = true;
            this.cboPago.Items.AddRange(new object[] {
            "Pago",
            "A Pagar na Entrega"});
            this.cboPago.Location = new System.Drawing.Point(162, 273);
            this.cboPago.Name = "cboPago";
            this.cboPago.Size = new System.Drawing.Size(152, 21);
            this.cboPago.TabIndex = 4;
            this.ttpDicas.SetToolTip(this.cboPago, "Selecione uma opção");
            // 
            // loc_IdLabel
            // 
            this.loc_IdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loc_IdLabel.ForeColor = System.Drawing.Color.Red;
            this.loc_IdLabel.Location = new System.Drawing.Point(88, 277);
            this.loc_IdLabel.Name = "loc_IdLabel";
            this.loc_IdLabel.Size = new System.Drawing.Size(68, 13);
            this.loc_IdLabel.TabIndex = 11;
            // 
            // cli_NomeLabel
            // 
            this.cli_NomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cli_NomeLabel.ForeColor = System.Drawing.Color.Blue;
            this.cli_NomeLabel.Location = new System.Drawing.Point(63, 300);
            this.cli_NomeLabel.Name = "cli_NomeLabel";
            this.cli_NomeLabel.Size = new System.Drawing.Size(296, 20);
            this.cli_NomeLabel.TabIndex = 12;
            this.cli_NomeLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.ttpDicas.SetToolTip(this.cli_NomeLabel, "Nome Cliente");
            // 
            // nudTotal
            // 
            this.nudTotal.AccessibleName = "1";
            this.nudTotal.DecimalPlaces = 2;
            this.nudTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudTotal.Location = new System.Drawing.Point(365, 307);
            this.nudTotal.Name = "nudTotal";
            this.nudTotal.Size = new System.Drawing.Size(83, 44);
            this.nudTotal.TabIndex = 9;
            this.nudTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ttpDicas.SetToolTip(this.nudTotal, "Preço total");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(326, 331);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Total:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 304);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Cliente:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 277);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Locação Nº:";
            // 
            // dtpDataLocacao
            // 
            this.dtpDataLocacao.AccessibleName = "1";
            this.dtpDataLocacao.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataLocacao.Location = new System.Drawing.Point(365, 273);
            this.dtpDataLocacao.Name = "dtpDataLocacao";
            this.dtpDataLocacao.Size = new System.Drawing.Size(83, 20);
            this.dtpDataLocacao.TabIndex = 5;
            this.ttpDicas.SetToolTip(this.dtpDataLocacao, "Selecione a data da locação");
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(326, 277);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "Data:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(467, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // btnFinalizar
            // 
            this.btnFinalizar.AccessibleName = "1";
            this.btnFinalizar.Location = new System.Drawing.Point(156, 554);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(158, 23);
            this.btnFinalizar.TabIndex = 12;
            this.btnFinalizar.Text = "Finalizar Locação";
            this.ttpDicas.SetToolTip(this.btnFinalizar, "Finalizar Locação");
            this.btnFinalizar.UseVisualStyleBackColor = true;
            this.btnFinalizar.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDelItem
            // 
            this.btnDelItem.AccessibleName = "1";
            this.btnDelItem.Location = new System.Drawing.Point(12, 554);
            this.btnDelItem.Name = "btnDelItem";
            this.btnDelItem.Size = new System.Drawing.Size(138, 23);
            this.btnDelItem.TabIndex = 11;
            this.btnDelItem.Text = "Excluir Item Selecionado";
            this.ttpDicas.SetToolTip(this.btnDelItem, "Excluir item selecionado");
            this.btnDelItem.UseVisualStyleBackColor = true;
            this.btnDelItem.Click += new System.EventHandler(this.btnDelItem_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.AccessibleName = "1";
            this.btnCancelar.Location = new System.Drawing.Point(320, 554);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(128, 23);
            this.btnCancelar.TabIndex = 13;
            this.btnCancelar.Text = "Cancelar";
            this.ttpDicas.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.button2_Click);
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = null;
            this.tableAdapterManager.ClienteTableAdapter = this.clienteTableAdapter;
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
            // dataSetDadosDoBancoAllBindingSource
            // 
            this.dataSetDadosDoBancoAllBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            this.dataSetDadosDoBancoAllBindingSource.Position = 0;
            // 
            // dVDTableAdapter
            // 
            this.dVDTableAdapter.ClearBeforeFill = true;
            // 
            // itemLocacaoTableAdapter
            // 
            this.itemLocacaoTableAdapter.ClearBeforeFill = true;
            // 
            // locacaoBindingSource
            // 
            this.locacaoBindingSource.DataMember = "Locacao";
            this.locacaoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // locacaoTableAdapter
            // 
            this.locacaoTableAdapter.ClearBeforeFill = true;
            // 
            // listaEsperaTableAdapter
            // 
            this.listaEsperaTableAdapter.ClearBeforeFill = true;
            // 
            // cboDependente
            // 
            this.cboDependente.AccessibleName = "1";
            this.cboDependente.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.dependenteBindingSource, "dep_Id", true));
            this.cboDependente.DataSource = this.depCliBindingSource;
            this.cboDependente.DisplayMember = "dep_Nome";
            this.cboDependente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDependente.FormattingEnabled = true;
            this.cboDependente.Location = new System.Drawing.Point(117, 327);
            this.cboDependente.Name = "cboDependente";
            this.cboDependente.Size = new System.Drawing.Size(179, 21);
            this.cboDependente.TabIndex = 7;
            this.ttpDicas.SetToolTip(this.cboDependente, "Selecione um dependente");
            this.cboDependente.ValueMember = "dep_Id";
            this.cboDependente.Visible = false;
            this.cboDependente.SelectedValueChanged += new System.EventHandler(this.cboDependente_SelectedValueChanged);
            // 
            // dependenteBindingSource
            // 
            this.dependenteBindingSource.DataMember = "Dependente";
            this.dependenteBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // depCliBindingSource
            // 
            this.depCliBindingSource.DataMember = "DepCli";
            this.depCliBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // depCliTableAdapter
            // 
            this.depCliTableAdapter.ClearBeforeFill = true;
            // 
            // chbDependente
            // 
            this.chbDependente.AccessibleName = "1";
            this.chbDependente.AutoSize = true;
            this.chbDependente.Location = new System.Drawing.Point(10, 329);
            this.chbDependente.Name = "chbDependente";
            this.chbDependente.Size = new System.Drawing.Size(88, 17);
            this.chbDependente.TabIndex = 6;
            this.chbDependente.Text = "Dependente:";
            this.ttpDicas.SetToolTip(this.chbDependente, "Clique aqui para escolher um Dependente");
            this.chbDependente.UseVisualStyleBackColor = true;
            this.chbDependente.CheckedChanged += new System.EventHandler(this.chbDependente_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 251);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Atendente:";
            // 
            // lblAtendente
            // 
            this.lblAtendente.AutoEllipsis = true;
            this.lblAtendente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAtendente.Location = new System.Drawing.Point(80, 251);
            this.lblAtendente.Name = "lblAtendente";
            this.lblAtendente.Size = new System.Drawing.Size(110, 13);
            this.lblAtendente.TabIndex = 27;
            // 
            // btnEscolheDep
            // 
            this.btnEscolheDep.AccessibleName = "1";
            this.btnEscolheDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEscolheDep.Location = new System.Drawing.Point(300, 326);
            this.btnEscolheDep.Name = "btnEscolheDep";
            this.btnEscolheDep.Size = new System.Drawing.Size(26, 23);
            this.btnEscolheDep.TabIndex = 8;
            this.btnEscolheDep.Text = "+";
            this.ttpDicas.SetToolTip(this.btnEscolheDep, "Escolher novo Dependente para o Cliente atual");
            this.btnEscolheDep.UseVisualStyleBackColor = true;
            this.btnEscolheDep.Visible = false;
            this.btnEscolheDep.Click += new System.EventHandler(this.btnEscolheDep_Click);
            // 
            // pcbENiver
            // 
            this.pcbENiver.Image = ((System.Drawing.Image)(resources.GetObject("pcbENiver.Image")));
            this.pcbENiver.Location = new System.Drawing.Point(334, 296);
            this.pcbENiver.Name = "pcbENiver";
            this.pcbENiver.Size = new System.Drawing.Size(30, 27);
            this.pcbENiver.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbENiver.TabIndex = 29;
            this.pcbENiver.TabStop = false;
            this.pcbENiver.Visible = false;
            // 
            // pcbNiverDep
            // 
            this.pcbNiverDep.Image = ((System.Drawing.Image)(resources.GetObject("pcbNiverDep.Image")));
            this.pcbNiverDep.Location = new System.Drawing.Point(92, 326);
            this.pcbNiverDep.Name = "pcbNiverDep";
            this.pcbNiverDep.Size = new System.Drawing.Size(21, 22);
            this.pcbNiverDep.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbNiverDep.TabIndex = 30;
            this.pcbNiverDep.TabStop = false;
            this.pcbNiverDep.Visible = false;
            // 
            // cmsClienteCell
            // 
            this.cmsClienteCell.AccessibleName = "0";
            this.cmsClienteCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adicionarÀLocaçãoToolStripMenuItem,
            this.novoClienteToolStripMenuItem,
            this.verDadosToolStripMenuItem,
            this.mostrarLocaçõesToolStripMenuItem});
            this.cmsClienteCell.Name = "cmsClienteCell";
            this.cmsClienteCell.Size = new System.Drawing.Size(179, 92);
            // 
            // adicionarÀLocaçãoToolStripMenuItem
            // 
            this.adicionarÀLocaçãoToolStripMenuItem.AccessibleName = "1";
            this.adicionarÀLocaçãoToolStripMenuItem.Name = "adicionarÀLocaçãoToolStripMenuItem";
            this.adicionarÀLocaçãoToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.adicionarÀLocaçãoToolStripMenuItem.Text = "Adicionar à locação";
            this.adicionarÀLocaçãoToolStripMenuItem.Click += new System.EventHandler(this.btnAddLocador_Click);
            // 
            // novoClienteToolStripMenuItem
            // 
            this.novoClienteToolStripMenuItem.AccessibleName = "1";
            this.novoClienteToolStripMenuItem.Name = "novoClienteToolStripMenuItem";
            this.novoClienteToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.novoClienteToolStripMenuItem.Text = "Novo Cliente";
            this.novoClienteToolStripMenuItem.Click += new System.EventHandler(this.btnCadCli_Click);
            // 
            // verDadosToolStripMenuItem
            // 
            this.verDadosToolStripMenuItem.AccessibleName = "0";
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.verDadosToolStripMenuItem.Text = "Ver Dados";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // mostrarLocaçõesToolStripMenuItem
            // 
            this.mostrarLocaçõesToolStripMenuItem.Name = "mostrarLocaçõesToolStripMenuItem";
            this.mostrarLocaçõesToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.mostrarLocaçõesToolStripMenuItem.Text = "Mostrar Locações";
            this.mostrarLocaçõesToolStripMenuItem.Click += new System.EventHandler(this.mostrarLocaçõesToolStripMenuItem_Click);
            // 
            // chbNotinha
            // 
            this.chbNotinha.AutoSize = true;
            this.chbNotinha.Location = new System.Drawing.Point(370, 534);
            this.chbNotinha.Name = "chbNotinha";
            this.chbNotinha.Size = new System.Drawing.Size(78, 17);
            this.chbNotinha.TabIndex = 31;
            this.chbNotinha.Text = "Gerar Nota";
            this.chbNotinha.UseVisualStyleBackColor = true;
            this.chbNotinha.CheckedChanged += new System.EventHandler(this.chbNotinha_CheckedChanged);
            // 
            // chbPesquisaAuto
            // 
            this.chbPesquisaAuto.Location = new System.Drawing.Point(168, 58);
            this.chbPesquisaAuto.Name = "chbPesquisaAuto";
            this.chbPesquisaAuto.Size = new System.Drawing.Size(183, 17);
            this.chbPesquisaAuto.TabIndex = 20;
            this.chbPesquisaAuto.Text = "Pesquisa automática";
            this.chbPesquisaAuto.UseVisualStyleBackColor = true;
            // 
            // frmLoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(467, 578);
            this.Controls.Add(this.chbPesquisaAuto);
            this.Controls.Add(this.pcbNiverDep);
            this.Controls.Add(this.pcbENiver);
            this.Controls.Add(this.btnEscolheDep);
            this.Controls.Add(this.lblAtendente);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.chbDependente);
            this.Controls.Add(this.chbNotinha);
            this.Controls.Add(this.cboDependente);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dtpDataLocacao);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cli_NomeLabel);
            this.Controls.Add(this.btnDelItem);
            this.Controls.Add(this.btnFinalizar);
            this.Controls.Add(this.loc_IdLabel);
            this.Controls.Add(this.itemLocacaoDataGridView);
            this.Controls.Add(this.cboPago);
            this.Controls.Add(this.nudTotal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tabLocacao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmLoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Locações";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmLoc_FormClosing);
            this.Load += new System.EventHandler(this.frmLoc_Load);
            this.tabLocacao.ResumeLayout(false);
            this.tabAddCliente.ResumeLayout(false);
            this.tabAddCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clienteDataGridView)).EndInit();
            this.cmsColunasCliente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            this.TabAddFilmes.ResumeLayout(false);
            this.TabAddFilmes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dVDDataGridView)).EndInit();
            this.cmsFilmeCell.ResumeLayout(false);
            this.cmsColunasFilme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dVDBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoDataGridView)).EndInit();
            this.cmsItemCell.ResumeLayout(false);
            this.cmsColunasItemLocação.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSetDadosDoBancoAllBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.locacaoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depCliBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbENiver)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbNiverDep)).EndInit();
            this.cmsClienteCell.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        public System.Windows.Forms.TextBox txtPesquisaFilme;
        public System.Windows.Forms.RadioButton radPesquisaNome;
        public System.Windows.Forms.RadioButton radPesquisaCod;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter clienteTableAdapter;
        public System.Windows.Forms.BindingSource clienteBindingSource;
        public System.Windows.Forms.TabControl tabLocacao;
        public System.Windows.Forms.TabPage TabAddFilmes;
        public System.Windows.Forms.TabPage tabAddCliente;
        public System.Windows.Forms.DataGridView clienteDataGridView;
        public System.Windows.Forms.BindingSource dataSetDadosDoBancoAllBindingSource;
        public System.Windows.Forms.BindingSource dVDBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dVDTableAdapter;
        public System.Windows.Forms.DataGridView dVDDataGridView;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtPesquisaCliente;
        public System.Windows.Forms.Label label2;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter itemLocacaoTableAdapter;
        public System.Windows.Forms.DataGridView itemLocacaoDataGridView;
        public System.Windows.Forms.BindingSource locacaoBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter;
        public System.Windows.Forms.ComboBox cboPago;
        public System.Windows.Forms.Label loc_IdLabel;
        public System.Windows.Forms.Label cli_NomeLabel;
        public System.Windows.Forms.NumericUpDown nudTotal;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.DateTimePicker dtpDataLocacao;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.BindingSource itemLocacaoBindingSource;
        public System.Windows.Forms.ContextMenuStrip cmsColunasItemLocação;
        public System.Windows.Forms.ToolStripMenuItem tsmlocId;
        public System.Windows.Forms.ToolStripMenuItem tsmlocdvdCodigo;
        public System.Windows.Forms.ToolStripMenuItem tsmlocDVDNome;
        public System.Windows.Forms.ToolStripMenuItem tsmlocDtDevolucao;
        public System.Windows.Forms.ToolStripMenuItem tsmlociteStatus;
        public System.Windows.Forms.ToolStripMenuItem tsmlociteValor;
        public System.Windows.Forms.ContextMenuStrip cmsColunasFilme;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdCodigo;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdNomePt;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdDuracao;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdDiretor;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdCensura;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdAnoLancamento;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdEstrelas;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdDtCadastro;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdId;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdGenId;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdCatId;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdNomeOr;
        public System.Windows.Forms.ContextMenuStrip cmsColunasCliente;
        public System.Windows.Forms.ToolStripMenuItem tsmcliFone;
        public System.Windows.Forms.ToolStripMenuItem tsmcliFone2;
        public System.Windows.Forms.ToolStripMenuItem tsmcliBairro;
        public System.Windows.Forms.ToolStripMenuItem tsmcliDtNascimento;
        public System.Windows.Forms.ToolStripMenuItem tsmcliEmail;
        public System.Windows.Forms.ToolStripMenuItem tsmcliCidade;
        public System.Windows.Forms.ToolStripMenuItem tsmcliLogradouro;
        public System.Windows.Forms.ToolStripMenuItem tsmcliDtCadastro;
        public System.Windows.Forms.ToolStripMenuItem tsmcliCPF;
        public System.Windows.Forms.ToolStripMenuItem tsmcliQtAlugados;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdPrazo;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdPreco;
        public System.Windows.Forms.Button btnAddLocador;
        public System.Windows.Forms.Button btnAddItem;

        public System.Windows.Forms.DataGridViewTextBoxColumn ite_Status;
        public System.Windows.Forms.ToolStripMenuItem tsmcliId;
        public System.Windows.Forms.ToolStripMenuItem tsmdvdStatus;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Button btnFinalizar;
        public System.Windows.Forms.Button btnDelItem;
        public System.Windows.Forms.Button btnCancelar;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter listaEsperaTableAdapter;
        public System.Windows.Forms.ComboBox cboDependente;
        public System.Windows.Forms.BindingSource dependenteBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter depCliTableAdapter;
        public System.Windows.Forms.CheckBox chbDependente;
        public System.Windows.Forms.Label label7;
        public System.Windows.Forms.Label lblAtendente;
        public System.Windows.Forms.Button btnCadCli;
        public System.Windows.Forms.ToolTip ttpDicas;
        public System.Windows.Forms.Button btnEscolheDep;
        public System.Windows.Forms.Button btnCadFilme;
        public System.Windows.Forms.ToolStripMenuItem tsmcliRG;
        public System.Windows.Forms.PictureBox pcbENiver;
        public System.Windows.Forms.PictureBox pcbNiverDep;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_RG;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Apelido;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_CPF;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Logradouro;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Bairro;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Cidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Fone2;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_DtNascimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_QtAlugados;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_DtCadastro;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Fone;
        private System.Windows.Forms.ContextMenuStrip cmsClienteCell;
        private System.Windows.Forms.ToolStripMenuItem adicionarÀLocaçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novoClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsFilmeCell;
        private System.Windows.Forms.ContextMenuStrip cmsItemCell;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NomeOr;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Codigo0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NomePt;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_ImagemCensura;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn preco;
        private System.Windows.Forms.DataGridViewTextBoxColumn prazo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NumeroLocacoes;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Produtora;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Duracao;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Diretor;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Censura;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_AnoLancamento;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Estrelas;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_DtCadastro;
        private System.Windows.Forms.DataGridViewTextBoxColumn gen_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cat_Id;
        private System.Windows.Forms.ToolStripMenuItem excluirItemSelecionadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem verDadosFilmeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adicionarÀLocaçãoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem novoFilmeToolStripMenuItem;
        private System.Windows.Forms.CheckBox chbNotinha;
        private System.Windows.Forms.ToolStripMenuItem apelidoToolStripMenuItem;
        private System.Windows.Forms.BindingSource depCliBindingSource;
        private System.Windows.Forms.ToolStripMenuItem mostrarLocaçõesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mostrarLocaçõesToolStripMenuItem1;
        private System.Windows.Forms.CheckBox chbPesquisaAuto;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnOk2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Id0;
        private System.Windows.Forms.DataGridViewTextBoxColumn ite_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn DVD;
        private System.Windows.Forms.DataGridViewTextBoxColumn DtDevolucao;
        private System.Windows.Forms.DataGridViewTextBoxColumn ite_Valor;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_Id;

    }
}