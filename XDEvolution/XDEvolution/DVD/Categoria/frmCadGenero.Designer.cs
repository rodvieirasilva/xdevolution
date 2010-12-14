namespace XDEvolution.DVD.Filme
{
    partial class frmCadGenero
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
            System.Windows.Forms.Label gen_DescricaoLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadGenero));
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.generoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.generoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.GeneroTableAdapter();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.generoDataGridView = new System.Windows.Forms.DataGridView();
            this.gen_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adicionarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gen_Descricao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gen_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasGenero = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmgenId = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmgenDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmgenDescricao = new System.Windows.Forms.ToolStripMenuItem();
            this.DescricaoTextBox = new System.Windows.Forms.TextBox();
            this.lblGenId = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dvdTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.errErro = new System.Windows.Forms.ErrorProvider(this.components);
            gen_DescricaoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.generoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.generoDataGridView)).BeginInit();
            this.cmsColunasCell.SuspendLayout();
            this.cmsColunasGenero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errErro)).BeginInit();
            this.SuspendLayout();
            // 
            // gen_DescricaoLabel
            // 
            gen_DescricaoLabel.AutoSize = true;
            gen_DescricaoLabel.Location = new System.Drawing.Point(11, 79);
            gen_DescricaoLabel.Name = "gen_DescricaoLabel";
            gen_DescricaoLabel.Size = new System.Drawing.Size(58, 13);
            gen_DescricaoLabel.TabIndex = 4;
            gen_DescricaoLabel.Text = "Descrição:";
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // generoBindingSource
            // 
            this.generoBindingSource.DataMember = "Genero";
            this.generoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // generoTableAdapter
            // 
            this.generoTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = null;
            this.tableAdapterManager.ClienteTableAdapter = null;
            this.tableAdapterManager.DependenteTableAdapter = null;
            this.tableAdapterManager.GeneroTableAdapter = this.generoTableAdapter;
            this.tableAdapterManager.LocacaoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsuarioTableAdapter = null;
            // 
            // generoDataGridView
            // 
            this.generoDataGridView.AccessibleName = "0";
            this.generoDataGridView.AllowUserToAddRows = false;
            this.generoDataGridView.AllowUserToDeleteRows = false;
            this.generoDataGridView.AllowUserToOrderColumns = true;
            this.generoDataGridView.AllowUserToResizeRows = false;
            this.generoDataGridView.AutoGenerateColumns = false;
            this.generoDataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.generoDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.generoDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.generoDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.generoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.generoDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gen_Id,
            this.gen_Descricao,
            this.gen_DtCadastro});
            this.generoDataGridView.ContextMenuStrip = this.cmsColunasGenero;
            this.generoDataGridView.DataSource = this.generoBindingSource;
            this.generoDataGridView.GridColor = System.Drawing.Color.Lavender;
            this.generoDataGridView.Location = new System.Drawing.Point(9, 227);
            this.generoDataGridView.Name = "generoDataGridView";
            this.generoDataGridView.ReadOnly = true;
            this.generoDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.generoDataGridView.RowHeadersVisible = false;
            this.generoDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.generoDataGridView.Size = new System.Drawing.Size(326, 143);
            this.generoDataGridView.TabIndex = 1;
            this.ttpDicas.SetToolTip(this.generoDataGridView, "Gêneros Cadastrados");
            this.generoDataGridView.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.generoDataGridView_CellValueChanged);
            this.generoDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.generoDataGridView_ColumnDisplayIndexChanged);
            // 
            // gen_Id
            // 
            this.gen_Id.ContextMenuStrip = this.cmsColunasCell;
            this.gen_Id.DataPropertyName = "gen_Id";
            this.gen_Id.HeaderText = "ID";
            this.gen_Id.Name = "gen_Id";
            this.gen_Id.ReadOnly = true;
            this.gen_Id.Width = 50;
            // 
            // cmsColunasCell
            // 
            this.cmsColunasCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adicionarToolStripMenuItem,
            this.excluirToolStripMenuItem,
            this.verDadosToolStripMenuItem});
            this.cmsColunasCell.Name = "cmsColunasCell";
            this.cmsColunasCell.Size = new System.Drawing.Size(128, 70);
            // 
            // adicionarToolStripMenuItem
            // 
            this.adicionarToolStripMenuItem.AccessibleName = "1";
            this.adicionarToolStripMenuItem.Name = "adicionarToolStripMenuItem";
            this.adicionarToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.adicionarToolStripMenuItem.Text = "Adicionar";
            this.adicionarToolStripMenuItem.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // excluirToolStripMenuItem
            // 
            this.excluirToolStripMenuItem.AccessibleName = "2";
            this.excluirToolStripMenuItem.Name = "excluirToolStripMenuItem";
            this.excluirToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.excluirToolStripMenuItem.Text = "Excluir";
            this.excluirToolStripMenuItem.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // verDadosToolStripMenuItem
            // 
            this.verDadosToolStripMenuItem.AccessibleName = "0";
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.verDadosToolStripMenuItem.Text = "Ver Dados";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // gen_Descricao
            // 
            this.gen_Descricao.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.gen_Descricao.ContextMenuStrip = this.cmsColunasCell;
            this.gen_Descricao.DataPropertyName = "gen_Descricao";
            this.gen_Descricao.HeaderText = "Descricao";
            this.gen_Descricao.Name = "gen_Descricao";
            this.gen_Descricao.ReadOnly = true;
            // 
            // gen_DtCadastro
            // 
            this.gen_DtCadastro.ContextMenuStrip = this.cmsColunasCell;
            this.gen_DtCadastro.DataPropertyName = "gen_DtCadastro";
            this.gen_DtCadastro.HeaderText = "Dt Cadastro";
            this.gen_DtCadastro.Name = "gen_DtCadastro";
            this.gen_DtCadastro.ReadOnly = true;
            // 
            // cmsColunasGenero
            // 
            this.cmsColunasGenero.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmgenId,
            this.tsmgenDtCadastro,
            this.tsmgenDescricao});
            this.cmsColunasGenero.Name = "cmsColunasGenero";
            this.cmsColunasGenero.Size = new System.Drawing.Size(149, 70);
            // 
            // tsmgenId
            // 
            this.tsmgenId.AccessibleName = "0";
            this.tsmgenId.Checked = true;
            this.tsmgenId.CheckOnClick = true;
            this.tsmgenId.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmgenId.Name = "tsmgenId";
            this.tsmgenId.Size = new System.Drawing.Size(148, 22);
            this.tsmgenId.Text = "Identidade";
            this.tsmgenId.CheckedChanged += new System.EventHandler(this.tsmgenId_CheckedChanged);
            // 
            // tsmgenDtCadastro
            // 
            this.tsmgenDtCadastro.AccessibleName = "0";
            this.tsmgenDtCadastro.Checked = true;
            this.tsmgenDtCadastro.CheckOnClick = true;
            this.tsmgenDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmgenDtCadastro.Name = "tsmgenDtCadastro";
            this.tsmgenDtCadastro.Size = new System.Drawing.Size(148, 22);
            this.tsmgenDtCadastro.Text = "Data Cadastro";
            this.tsmgenDtCadastro.CheckedChanged += new System.EventHandler(this.tsmgenId_CheckedChanged);
            // 
            // tsmgenDescricao
            // 
            this.tsmgenDescricao.AccessibleName = "0";
            this.tsmgenDescricao.Checked = true;
            this.tsmgenDescricao.CheckOnClick = true;
            this.tsmgenDescricao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmgenDescricao.Name = "tsmgenDescricao";
            this.tsmgenDescricao.Size = new System.Drawing.Size(148, 22);
            this.tsmgenDescricao.Text = "Descrição";
            this.tsmgenDescricao.CheckedChanged += new System.EventHandler(this.tsmgenId_CheckedChanged);
            // 
            // DescricaoTextBox
            // 
            this.DescricaoTextBox.AccessibleName = "1";
            this.DescricaoTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.DescricaoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.generoBindingSource, "gen_Descricao", true));
            this.DescricaoTextBox.Location = new System.Drawing.Point(75, 75);
            this.DescricaoTextBox.Name = "DescricaoTextBox";
            this.DescricaoTextBox.Size = new System.Drawing.Size(225, 20);
            this.DescricaoTextBox.TabIndex = 0;
            this.ttpDicas.SetToolTip(this.DescricaoTextBox, "Descrição do Gênero");
            // 
            // lblGenId
            // 
            this.lblGenId.AutoSize = true;
            this.lblGenId.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.generoBindingSource, "gen_Id", true));
            this.lblGenId.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenId.Location = new System.Drawing.Point(3, 17);
            this.lblGenId.Name = "lblGenId";
            this.lblGenId.Size = new System.Drawing.Size(44, 31);
            this.lblGenId.TabIndex = 8;
            this.lblGenId.Text = "00";
            this.lblGenId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGenId.TextChanged += new System.EventHandler(this.lblGenId_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(347, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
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
            this.btnDel.Location = new System.Drawing.Point(204, 12);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 45);
            this.btnDel.TabIndex = 4;
            this.ttpDicas.SetToolTip(this.btnDel, "Excluir Gênero Selecionado");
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
            this.btnAdd.Location = new System.Drawing.Point(97, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 2;
            this.ttpDicas.SetToolTip(this.btnAdd, "Adicionar Novo Gênero");
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 211);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 13);
            this.label1.TabIndex = 30;
            this.label1.Text = "Gêneros Cadastrados:";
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
            this.btnSalvar.Location = new System.Drawing.Point(148, 7);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(50, 50);
            this.btnSalvar.TabIndex = 3;
            this.ttpDicas.SetToolTip(this.btnSalvar, "Salvar");
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            this.btnSalvar.MouseEnter += new System.EventHandler(this.btnSalvar_MouseEnter);
            this.btnSalvar.MouseLeave += new System.EventHandler(this.btnSalvar_MouseLeave);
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
            this.panel1.Controls.Add(this.lblGenId);
            this.panel1.Controls.Add(this.DescricaoTextBox);
            this.panel1.Controls.Add(gen_DescricaoLabel);
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(347, 146);
            this.panel1.TabIndex = 37;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(3, 1);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(92, 16);
            this.lblStatus.TabIndex = 46;
            this.lblStatus.Text = "Consultando...";
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            // 
            // dvdTableAdapter
            // 
            this.dvdTableAdapter.ClearBeforeFill = true;
            // 
            // errErro
            // 
            this.errErro.ContainerControl = this;
            // 
            // frmCadGenero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 382);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.generoDataGridView);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmCadGenero";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Gêneros";
            this.Load += new System.EventHandler(this.frmCadGenero_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.generoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.generoDataGridView)).EndInit();
            this.cmsColunasCell.ResumeLayout(false);
            this.cmsColunasGenero.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errErro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public System.Windows.Forms.BindingSource generoBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.GeneroTableAdapter generoTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.DataGridView generoDataGridView;
        public System.Windows.Forms.TextBox DescricaoTextBox;
        public System.Windows.Forms.Label lblGenId;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnSalvar;
        public System.Windows.Forms.ContextMenuStrip cmsColunasGenero;
        public System.Windows.Forms.ToolStripMenuItem tsmgenId;
        public System.Windows.Forms.ToolStripMenuItem tsmgenDtCadastro;
        public System.Windows.Forms.ToolStripMenuItem tsmgenDescricao;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label lblStatus;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dvdTableAdapter;
        public System.Windows.Forms.ToolTip ttpDicas;
        public System.Windows.Forms.ErrorProvider errErro;
        private System.Windows.Forms.ContextMenuStrip cmsColunasCell;
        private System.Windows.Forms.ToolStripMenuItem adicionarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn gen_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn gen_Descricao;
        private System.Windows.Forms.DataGridViewTextBoxColumn gen_DtCadastro;


    }
}