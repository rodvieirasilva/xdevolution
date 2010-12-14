namespace XDEvolution.Locacao
{
    partial class frmReserva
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReserva));
            this.lblDVDNomePt = new System.Windows.Forms.Label();
            this.lblDVDCodigo = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.listaEsperaDataGridView = new System.Windows.Forms.DataGridView();
            this.lis_DataReserva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cli_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.apelido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.listaEsperaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.cli_NomeTextBox = new System.Windows.Forms.TextBox();
            this.clienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.radNome = new System.Windows.Forms.RadioButton();
            this.radApelido = new System.Windows.Forms.RadioButton();
            this.btnDel = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.totDicas = new System.Windows.Forms.ToolTip(this.components);
            this.clienteTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.listaEsperaTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.listaEsperaDataGridView)).BeginInit();
            this.cmsColunasCell.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.listaEsperaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDVDNomePt
            // 
            this.lblDVDNomePt.AutoSize = true;
            this.lblDVDNomePt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDVDNomePt.Location = new System.Drawing.Point(62, 21);
            this.lblDVDNomePt.Name = "lblDVDNomePt";
            this.lblDVDNomePt.Size = new System.Drawing.Size(0, 16);
            this.lblDVDNomePt.TabIndex = 4;
            // 
            // lblDVDCodigo
            // 
            this.lblDVDCodigo.AutoSize = true;
            this.lblDVDCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDVDCodigo.Location = new System.Drawing.Point(6, 21);
            this.lblDVDCodigo.Name = "lblDVDCodigo";
            this.lblDVDCodigo.Size = new System.Drawing.Size(50, 16);
            this.lblDVDCodigo.TabIndex = 5;
            this.lblDVDCodigo.Text = "000000";
            this.totDicas.SetToolTip(this.lblDVDCodigo, "ID Filme");
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleName = "1";
            this.btnAdd.Location = new System.Drawing.Point(297, 38);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(96, 23);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Adicionar à Lista";
            this.totDicas.SetToolTip(this.btnAdd, "Adicione a Lista");
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // listaEsperaDataGridView
            // 
            this.listaEsperaDataGridView.AccessibleName = "0";
            this.listaEsperaDataGridView.AllowUserToAddRows = false;
            this.listaEsperaDataGridView.AllowUserToDeleteRows = false;
            this.listaEsperaDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.listaEsperaDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.listaEsperaDataGridView.AutoGenerateColumns = false;
            this.listaEsperaDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.listaEsperaDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listaEsperaDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.listaEsperaDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.listaEsperaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.listaEsperaDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lis_DataReserva,
            this.cli_Id,
            this.cliente,
            this.apelido});
            this.listaEsperaDataGridView.DataSource = this.listaEsperaBindingSource;
            this.listaEsperaDataGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listaEsperaDataGridView.Location = new System.Drawing.Point(0, 217);
            this.listaEsperaDataGridView.Name = "listaEsperaDataGridView";
            this.listaEsperaDataGridView.ReadOnly = true;
            this.listaEsperaDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.listaEsperaDataGridView.RowHeadersVisible = false;
            this.listaEsperaDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.listaEsperaDataGridView.Size = new System.Drawing.Size(429, 288);
            this.listaEsperaDataGridView.TabIndex = 3;
            this.listaEsperaDataGridView.TabStop = false;
            this.totDicas.SetToolTip(this.listaEsperaDataGridView, "Lista de reserva");
            // 
            // lis_DataReserva
            // 
            this.lis_DataReserva.ContextMenuStrip = this.cmsColunasCell;
            this.lis_DataReserva.DataPropertyName = "lis_DataReserva";
            this.lis_DataReserva.HeaderText = "Data da Reserva";
            this.lis_DataReserva.Name = "lis_DataReserva";
            this.lis_DataReserva.ReadOnly = true;
            this.lis_DataReserva.Width = 125;
            // 
            // cmsColunasCell
            // 
            this.cmsColunasCell.AccessibleName = "0";
            this.cmsColunasCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.verDadosToolStripMenuItem,
            this.toolStripMenuItem1,
            this.excluirToolStripMenuItem});
            this.cmsColunasCell.Name = "cmsColunasCell";
            this.cmsColunasCell.Size = new System.Drawing.Size(168, 70);
            // 
            // verDadosToolStripMenuItem
            // 
            this.verDadosToolStripMenuItem.AccessibleName = "0";
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Size = new System.Drawing.Size(167, 22);
            this.verDadosToolStripMenuItem.Text = "Ver Dados Cliente";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.AccessibleName = "0";
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(167, 22);
            this.toolStripMenuItem1.Text = "Ver Dados Filme";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // excluirToolStripMenuItem
            // 
            this.excluirToolStripMenuItem.AccessibleName = "2";
            this.excluirToolStripMenuItem.Name = "excluirToolStripMenuItem";
            this.excluirToolStripMenuItem.Size = new System.Drawing.Size(167, 22);
            this.excluirToolStripMenuItem.Text = "Excluir da Lista";
            this.excluirToolStripMenuItem.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // cli_Id
            // 
            this.cli_Id.ContextMenuStrip = this.cmsColunasCell;
            this.cli_Id.DataPropertyName = "cli_Id";
            this.cli_Id.HeaderText = "cli_Id";
            this.cli_Id.Name = "cli_Id";
            this.cli_Id.ReadOnly = true;
            this.cli_Id.Visible = false;
            // 
            // cliente
            // 
            this.cliente.ContextMenuStrip = this.cmsColunasCell;
            this.cliente.DataPropertyName = "cliente";
            this.cliente.HeaderText = "Cliente";
            this.cliente.Name = "cliente";
            this.cliente.ReadOnly = true;
            this.cliente.Width = 200;
            // 
            // apelido
            // 
            this.apelido.DataPropertyName = "apelido";
            this.apelido.HeaderText = "Apelido";
            this.apelido.Name = "apelido";
            this.apelido.ReadOnly = true;
            // 
            // listaEsperaBindingSource
            // 
            this.listaEsperaBindingSource.DataMember = "ListaEspera";
            this.listaEsperaBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cli_NomeTextBox
            // 
            this.cli_NomeTextBox.AccessibleName = "0";
            this.cli_NomeTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cli_NomeTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.cli_NomeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.cli_NomeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Nome", true));
            this.cli_NomeTextBox.Location = new System.Drawing.Point(6, 39);
            this.cli_NomeTextBox.Name = "cli_NomeTextBox";
            this.cli_NomeTextBox.Size = new System.Drawing.Size(285, 20);
            this.cli_NomeTextBox.TabIndex = 0;
            this.totDicas.SetToolTip(this.cli_NomeTextBox, "Comece a digitar que haverá sugestões");
            // 
            // clienteBindingSource
            // 
            this.clienteBindingSource.DataMember = "Cliente";
            this.clienteBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // radNome
            // 
            this.radNome.AccessibleName = "0";
            this.radNome.AutoSize = true;
            this.radNome.Checked = true;
            this.radNome.Location = new System.Drawing.Point(6, 15);
            this.radNome.Name = "radNome";
            this.radNome.Size = new System.Drawing.Size(120, 17);
            this.radNome.TabIndex = 4;
            this.radNome.TabStop = true;
            this.radNome.Text = "Pesquisar por Nome";
            this.totDicas.SetToolTip(this.radNome, "Tipo de Pesquisa");
            this.radNome.UseVisualStyleBackColor = true;
            this.radNome.CheckedChanged += new System.EventHandler(this.radNome_CheckedChanged);
            // 
            // radApelido
            // 
            this.radApelido.AccessibleName = "0";
            this.radApelido.AutoSize = true;
            this.radApelido.Location = new System.Drawing.Point(132, 15);
            this.radApelido.Name = "radApelido";
            this.radApelido.Size = new System.Drawing.Size(127, 17);
            this.radApelido.TabIndex = 5;
            this.radApelido.Text = "Pesquisar por Apelido";
            this.totDicas.SetToolTip(this.radApelido, "Tipo de Pesquisa");
            this.radApelido.UseVisualStyleBackColor = true;
            this.radApelido.CheckedChanged += new System.EventHandler(this.radApelido_CheckedChanged);
            // 
            // btnDel
            // 
            this.btnDel.AccessibleName = "2";
            this.btnDel.Location = new System.Drawing.Point(15, 188);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(402, 23);
            this.btnDel.TabIndex = 2;
            this.btnDel.Text = "Excluir da Lista";
            this.totDicas.SetToolTip(this.btnDel, "Excluir da Lista de espera");
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(429, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleName = "c";
            this.groupBox1.Controls.Add(this.lblDVDCodigo);
            this.groupBox1.Controls.Add(this.lblDVDNomePt);
            this.groupBox1.Location = new System.Drawing.Point(15, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(402, 48);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filme";
            // 
            // groupBox2
            // 
            this.groupBox2.AccessibleName = "c";
            this.groupBox2.Controls.Add(this.dateTimePicker1);
            this.groupBox2.Controls.Add(this.btnAdd);
            this.groupBox2.Controls.Add(this.radNome);
            this.groupBox2.Controls.Add(this.cli_NomeTextBox);
            this.groupBox2.Controls.Add(this.radApelido);
            this.groupBox2.Location = new System.Drawing.Point(15, 110);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(402, 72);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Clientes";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.AccessibleName = "6";
            this.dateTimePicker1.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.listaEsperaBindingSource, "lis_DataReserva", true));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(295, 14);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(96, 20);
            this.dateTimePicker1.TabIndex = 6;
            this.totDicas.SetToolTip(this.dateTimePicker1, "Data da Reserva");
            // 
            // clienteTableAdapter
            // 
            this.clienteTableAdapter.ClearBeforeFill = true;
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
            // listaEsperaTableAdapter
            // 
            this.listaEsperaTableAdapter.ClearBeforeFill = true;
            // 
            // frmReserva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 505);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.listaEsperaDataGridView);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.Name = "frmReserva";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reservar";
            this.Load += new System.EventHandler(this.frmReserva_Load);
            ((System.ComponentModel.ISupportInitialize)(this.listaEsperaDataGridView)).EndInit();
            this.cmsColunasCell.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.listaEsperaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label lblDVDNomePt;
        public System.Windows.Forms.Label lblDVDCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        public System.Windows.Forms.ContextMenuStrip cmsColunasCell;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public System.Windows.Forms.BindingSource clienteBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter clienteTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter listaEsperaTableAdapter;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.BindingSource listaEsperaBindingSource;
        public System.Windows.Forms.DataGridView listaEsperaDataGridView;
        public System.Windows.Forms.TextBox cli_NomeTextBox;
        public System.Windows.Forms.RadioButton radNome;
        public System.Windows.Forms.RadioButton radApelido;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolTip totDicas;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DataGridViewTextBoxColumn lis_DataReserva;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn apelido;

    }
}