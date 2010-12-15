namespace XDEvolution.DVD.Categoria
{
    partial class frmCadCategoria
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
            System.Windows.Forms.Label cat_DescricaoLabel;
            System.Windows.Forms.Label cat_PrazoDevolucaoLabel;
            System.Windows.Forms.Label cat_PrecoLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadCategoria));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.categoriaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoriaTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.CategoriaTableAdapter();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.cat_IdLabel1 = new System.Windows.Forms.Label();
            this.cat_DescricaoTextBox = new System.Windows.Forms.TextBox();
            this.cat_PrazoDevolucaoComboBox = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.categoriaDataGridView = new System.Windows.Forms.DataGridView();
            this.cat_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adicionarCategoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ecluirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cat_Descricao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cat_PrazoDevolucao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cat_Preco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cat_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCategoria = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmcatId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcatDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcatDescricao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcatPrazoDevolucao = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmcatPreco = new System.Windows.Forms.ToolStripMenuItem();
            this.cat_PrecoNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            cat_DescricaoLabel = new System.Windows.Forms.Label();
            cat_PrazoDevolucaoLabel = new System.Windows.Forms.Label();
            cat_PrecoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaDataGridView)).BeginInit();
            this.cmsColunasCell.SuspendLayout();
            this.cmsColunasCategoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cat_PrecoNumericUpDown)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cat_DescricaoLabel
            // 
            cat_DescricaoLabel.AutoSize = true;
            cat_DescricaoLabel.Location = new System.Drawing.Point(9, 83);
            cat_DescricaoLabel.Name = "cat_DescricaoLabel";
            cat_DescricaoLabel.Size = new System.Drawing.Size(58, 13);
            cat_DescricaoLabel.TabIndex = 3;
            cat_DescricaoLabel.Text = "Descricao:";
            // 
            // cat_PrazoDevolucaoLabel
            // 
            cat_PrazoDevolucaoLabel.AutoSize = true;
            cat_PrazoDevolucaoLabel.Location = new System.Drawing.Point(122, 112);
            cat_PrazoDevolucaoLabel.Name = "cat_PrazoDevolucaoLabel";
            cat_PrazoDevolucaoLabel.Size = new System.Drawing.Size(92, 13);
            cat_PrazoDevolucaoLabel.TabIndex = 5;
            cat_PrazoDevolucaoLabel.Text = "Prazo Devolucao:";
            // 
            // cat_PrecoLabel
            // 
            cat_PrecoLabel.AutoSize = true;
            cat_PrecoLabel.Location = new System.Drawing.Point(29, 112);
            cat_PrecoLabel.Name = "cat_PrecoLabel";
            cat_PrecoLabel.Size = new System.Drawing.Size(38, 13);
            cat_PrecoLabel.TabIndex = 11;
            cat_PrecoLabel.Text = "Preço:";
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // categoriaBindingSource
            // 
            this.categoriaBindingSource.DataMember = "Categoria";
            this.categoriaBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // categoriaTableAdapter
            // 
            this.categoriaTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = this.categoriaTableAdapter;
            this.tableAdapterManager.ClienteTableAdapter = null;
            this.tableAdapterManager.DependenteTableAdapter = null;
            this.tableAdapterManager.GeneroTableAdapter = null;
            this.tableAdapterManager.LocacaoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsuarioTableAdapter = null;
            // 
            // cat_IdLabel1
            // 
            this.cat_IdLabel1.AutoSize = true;
            this.cat_IdLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.categoriaBindingSource, "cat_Id", true));
            this.cat_IdLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cat_IdLabel1.Location = new System.Drawing.Point(8, 17);
            this.cat_IdLabel1.Name = "cat_IdLabel1";
            this.cat_IdLabel1.Size = new System.Drawing.Size(44, 31);
            this.cat_IdLabel1.TabIndex = 2;
            this.cat_IdLabel1.Text = "00";
            this.cat_IdLabel1.TextChanged += new System.EventHandler(this.cat_IdLabel1_TextChanged);
            // 
            // cat_DescricaoTextBox
            // 
            this.cat_DescricaoTextBox.AccessibleName = "1";
            this.cat_DescricaoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.categoriaBindingSource, "cat_Descricao", true));
            this.cat_DescricaoTextBox.Location = new System.Drawing.Point(73, 79);
            this.cat_DescricaoTextBox.Name = "cat_DescricaoTextBox";
            this.cat_DescricaoTextBox.Size = new System.Drawing.Size(236, 20);
            this.cat_DescricaoTextBox.TabIndex = 0;
            this.ttpDicas.SetToolTip(this.cat_DescricaoTextBox, "Descrição da categoria");
            // 
            // cat_PrazoDevolucaoComboBox
            // 
            this.cat_PrazoDevolucaoComboBox.AccessibleName = "1";
            this.cat_PrazoDevolucaoComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.categoriaBindingSource, "cat_PrazoDevolucao", true));
            this.cat_PrazoDevolucaoComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cat_PrazoDevolucaoComboBox.FormattingEnabled = true;
            this.cat_PrazoDevolucaoComboBox.Items.AddRange(new object[] {
            "12 horas",
            "24 horas",
            "48 horas",
            "72 horas",
            "sem prazo"});
            this.cat_PrazoDevolucaoComboBox.Location = new System.Drawing.Point(220, 108);
            this.cat_PrazoDevolucaoComboBox.Name = "cat_PrazoDevolucaoComboBox";
            this.cat_PrazoDevolucaoComboBox.Size = new System.Drawing.Size(89, 21);
            this.cat_PrazoDevolucaoComboBox.TabIndex = 2;
            this.ttpDicas.SetToolTip(this.cat_PrazoDevolucaoComboBox, "Escolha um prazo");
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(347, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // categoriaDataGridView
            // 
            this.categoriaDataGridView.AccessibleName = "0";
            this.categoriaDataGridView.AllowUserToAddRows = false;
            this.categoriaDataGridView.AllowUserToDeleteRows = false;
            this.categoriaDataGridView.AllowUserToOrderColumns = true;
            this.categoriaDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.categoriaDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.categoriaDataGridView.AutoGenerateColumns = false;
            this.categoriaDataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.categoriaDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.categoriaDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.categoriaDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.categoriaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.categoriaDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cat_Id,
            this.cat_Descricao,
            this.cat_PrazoDevolucao,
            this.cat_Preco,
            this.cat_DtCadastro});
            this.categoriaDataGridView.ContextMenuStrip = this.cmsColunasCategoria;
            this.categoriaDataGridView.DataSource = this.categoriaBindingSource;
            this.categoriaDataGridView.GridColor = System.Drawing.Color.AntiqueWhite;
            this.categoriaDataGridView.Location = new System.Drawing.Point(12, 230);
            this.categoriaDataGridView.Name = "categoriaDataGridView";
            this.categoriaDataGridView.ReadOnly = true;
            this.categoriaDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.categoriaDataGridView.RowHeadersVisible = false;
            this.categoriaDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.categoriaDataGridView.Size = new System.Drawing.Size(323, 140);
            this.categoriaDataGridView.TabIndex = 3;
            this.ttpDicas.SetToolTip(this.categoriaDataGridView, "Categoria cadastradas");
            this.categoriaDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.categoriaDataGridView_ColumnDisplayIndexChanged);
            // 
            // cat_Id
            // 
            this.cat_Id.ContextMenuStrip = this.cmsColunasCell;
            this.cat_Id.DataPropertyName = "cat_Id";
            this.cat_Id.HeaderText = "ID";
            this.cat_Id.Name = "cat_Id";
            this.cat_Id.ReadOnly = true;
            this.cat_Id.Visible = false;
            this.cat_Id.Width = 40;
            // 
            // cmsColunasCell
            // 
            this.cmsColunasCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adicionarCategoriaToolStripMenuItem,
            this.ecluirToolStripMenuItem,
            this.verDadosToolStripMenuItem});
            this.cmsColunasCell.Name = "cmsColunasCell";
            this.cmsColunasCell.Size = new System.Drawing.Size(180, 92);
            // 
            // adicionarCategoriaToolStripMenuItem
            // 
            this.adicionarCategoriaToolStripMenuItem.AccessibleName = "1";
            this.adicionarCategoriaToolStripMenuItem.Name = "adicionarCategoriaToolStripMenuItem";
            this.adicionarCategoriaToolStripMenuItem.Size = new System.Drawing.Size(179, 22);
            this.adicionarCategoriaToolStripMenuItem.Text = "Adicionar Categoria";
            this.adicionarCategoriaToolStripMenuItem.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // ecluirToolStripMenuItem
            // 
            this.ecluirToolStripMenuItem.AccessibleName = "2";
            this.ecluirToolStripMenuItem.Name = "ecluirToolStripMenuItem";
            this.ecluirToolStripMenuItem.Size = new System.Drawing.Size(179, 22);
            this.ecluirToolStripMenuItem.Text = "Excluir";
            this.ecluirToolStripMenuItem.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // verDadosToolStripMenuItem
            // 
            this.verDadosToolStripMenuItem.AccessibleName = "0";
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Size = new System.Drawing.Size(179, 22);
            this.verDadosToolStripMenuItem.Text = "Ver Dados";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // cat_Descricao
            // 
            this.cat_Descricao.ContextMenuStrip = this.cmsColunasCell;
            this.cat_Descricao.DataPropertyName = "cat_Descricao";
            this.cat_Descricao.HeaderText = "Descrição";
            this.cat_Descricao.Name = "cat_Descricao";
            this.cat_Descricao.ReadOnly = true;
            this.cat_Descricao.Width = 150;
            // 
            // cat_PrazoDevolucao
            // 
            this.cat_PrazoDevolucao.ContextMenuStrip = this.cmsColunasCell;
            this.cat_PrazoDevolucao.DataPropertyName = "cat_PrazoDevolucao";
            this.cat_PrazoDevolucao.HeaderText = "Devolução";
            this.cat_PrazoDevolucao.Name = "cat_PrazoDevolucao";
            this.cat_PrazoDevolucao.ReadOnly = true;
            // 
            // cat_Preco
            // 
            this.cat_Preco.ContextMenuStrip = this.cmsColunasCell;
            this.cat_Preco.DataPropertyName = "cat_Preco";
            this.cat_Preco.HeaderText = "Preço";
            this.cat_Preco.Name = "cat_Preco";
            this.cat_Preco.ReadOnly = true;
            this.cat_Preco.Width = 65;
            // 
            // cat_DtCadastro
            // 
            this.cat_DtCadastro.ContextMenuStrip = this.cmsColunasCell;
            this.cat_DtCadastro.DataPropertyName = "cat_DtCadastro";
            this.cat_DtCadastro.HeaderText = "Dt Cadastro";
            this.cat_DtCadastro.Name = "cat_DtCadastro";
            this.cat_DtCadastro.ReadOnly = true;
            this.cat_DtCadastro.Visible = false;
            // 
            // cmsColunasCategoria
            // 
            this.cmsColunasCategoria.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmcatId,
            this.tsmcatDtCadastro,
            this.tsmcatDescricao,
            this.tsmcatPrazoDevolucao,
            this.tsmcatPreco});
            this.cmsColunasCategoria.Name = "cmsColunasCategoria";
            this.cmsColunasCategoria.Size = new System.Drawing.Size(163, 114);
            // 
            // tsmcatId
            // 
            this.tsmcatId.AccessibleName = "0";
            this.tsmcatId.Checked = true;
            this.tsmcatId.CheckOnClick = true;
            this.tsmcatId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcatId.Name = "tsmcatId";
            this.tsmcatId.Size = new System.Drawing.Size(162, 22);
            this.tsmcatId.Text = "ID";
            this.tsmcatId.CheckedChanged += new System.EventHandler(this.tsmcatId_CheckedChanged);
            // 
            // tsmcatDtCadastro
            // 
            this.tsmcatDtCadastro.AccessibleName = "0";
            this.tsmcatDtCadastro.Checked = true;
            this.tsmcatDtCadastro.CheckOnClick = true;
            this.tsmcatDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcatDtCadastro.Name = "tsmcatDtCadastro";
            this.tsmcatDtCadastro.Size = new System.Drawing.Size(162, 22);
            this.tsmcatDtCadastro.Text = "Data Cadastro";
            this.tsmcatDtCadastro.CheckedChanged += new System.EventHandler(this.tsmcatId_CheckedChanged);
            // 
            // tsmcatDescricao
            // 
            this.tsmcatDescricao.AccessibleName = "0";
            this.tsmcatDescricao.Checked = true;
            this.tsmcatDescricao.CheckOnClick = true;
            this.tsmcatDescricao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcatDescricao.Name = "tsmcatDescricao";
            this.tsmcatDescricao.Size = new System.Drawing.Size(162, 22);
            this.tsmcatDescricao.Text = "Descrição";
            this.tsmcatDescricao.CheckedChanged += new System.EventHandler(this.tsmcatId_CheckedChanged);
            // 
            // tsmcatPrazoDevolucao
            // 
            this.tsmcatPrazoDevolucao.AccessibleName = "0";
            this.tsmcatPrazoDevolucao.Checked = true;
            this.tsmcatPrazoDevolucao.CheckOnClick = true;
            this.tsmcatPrazoDevolucao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcatPrazoDevolucao.Name = "tsmcatPrazoDevolucao";
            this.tsmcatPrazoDevolucao.Size = new System.Drawing.Size(162, 22);
            this.tsmcatPrazoDevolucao.Text = "Prazo Devolução";
            this.tsmcatPrazoDevolucao.CheckedChanged += new System.EventHandler(this.tsmcatId_CheckedChanged);
            // 
            // tsmcatPreco
            // 
            this.tsmcatPreco.AccessibleName = "0";
            this.tsmcatPreco.Checked = true;
            this.tsmcatPreco.CheckOnClick = true;
            this.tsmcatPreco.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmcatPreco.Name = "tsmcatPreco";
            this.tsmcatPreco.Size = new System.Drawing.Size(162, 22);
            this.tsmcatPreco.Text = "Preço";
            this.tsmcatPreco.CheckedChanged += new System.EventHandler(this.tsmcatId_CheckedChanged);
            // 
            // cat_PrecoNumericUpDown
            // 
            this.cat_PrecoNumericUpDown.AccessibleName = "1";
            this.cat_PrecoNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.categoriaBindingSource, "cat_Preco", true));
            this.cat_PrecoNumericUpDown.DecimalPlaces = 2;
            this.cat_PrecoNumericUpDown.Location = new System.Drawing.Point(73, 108);
            this.cat_PrecoNumericUpDown.Name = "cat_PrecoNumericUpDown";
            this.cat_PrecoNumericUpDown.Size = new System.Drawing.Size(43, 20);
            this.cat_PrecoNumericUpDown.TabIndex = 1;
            this.ttpDicas.SetToolTip(this.cat_PrecoNumericUpDown, "Preço");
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
            this.btnSalvar.Location = new System.Drawing.Point(148, 7);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(50, 50);
            this.btnSalvar.TabIndex = 5;
            this.ttpDicas.SetToolTip(this.btnSalvar, "Salvar");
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
            this.btnDel.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Location = new System.Drawing.Point(204, 12);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 45);
            this.btnDel.TabIndex = 6;
            this.ttpDicas.SetToolTip(this.btnDel, "Excluir Categoria Atual");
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
            this.btnAdd.Location = new System.Drawing.Point(97, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 4;
            this.ttpDicas.SetToolTip(this.btnAdd, "Adicionar Nova Categoria");
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Categorias Cadastradas:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.btnDel);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnSalvar);
            this.panel1.Controls.Add(cat_PrecoLabel);
            this.panel1.Controls.Add(this.cat_PrazoDevolucaoComboBox);
            this.panel1.Controls.Add(this.cat_PrecoNumericUpDown);
            this.panel1.Controls.Add(this.cat_IdLabel1);
            this.panel1.Controls.Add(this.cat_DescricaoTextBox);
            this.panel1.Controls.Add(cat_DescricaoLabel);
            this.panel1.Controls.Add(cat_PrazoDevolucaoLabel);
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(347, 146);
            this.panel1.TabIndex = 36;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(3, 1);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(92, 16);
            this.lblStatus.TabIndex = 45;
            this.lblStatus.Text = "Consultando...";
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            // 
            // frmCadCategoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 382);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.categoriaDataGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmCadCategoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Categorias";
            this.Load += new System.EventHandler(this.frmCadCategoria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaDataGridView)).EndInit();
            this.cmsColunasCell.ResumeLayout(false);
            this.cmsColunasCategoria.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cat_PrecoNumericUpDown)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public System.Windows.Forms.BindingSource categoriaBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.CategoriaTableAdapter categoriaTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.Label cat_IdLabel1;
        public System.Windows.Forms.TextBox cat_DescricaoTextBox;
        public System.Windows.Forms.ComboBox cat_PrazoDevolucaoComboBox;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.DataGridView categoriaDataGridView;
        public System.Windows.Forms.NumericUpDown cat_PrecoNumericUpDown;
        public System.Windows.Forms.Button btnSalvar;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.ContextMenuStrip cmsColunasCategoria;
        public System.Windows.Forms.ToolStripMenuItem tsmcatId;
        public System.Windows.Forms.ToolStripMenuItem tsmcatDtCadastro;
        public System.Windows.Forms.ToolStripMenuItem tsmcatDescricao;
        public System.Windows.Forms.ToolStripMenuItem tsmcatPrazoDevolucao;
        public System.Windows.Forms.ToolStripMenuItem tsmcatPreco;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label lblStatus;
        public System.Windows.Forms.ToolTip ttpDicas;
        private System.Windows.Forms.ContextMenuStrip cmsColunasCell;
        private System.Windows.Forms.DataGridViewTextBoxColumn cat_Id;
        private System.Windows.Forms.ToolStripMenuItem adicionarCategoriaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ecluirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn cat_Descricao;
        private System.Windows.Forms.DataGridViewTextBoxColumn cat_PrazoDevolucao;
        private System.Windows.Forms.DataGridViewTextBoxColumn cat_Preco;
        private System.Windows.Forms.DataGridViewTextBoxColumn cat_DtCadastro;


    }
}