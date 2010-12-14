namespace XDEvolution.Cliente
{
    partial class frmCadDependentes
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
            System.Windows.Forms.Label dep_NomeLabel;
            System.Windows.Forms.Label dep_RgLabel;
            System.Windows.Forms.Label dep_CpfLabel;
            System.Windows.Forms.Label dep_DtNascimentoLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadDependentes));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.dependenteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dependenteTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DependenteTableAdapter();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.depCliTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter();
            this.dependenteBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.dep_IdLabel1 = new System.Windows.Forms.Label();
            this.dep_NomeTextBox = new System.Windows.Forms.TextBox();
            this.dep_CpfMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.depCliBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dependenteDataGridView = new System.Windows.Forms.DataGridView();
            this.dep_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adicionarParaOClienteAtualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adicionarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dep_Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_Rg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_Cpf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_DtNascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasDepenente = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmDepId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepRg = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepNome = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepCpf = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.dataNascimentoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAddToCurrentCliente = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.dep_FotoPictureBox = new System.Windows.Forms.PictureBox();
            this.dep_RgMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.dep_DtNascimentoDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.txtFiltrar = new System.Windows.Forms.TextBox();
            this.pcbCpf = new System.Windows.Forms.PictureBox();
            this.clienteTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
            this.locacaoTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.lblFiltrar = new System.Windows.Forms.Label();
            dep_NomeLabel = new System.Windows.Forms.Label();
            dep_RgLabel = new System.Windows.Forms.Label();
            dep_CpfLabel = new System.Windows.Forms.Label();
            dep_DtNascimentoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingNavigator)).BeginInit();
            this.dependenteBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.depCliBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteDataGridView)).BeginInit();
            this.cmsColunasCell.SuspendLayout();
            this.cmsColunasDepenente.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dep_FotoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbCpf)).BeginInit();
            this.SuspendLayout();
            // 
            // dep_NomeLabel
            // 
            dep_NomeLabel.AutoSize = true;
            dep_NomeLabel.Location = new System.Drawing.Point(94, 163);
            dep_NomeLabel.Name = "dep_NomeLabel";
            dep_NomeLabel.Size = new System.Drawing.Size(38, 13);
            dep_NomeLabel.TabIndex = 20;
            dep_NomeLabel.Text = "Nome:";
            // 
            // dep_RgLabel
            // 
            dep_RgLabel.AutoSize = true;
            dep_RgLabel.Location = new System.Drawing.Point(106, 193);
            dep_RgLabel.Name = "dep_RgLabel";
            dep_RgLabel.Size = new System.Drawing.Size(26, 13);
            dep_RgLabel.TabIndex = 22;
            dep_RgLabel.Text = "RG:";
            // 
            // dep_CpfLabel
            // 
            dep_CpfLabel.AutoSize = true;
            dep_CpfLabel.Location = new System.Drawing.Point(234, 193);
            dep_CpfLabel.Name = "dep_CpfLabel";
            dep_CpfLabel.Size = new System.Drawing.Size(30, 13);
            dep_CpfLabel.TabIndex = 24;
            dep_CpfLabel.Text = "CPF:";
            // 
            // dep_DtNascimentoLabel
            // 
            dep_DtNascimentoLabel.AutoSize = true;
            dep_DtNascimentoLabel.Location = new System.Drawing.Point(106, 228);
            dep_DtNascimentoLabel.Name = "dep_DtNascimentoLabel";
            dep_DtNascimentoLabel.Size = new System.Drawing.Size(107, 13);
            dep_DtNascimentoLabel.TabIndex = 0;
            dep_DtNascimentoLabel.Text = "Data de Nascimento:";
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dependenteBindingSource
            // 
            this.dependenteBindingSource.DataMember = "Dependente";
            this.dependenteBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dependenteTableAdapter
            // 
            this.dependenteTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = null;
            this.tableAdapterManager.ClienteTableAdapter = null;
            this.tableAdapterManager.DependenteTableAdapter = this.dependenteTableAdapter;
            this.tableAdapterManager.GeneroTableAdapter = null;
            this.tableAdapterManager.LocacaoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsuarioTableAdapter = null;
            // 
            // depCliTableAdapter
            // 
            this.depCliTableAdapter.ClearBeforeFill = true;
            // 
            // dependenteBindingNavigator
            // 
            this.dependenteBindingNavigator.AccessibleName = "c";
            this.dependenteBindingNavigator.AddNewItem = null;
            this.dependenteBindingNavigator.BindingSource = this.dependenteBindingSource;
            this.dependenteBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.dependenteBindingNavigator.CountItemFormat = "de {0}";
            this.dependenteBindingNavigator.DeleteItem = null;
            this.dependenteBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.dependenteBindingNavigator.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.dependenteBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem});
            this.dependenteBindingNavigator.Location = new System.Drawing.Point(104, 61);
            this.dependenteBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.dependenteBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.dependenteBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.dependenteBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.dependenteBindingNavigator.Name = "dependenteBindingNavigator";
            this.dependenteBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.dependenteBindingNavigator.Size = new System.Drawing.Size(196, 25);
            this.dependenteBindingNavigator.TabIndex = 10;
            this.dependenteBindingNavigator.TabStop = true;
            this.dependenteBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.AccessibleName = "0";
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.AccessibleName = "0";
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            this.bindingNavigatorMoveFirstItem.ToolTipText = "Primeiro";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.AccessibleName = "0";
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            this.bindingNavigatorMovePreviousItem.ToolTipText = "Anterior";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "0";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Posição Atual";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.AccessibleName = "0";
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Próximo";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.AccessibleName = "0";
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            this.bindingNavigatorMoveLastItem.ToolTipText = "Último";
            // 
            // dep_IdLabel1
            // 
            this.dep_IdLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dependenteBindingSource, "dep_Id", true));
            this.dep_IdLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dep_IdLabel1.Location = new System.Drawing.Point(3, 18);
            this.dep_IdLabel1.Name = "dep_IdLabel1";
            this.dep_IdLabel1.Size = new System.Drawing.Size(33, 22);
            this.dep_IdLabel1.TabIndex = 19;
            this.dep_IdLabel1.Text = "0000";
            this.dep_IdLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.dep_IdLabel1.TextChanged += new System.EventHandler(this.dep_IdLabel1_TextChanged);
            // 
            // dep_NomeTextBox
            // 
            this.dep_NomeTextBox.AccessibleName = "1";
            this.dep_NomeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.dep_NomeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dependenteBindingSource, "dep_Nome", true));
            this.dep_NomeTextBox.Location = new System.Drawing.Point(138, 159);
            this.dep_NomeTextBox.Name = "dep_NomeTextBox";
            this.dep_NomeTextBox.Size = new System.Drawing.Size(220, 20);
            this.dep_NomeTextBox.TabIndex = 0;
            this.ttpDicas.SetToolTip(this.dep_NomeTextBox, "Nome dependente");
            // 
            // dep_CpfMaskedTextBox
            // 
            this.dep_CpfMaskedTextBox.AccessibleName = "1";
            this.dep_CpfMaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dependenteBindingSource, "dep_Cpf", true));
            this.dep_CpfMaskedTextBox.Location = new System.Drawing.Point(270, 189);
            this.dep_CpfMaskedTextBox.Mask = "000.000.000-00";
            this.dep_CpfMaskedTextBox.Name = "dep_CpfMaskedTextBox";
            this.dep_CpfMaskedTextBox.PromptChar = '0';
            this.dep_CpfMaskedTextBox.Size = new System.Drawing.Size(88, 20);
            this.dep_CpfMaskedTextBox.TabIndex = 2;
            this.dep_CpfMaskedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.dep_CpfMaskedTextBox.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludePromptAndLiterals;
            this.ttpDicas.SetToolTip(this.dep_CpfMaskedTextBox, "CPF pode ser nulo");
            this.dep_CpfMaskedTextBox.TextChanged += new System.EventHandler(this.dep_CpfMaskedTextBox_TextChanged);
            // 
            // depCliBindingSource
            // 
            this.depCliBindingSource.DataMember = "DepCli";
            this.depCliBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dependenteDataGridView
            // 
            this.dependenteDataGridView.AccessibleName = "0";
            this.dependenteDataGridView.AllowUserToAddRows = false;
            this.dependenteDataGridView.AllowUserToDeleteRows = false;
            this.dependenteDataGridView.AllowUserToOrderColumns = true;
            this.dependenteDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightBlue;
            this.dependenteDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dependenteDataGridView.AutoGenerateColumns = false;
            this.dependenteDataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dependenteDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dependenteDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dependenteDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dependenteDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dependenteDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dep_Id,
            this.dep_Nome,
            this.dep_Rg,
            this.dep_Cpf,
            this.dep_DtCadastro,
            this.dep_DtNascimento});
            this.dependenteDataGridView.ContextMenuStrip = this.cmsColunasDepenente;
            this.dependenteDataGridView.DataSource = this.dependenteBindingSource;
            this.dependenteDataGridView.Location = new System.Drawing.Point(8, 311);
            this.dependenteDataGridView.Name = "dependenteDataGridView";
            this.dependenteDataGridView.ReadOnly = true;
            this.dependenteDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dependenteDataGridView.RowHeadersVisible = false;
            this.dependenteDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dependenteDataGridView.Size = new System.Drawing.Size(380, 199);
            this.dependenteDataGridView.TabIndex = 6;
            this.ttpDicas.SetToolTip(this.dependenteDataGridView, "Dependentes Cadastrados");
            this.dependenteDataGridView.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dependenteDataGridView_CellContentDoubleClick);
            this.dependenteDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dependenteDataGridView_ColumnDisplayIndexChanged);
            // 
            // dep_Id
            // 
            this.dep_Id.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Id.DataPropertyName = "dep_Id";
            this.dep_Id.HeaderText = "ID";
            this.dep_Id.Name = "dep_Id";
            this.dep_Id.ReadOnly = true;
            this.dep_Id.Visible = false;
            // 
            // cmsColunasCell
            // 
            this.cmsColunasCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adicionarParaOClienteAtualToolStripMenuItem,
            this.adicionarToolStripMenuItem,
            this.excluirToolStripMenuItem,
            this.verDadosToolStripMenuItem});
            this.cmsColunasCell.Name = "cmsColunasCell";
            this.cmsColunasCell.Size = new System.Drawing.Size(233, 92);
            // 
            // adicionarParaOClienteAtualToolStripMenuItem
            // 
            this.adicionarParaOClienteAtualToolStripMenuItem.AccessibleName = "1";
            this.adicionarParaOClienteAtualToolStripMenuItem.Name = "adicionarParaOClienteAtualToolStripMenuItem";
            this.adicionarParaOClienteAtualToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.adicionarParaOClienteAtualToolStripMenuItem.Text = "Adicionar Para o Cliente Atual";
            this.adicionarParaOClienteAtualToolStripMenuItem.Click += new System.EventHandler(this.button1_Click);
            // 
            // adicionarToolStripMenuItem
            // 
            this.adicionarToolStripMenuItem.AccessibleName = "1";
            this.adicionarToolStripMenuItem.Name = "adicionarToolStripMenuItem";
            this.adicionarToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.adicionarToolStripMenuItem.Text = "Adicionar";
            this.adicionarToolStripMenuItem.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // excluirToolStripMenuItem
            // 
            this.excluirToolStripMenuItem.AccessibleName = "2";
            this.excluirToolStripMenuItem.Name = "excluirToolStripMenuItem";
            this.excluirToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.excluirToolStripMenuItem.Text = "Excluir";
            this.excluirToolStripMenuItem.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // verDadosToolStripMenuItem
            // 
            this.verDadosToolStripMenuItem.AccessibleName = "0";
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.verDadosToolStripMenuItem.Text = "Ver Dados";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // dep_Nome
            // 
            this.dep_Nome.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Nome.DataPropertyName = "dep_Nome";
            this.dep_Nome.HeaderText = "Nome";
            this.dep_Nome.Name = "dep_Nome";
            this.dep_Nome.ReadOnly = true;
            this.dep_Nome.Width = 180;
            // 
            // dep_Rg
            // 
            this.dep_Rg.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Rg.DataPropertyName = "dep_Rg";
            this.dep_Rg.HeaderText = "RG";
            this.dep_Rg.Name = "dep_Rg";
            this.dep_Rg.ReadOnly = true;
            // 
            // dep_Cpf
            // 
            this.dep_Cpf.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Cpf.DataPropertyName = "dep_Cpf";
            this.dep_Cpf.HeaderText = "CPF";
            this.dep_Cpf.Name = "dep_Cpf";
            this.dep_Cpf.ReadOnly = true;
            // 
            // dep_DtCadastro
            // 
            this.dep_DtCadastro.ContextMenuStrip = this.cmsColunasCell;
            this.dep_DtCadastro.DataPropertyName = "dep_DtCadastro";
            this.dep_DtCadastro.HeaderText = "Dt Cadastro";
            this.dep_DtCadastro.Name = "dep_DtCadastro";
            this.dep_DtCadastro.ReadOnly = true;
            this.dep_DtCadastro.Visible = false;
            // 
            // dep_DtNascimento
            // 
            this.dep_DtNascimento.ContextMenuStrip = this.cmsColunasCell;
            this.dep_DtNascimento.DataPropertyName = "dep_DtNascimento";
            this.dep_DtNascimento.HeaderText = "Dt Nascimento";
            this.dep_DtNascimento.Name = "dep_DtNascimento";
            this.dep_DtNascimento.ReadOnly = true;
            // 
            // cmsColunasDepenente
            // 
            this.cmsColunasDepenente.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmDepId,
            this.tsmDepRg,
            this.tsmDepNome,
            this.tsmDepCpf,
            this.tsmDepDtCadastro,
            this.dataNascimentoToolStripMenuItem});
            this.cmsColunasDepenente.Name = "cmsColunasDepenente";
            this.cmsColunasDepenente.Size = new System.Drawing.Size(182, 136);
            // 
            // tsmDepId
            // 
            this.tsmDepId.AccessibleName = "0";
            this.tsmDepId.Checked = true;
            this.tsmDepId.CheckOnClick = true;
            this.tsmDepId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepId.Name = "tsmDepId";
            this.tsmDepId.Size = new System.Drawing.Size(181, 22);
            this.tsmDepId.Text = "ID Dependente";
            this.tsmDepId.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // tsmDepRg
            // 
            this.tsmDepRg.AccessibleName = "0";
            this.tsmDepRg.Checked = true;
            this.tsmDepRg.CheckOnClick = true;
            this.tsmDepRg.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepRg.Name = "tsmDepRg";
            this.tsmDepRg.Size = new System.Drawing.Size(181, 22);
            this.tsmDepRg.Text = "Rg";
            this.tsmDepRg.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // tsmDepNome
            // 
            this.tsmDepNome.AccessibleName = "0";
            this.tsmDepNome.Checked = true;
            this.tsmDepNome.CheckOnClick = true;
            this.tsmDepNome.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepNome.Name = "tsmDepNome";
            this.tsmDepNome.Size = new System.Drawing.Size(181, 22);
            this.tsmDepNome.Text = "Nome";
            this.tsmDepNome.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // tsmDepCpf
            // 
            this.tsmDepCpf.AccessibleName = "0";
            this.tsmDepCpf.Checked = true;
            this.tsmDepCpf.CheckOnClick = true;
            this.tsmDepCpf.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepCpf.Name = "tsmDepCpf";
            this.tsmDepCpf.Size = new System.Drawing.Size(181, 22);
            this.tsmDepCpf.Text = "Cpf";
            this.tsmDepCpf.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // tsmDepDtCadastro
            // 
            this.tsmDepDtCadastro.AccessibleName = "0";
            this.tsmDepDtCadastro.Checked = true;
            this.tsmDepDtCadastro.CheckOnClick = true;
            this.tsmDepDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepDtCadastro.Name = "tsmDepDtCadastro";
            this.tsmDepDtCadastro.Size = new System.Drawing.Size(181, 22);
            this.tsmDepDtCadastro.Text = "Data Cadastro";
            this.tsmDepDtCadastro.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // dataNascimentoToolStripMenuItem
            // 
            this.dataNascimentoToolStripMenuItem.AccessibleName = "0";
            this.dataNascimentoToolStripMenuItem.Checked = true;
            this.dataNascimentoToolStripMenuItem.CheckOnClick = true;
            this.dataNascimentoToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.dataNascimentoToolStripMenuItem.Name = "dataNascimentoToolStripMenuItem";
            this.dataNascimentoToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.dataNascimentoToolStripMenuItem.Text = "Data de Nascimento";
            this.dataNascimentoToolStripMenuItem.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.AccessibleName = "c";
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.btnDel);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnSalvar);
            this.panel1.Controls.Add(this.dependenteBindingNavigator);
            this.panel1.Controls.Add(this.dep_IdLabel1);
            this.panel1.Location = new System.Drawing.Point(-1, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(401, 96);
            this.panel1.TabIndex = 38;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(3, 2);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(92, 16);
            this.lblStatus.TabIndex = 44;
            this.lblStatus.Text = "Consultando...";
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            // 
            // btnDel
            // 
            this.btnDel.AccessibleName = "2";
            this.btnDel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDel.BackgroundImage")));
            this.btnDel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDel.FlatAppearance.BorderSize = 0;
            this.btnDel.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Location = new System.Drawing.Point(232, 10);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 45);
            this.btnDel.TabIndex = 9;
            this.ttpDicas.SetToolTip(this.btnDel, "Excluir Dependente Atual");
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
            this.btnAdd.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(125, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 7;
            this.ttpDicas.SetToolTip(this.btnAdd, "Adicionar Novo Dependente");
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // btnSalvar
            // 
            this.btnSalvar.AccessibleName = "1";
            this.btnSalvar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSalvar.BackgroundImage")));
            this.btnSalvar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Location = new System.Drawing.Point(176, 5);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(50, 50);
            this.btnSalvar.TabIndex = 8;
            this.ttpDicas.SetToolTip(this.btnSalvar, "Salvar");
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            this.btnSalvar.MouseEnter += new System.EventHandler(this.btnSalvar_MouseEnter);
            this.btnSalvar.MouseLeave += new System.EventHandler(this.btnSalvar_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(400, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 39;
            this.pictureBox1.TabStop = false;
            // 
            // btnAddToCurrentCliente
            // 
            this.btnAddToCurrentCliente.AccessibleName = "1";
            this.btnAddToCurrentCliente.Location = new System.Drawing.Point(234, 272);
            this.btnAddToCurrentCliente.Name = "btnAddToCurrentCliente";
            this.btnAddToCurrentCliente.Size = new System.Drawing.Size(154, 20);
            this.btnAddToCurrentCliente.TabIndex = 5;
            this.btnAddToCurrentCliente.Text = "Adicionar p/ o Cliente Atual";
            this.ttpDicas.SetToolTip(this.btnAddToCurrentCliente, "Adicione o dependente para o cliente");
            this.btnAddToCurrentCliente.UseVisualStyleBackColor = true;
            this.btnAddToCurrentCliente.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 293);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 13);
            this.label3.TabIndex = 43;
            this.label3.Text = "Dependentes Cadastrados:";
            // 
            // dep_FotoPictureBox
            // 
            this.dep_FotoPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.dependenteBindingSource, "dep_Foto", true));
            this.dep_FotoPictureBox.Location = new System.Drawing.Point(3, 148);
            this.dep_FotoPictureBox.Name = "dep_FotoPictureBox";
            this.dep_FotoPictureBox.Size = new System.Drawing.Size(91, 105);
            this.dep_FotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.dep_FotoPictureBox.TabIndex = 44;
            this.dep_FotoPictureBox.TabStop = false;
            this.ttpDicas.SetToolTip(this.dep_FotoPictureBox, "Duplo-clique p/ Adicionar uma foto");
            this.dep_FotoPictureBox.Click += new System.EventHandler(this.dep_FotoPictureBox_DoubleClick);
            this.dep_FotoPictureBox.DoubleClick += new System.EventHandler(this.dep_FotoPictureBox_DoubleClick);
            // 
            // dep_RgMaskedTextBox
            // 
            this.dep_RgMaskedTextBox.AccessibleName = "1";
            this.dep_RgMaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dependenteBindingSource, "dep_Rg", true));
            this.dep_RgMaskedTextBox.Location = new System.Drawing.Point(138, 189);
            this.dep_RgMaskedTextBox.Mask = "00.000.000-A";
            this.dep_RgMaskedTextBox.Name = "dep_RgMaskedTextBox";
            this.dep_RgMaskedTextBox.PromptChar = '0';
            this.dep_RgMaskedTextBox.Size = new System.Drawing.Size(75, 20);
            this.dep_RgMaskedTextBox.TabIndex = 1;
            this.dep_RgMaskedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ttpDicas.SetToolTip(this.dep_RgMaskedTextBox, "RG dependente pode ser nulo");
            // 
            // dep_DtNascimentoDateTimePicker
            // 
            this.dep_DtNascimentoDateTimePicker.AccessibleName = "1";
            this.dep_DtNascimentoDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.dependenteBindingSource, "dep_DtNascimento", true));
            this.dep_DtNascimentoDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dep_DtNascimentoDateTimePicker.Location = new System.Drawing.Point(213, 224);
            this.dep_DtNascimentoDateTimePicker.Name = "dep_DtNascimentoDateTimePicker";
            this.dep_DtNascimentoDateTimePicker.Size = new System.Drawing.Size(98, 20);
            this.dep_DtNascimentoDateTimePicker.TabIndex = 3;
            this.ttpDicas.SetToolTip(this.dep_DtNascimentoDateTimePicker, "Data de nasimento");
            // 
            // txtFiltrar
            // 
            this.txtFiltrar.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFiltrar.Location = new System.Drawing.Point(44, 272);
            this.txtFiltrar.Name = "txtFiltrar";
            this.txtFiltrar.Size = new System.Drawing.Size(182, 20);
            this.txtFiltrar.TabIndex = 4;
            this.ttpDicas.SetToolTip(this.txtFiltrar, "Digite um texto para filtrar os dependentes");
            this.txtFiltrar.TextChanged += new System.EventHandler(this.txtFiltrar_TextChanged);
            // 
            // pcbCpf
            // 
            this.pcbCpf.Image = ((System.Drawing.Image)(resources.GetObject("pcbCpf.Image")));
            this.pcbCpf.Location = new System.Drawing.Point(359, 188);
            this.pcbCpf.Name = "pcbCpf";
            this.pcbCpf.Size = new System.Drawing.Size(22, 21);
            this.pcbCpf.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbCpf.TabIndex = 48;
            this.pcbCpf.TabStop = false;
            this.ttpDicas.SetToolTip(this.pcbCpf, "Indica a validez do CPF");
            // 
            // clienteTableAdapter1
            // 
            this.clienteTableAdapter1.ClearBeforeFill = true;
            // 
            // locacaoTableAdapter1
            // 
            this.locacaoTableAdapter1.ClearBeforeFill = true;
            // 
            // lblFiltrar
            // 
            this.lblFiltrar.AutoSize = true;
            this.lblFiltrar.Location = new System.Drawing.Point(8, 276);
            this.lblFiltrar.Name = "lblFiltrar";
            this.lblFiltrar.Size = new System.Drawing.Size(35, 13);
            this.lblFiltrar.TabIndex = 47;
            this.lblFiltrar.Text = "Filtrar:";
            // 
            // frmCadDependentes
            // 
            this.AccessibleName = "c";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 520);
            this.Controls.Add(this.pcbCpf);
            this.Controls.Add(this.lblFiltrar);
            this.Controls.Add(this.txtFiltrar);
            this.Controls.Add(dep_DtNascimentoLabel);
            this.Controls.Add(this.dep_DtNascimentoDateTimePicker);
            this.Controls.Add(this.dep_FotoPictureBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnAddToCurrentCliente);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dependenteDataGridView);
            this.Controls.Add(dep_NomeLabel);
            this.Controls.Add(this.dep_NomeTextBox);
            this.Controls.Add(dep_RgLabel);
            this.Controls.Add(this.dep_RgMaskedTextBox);
            this.Controls.Add(dep_CpfLabel);
            this.Controls.Add(this.dep_CpfMaskedTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmCadDependentes";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Dependentes";
            this.Load += new System.EventHandler(this.frmCadDependentes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingNavigator)).EndInit();
            this.dependenteBindingNavigator.ResumeLayout(false);
            this.dependenteBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.depCliBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteDataGridView)).EndInit();
            this.cmsColunasCell.ResumeLayout(false);
            this.cmsColunasDepenente.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dep_FotoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbCpf)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public System.Windows.Forms.BindingSource dependenteBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DependenteTableAdapter dependenteTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.BindingNavigator dependenteBindingNavigator;
        public System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        public System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        public System.Windows.Forms.Label dep_IdLabel1;
        public System.Windows.Forms.TextBox dep_NomeTextBox;
        public System.Windows.Forms.MaskedTextBox dep_CpfMaskedTextBox;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter depCliTableAdapter;
        public System.Windows.Forms.BindingSource depCliBindingSource;
        public System.Windows.Forms.DataGridView dependenteDataGridView;
        public System.Windows.Forms.ContextMenuStrip cmsColunasDepenente;
        public System.Windows.Forms.ToolStripMenuItem tsmDepId;
        public System.Windows.Forms.ToolStripMenuItem tsmDepRg;
        public System.Windows.Forms.ToolStripMenuItem tsmDepNome;
        public System.Windows.Forms.ToolStripMenuItem tsmDepCpf;
        public System.Windows.Forms.ToolStripMenuItem tsmDepDtCadastro;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label lblStatus;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.Button btnSalvar;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Button btnAddToCurrentCliente;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.PictureBox dep_FotoPictureBox;
        public System.Windows.Forms.MaskedTextBox dep_RgMaskedTextBox;
        public System.Windows.Forms.ToolTip ttpDicas;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter clienteTableAdapter1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter1;
        public System.Windows.Forms.DateTimePicker dep_DtNascimentoDateTimePicker;
        public System.Windows.Forms.ToolStripMenuItem dataNascimentoToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsColunasCell;
        private System.Windows.Forms.ToolStripMenuItem adicionarParaOClienteAtualToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adicionarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Rg;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Cpf;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_DtCadastro;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_DtNascimento;
        private System.Windows.Forms.TextBox txtFiltrar;
        private System.Windows.Forms.Label lblFiltrar;
        private System.Windows.Forms.PictureBox pcbCpf;

    }
}