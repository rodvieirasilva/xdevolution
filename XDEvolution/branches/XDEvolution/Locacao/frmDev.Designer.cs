namespace XDEvolution.Locacao
{
    partial class frmDev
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
            System.Windows.Forms.Label dVDLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDev));
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudTotal = new System.Windows.Forms.NumericUpDown();
            this.cli_NomeLabel = new System.Windows.Forms.Label();
            this.loc_IdLabel = new System.Windows.Forms.Label();
            this.cmsColunasCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.devolverFilmeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosFilmeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsColunasItemLocação = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmlocDVDNome = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmlociteValor = new System.Windows.Forms.ToolStripMenuItem();
            this.devoluçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.itemLocacaoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.itemLocacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter();
            this.lblPago = new System.Windows.Forms.Label();
            this.btnDevolver = new System.Windows.Forms.Button();
            this.locacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.dvdTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.dVDLabel1 = new System.Windows.Forms.Label();
            this.btn1Star = new System.Windows.Forms.Button();
            this.btn2Star = new System.Windows.Forms.Button();
            this.btn3Star = new System.Windows.Forms.Button();
            this.btn4Star = new System.Windows.Forms.Button();
            this.btn5Star = new System.Windows.Forms.Button();
            this.panStars = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDependente = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblAtendente = new System.Windows.Forms.Label();
            this.totDicas = new System.Windows.Forms.ToolTip(this.components);
            this.itemLocacaoDataGridView = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.Atrasado = new System.Windows.Forms.DataGridViewImageColumn();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DVD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ite_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_Estrelas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dvd_NumeroLocacoes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loc_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ite_Valor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataLocacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dVDLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).BeginInit();
            this.cmsColunasCell.SuspendLayout();
            this.cmsColunasItemLocação.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panStars.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // dVDLabel
            // 
            dVDLabel.AutoSize = true;
            dVDLabel.Location = new System.Drawing.Point(17, 390);
            dVDLabel.Name = "dVDLabel";
            dVDLabel.Size = new System.Drawing.Size(85, 13);
            dVDLabel.TabIndex = 27;
            dVDLabel.Text = "Avalie este Item:";
            dVDLabel.Click += new System.EventHandler(this.dVDLabel_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Locação Nº:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "Cliente:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(369, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 22;
            this.label3.Text = "Total:";
            // 
            // nudTotal
            // 
            this.nudTotal.AccessibleName = "1";
            this.nudTotal.DecimalPlaces = 2;
            this.nudTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudTotal.Location = new System.Drawing.Point(372, 80);
            this.nudTotal.Name = "nudTotal";
            this.nudTotal.Size = new System.Drawing.Size(73, 38);
            this.nudTotal.TabIndex = 0;
            this.nudTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.totDicas.SetToolTip(this.nudTotal, "Preço total dos Itens");
            // 
            // cli_NomeLabel
            // 
            this.cli_NomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cli_NomeLabel.ForeColor = System.Drawing.Color.Blue;
            this.cli_NomeLabel.Location = new System.Drawing.Point(85, 93);
            this.cli_NomeLabel.Name = "cli_NomeLabel";
            this.cli_NomeLabel.Size = new System.Drawing.Size(281, 20);
            this.cli_NomeLabel.TabIndex = 20;
            this.cli_NomeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.totDicas.SetToolTip(this.cli_NomeLabel, "Nome do Cliente");
            // 
            // loc_IdLabel
            // 
            this.loc_IdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loc_IdLabel.ForeColor = System.Drawing.Color.Red;
            this.loc_IdLabel.Location = new System.Drawing.Point(85, 60);
            this.loc_IdLabel.Name = "loc_IdLabel";
            this.loc_IdLabel.Size = new System.Drawing.Size(77, 20);
            this.loc_IdLabel.TabIndex = 19;
            this.loc_IdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.totDicas.SetToolTip(this.loc_IdLabel, "Número da Locação");
            // 
            // cmsColunasCell
            // 
            this.cmsColunasCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.devolverFilmeToolStripMenuItem,
            this.verDadosFilmeToolStripMenuItem});
            this.cmsColunasCell.Name = "cmsColunasCell";
            this.cmsColunasCell.Size = new System.Drawing.Size(159, 48);
            // 
            // devolverFilmeToolStripMenuItem
            // 
            this.devolverFilmeToolStripMenuItem.AccessibleName = "1";
            this.devolverFilmeToolStripMenuItem.Name = "devolverFilmeToolStripMenuItem";
            this.devolverFilmeToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.devolverFilmeToolStripMenuItem.Text = "Devolver Filme";
            this.devolverFilmeToolStripMenuItem.Click += new System.EventHandler(this.btnDevolver_Click);
            // 
            // verDadosFilmeToolStripMenuItem
            // 
            this.verDadosFilmeToolStripMenuItem.AccessibleName = "0";
            this.verDadosFilmeToolStripMenuItem.Name = "verDadosFilmeToolStripMenuItem";
            this.verDadosFilmeToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.verDadosFilmeToolStripMenuItem.Text = "Ver dados Filme";
            this.verDadosFilmeToolStripMenuItem.Click += new System.EventHandler(this.verDadosFilmeToolStripMenuItem_Click);
            // 
            // cmsColunasItemLocação
            // 
            this.cmsColunasItemLocação.AccessibleName = "0";
            this.cmsColunasItemLocação.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmlocDVDNome,
            this.tsmlociteValor,
            this.devoluçãoToolStripMenuItem});
            this.cmsColunasItemLocação.Name = "cmsColunasItemLocação";
            this.cmsColunasItemLocação.Size = new System.Drawing.Size(131, 70);
            // 
            // tsmlocDVDNome
            // 
            this.tsmlocDVDNome.AccessibleName = "0";
            this.tsmlocDVDNome.Checked = true;
            this.tsmlocDVDNome.CheckOnClick = true;
            this.tsmlocDVDNome.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlocDVDNome.Name = "tsmlocDVDNome";
            this.tsmlocDVDNome.Size = new System.Drawing.Size(130, 22);
            this.tsmlocDVDNome.Text = "Filme";
            this.tsmlocDVDNome.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // tsmlociteValor
            // 
            this.tsmlociteValor.AccessibleName = "0";
            this.tsmlociteValor.Checked = true;
            this.tsmlociteValor.CheckOnClick = true;
            this.tsmlociteValor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmlociteValor.Name = "tsmlociteValor";
            this.tsmlociteValor.Size = new System.Drawing.Size(130, 22);
            this.tsmlociteValor.Text = "Valor";
            this.tsmlociteValor.CheckedChanged += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // devoluçãoToolStripMenuItem
            // 
            this.devoluçãoToolStripMenuItem.Checked = true;
            this.devoluçãoToolStripMenuItem.CheckOnClick = true;
            this.devoluçãoToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.devoluçãoToolStripMenuItem.Name = "devoluçãoToolStripMenuItem";
            this.devoluçãoToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.devoluçãoToolStripMenuItem.Text = "Devolução";
            this.devoluçãoToolStripMenuItem.Click += new System.EventHandler(this.tsmlocId_CheckedChanged);
            // 
            // itemLocacaoBindingSource
            // 
            this.itemLocacaoBindingSource.DataMember = "ItemLocacao";
            this.itemLocacaoBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Azure;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(456, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // itemLocacaoTableAdapter
            // 
            this.itemLocacaoTableAdapter.ClearBeforeFill = true;
            // 
            // lblPago
            // 
            this.lblPago.AutoSize = true;
            this.lblPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPago.ForeColor = System.Drawing.Color.Red;
            this.lblPago.Location = new System.Drawing.Point(327, 126);
            this.lblPago.Name = "lblPago";
            this.lblPago.Size = new System.Drawing.Size(118, 13);
            this.lblPago.TabIndex = 26;
            this.lblPago.Text = "A Pagar na Entrega";
            this.lblPago.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.totDicas.SetToolTip(this.lblPago, "Status da Locação");
            this.lblPago.TextChanged += new System.EventHandler(this.lblPago_TextChanged);
            // 
            // btnDevolver
            // 
            this.btnDevolver.AccessibleName = "1";
            this.btnDevolver.Location = new System.Drawing.Point(12, 353);
            this.btnDevolver.Name = "btnDevolver";
            this.btnDevolver.Size = new System.Drawing.Size(435, 23);
            this.btnDevolver.TabIndex = 2;
            this.btnDevolver.Text = "Devolver";
            this.totDicas.SetToolTip(this.btnDevolver, "Selecione a quantidade de estrelas e devolva o filme");
            this.btnDevolver.UseVisualStyleBackColor = true;
            this.btnDevolver.Click += new System.EventHandler(this.btnDevolver_Click);
            // 
            // locacaoTableAdapter
            // 
            this.locacaoTableAdapter.ClearBeforeFill = true;
            // 
            // dvdTableAdapter
            // 
            this.dvdTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriaTableAdapter = null;
            this.tableAdapterManager.ClienteTableAdapter = null;
            this.tableAdapterManager.DependenteTableAdapter = null;
            this.tableAdapterManager.GeneroTableAdapter = null;
            this.tableAdapterManager.LocacaoTableAdapter = this.locacaoTableAdapter;
            this.tableAdapterManager.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsuarioTableAdapter = null;
            // 
            // dVDLabel1
            // 
            this.dVDLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.itemLocacaoBindingSource, "DVD", true));
            this.dVDLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dVDLabel1.Location = new System.Drawing.Point(108, 385);
            this.dVDLabel1.Name = "dVDLabel1";
            this.dVDLabel1.Size = new System.Drawing.Size(217, 23);
            this.dVDLabel1.TabIndex = 28;
            this.dVDLabel1.Text = "TÍTULO DO FILME";
            this.dVDLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.totDicas.SetToolTip(this.dVDLabel1, "Título do filme selecionado");
            this.dVDLabel1.Click += new System.EventHandler(this.dVDLabel1_Click);
            // 
            // btn1Star
            // 
            this.btn1Star.AccessibleName = "1";
            this.btn1Star.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn1Star.BackgroundImage")));
            this.btn1Star.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn1Star.FlatAppearance.BorderSize = 0;
            this.btn1Star.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.btn1Star.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.btn1Star.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1Star.Location = new System.Drawing.Point(4, 3);
            this.btn1Star.Name = "btn1Star";
            this.btn1Star.Size = new System.Drawing.Size(20, 20);
            this.btn1Star.TabIndex = 29;
            this.btn1Star.TabStop = false;
            this.btn1Star.UseVisualStyleBackColor = true;
            this.btn1Star.Click += new System.EventHandler(this.btn1Star_Click);
            this.btn1Star.MouseEnter += new System.EventHandler(this.btn1Star_MouseEnter);
            // 
            // btn2Star
            // 
            this.btn2Star.AccessibleName = "1";
            this.btn2Star.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn2Star.BackgroundImage")));
            this.btn2Star.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn2Star.FlatAppearance.BorderSize = 0;
            this.btn2Star.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.btn2Star.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.btn2Star.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2Star.Location = new System.Drawing.Point(25, 3);
            this.btn2Star.Name = "btn2Star";
            this.btn2Star.Size = new System.Drawing.Size(20, 20);
            this.btn2Star.TabIndex = 30;
            this.btn2Star.TabStop = false;
            this.btn2Star.UseVisualStyleBackColor = true;
            this.btn2Star.Click += new System.EventHandler(this.btn1Star_Click);
            this.btn2Star.MouseEnter += new System.EventHandler(this.btn2Star_MouseEnter);
            // 
            // btn3Star
            // 
            this.btn3Star.AccessibleName = "1";
            this.btn3Star.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn3Star.BackgroundImage")));
            this.btn3Star.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn3Star.FlatAppearance.BorderSize = 0;
            this.btn3Star.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.btn3Star.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.btn3Star.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3Star.Location = new System.Drawing.Point(46, 3);
            this.btn3Star.Name = "btn3Star";
            this.btn3Star.Size = new System.Drawing.Size(20, 20);
            this.btn3Star.TabIndex = 31;
            this.btn3Star.TabStop = false;
            this.btn3Star.UseVisualStyleBackColor = true;
            this.btn3Star.Click += new System.EventHandler(this.btn1Star_Click);
            this.btn3Star.MouseEnter += new System.EventHandler(this.btn3Star_MouseEnter);
            // 
            // btn4Star
            // 
            this.btn4Star.AccessibleName = "1";
            this.btn4Star.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn4Star.BackgroundImage")));
            this.btn4Star.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn4Star.FlatAppearance.BorderSize = 0;
            this.btn4Star.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.btn4Star.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.btn4Star.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4Star.Location = new System.Drawing.Point(67, 3);
            this.btn4Star.Name = "btn4Star";
            this.btn4Star.Size = new System.Drawing.Size(20, 20);
            this.btn4Star.TabIndex = 32;
            this.btn4Star.TabStop = false;
            this.btn4Star.UseVisualStyleBackColor = true;
            this.btn4Star.Click += new System.EventHandler(this.btn1Star_Click);
            this.btn4Star.MouseEnter += new System.EventHandler(this.btn4Star_MouseEnter);
            // 
            // btn5Star
            // 
            this.btn5Star.AccessibleName = "1";
            this.btn5Star.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn5Star.BackgroundImage")));
            this.btn5Star.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn5Star.FlatAppearance.BorderSize = 0;
            this.btn5Star.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.btn5Star.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.btn5Star.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5Star.Location = new System.Drawing.Point(89, 3);
            this.btn5Star.Name = "btn5Star";
            this.btn5Star.Size = new System.Drawing.Size(20, 20);
            this.btn5Star.TabIndex = 33;
            this.btn5Star.TabStop = false;
            this.btn5Star.UseVisualStyleBackColor = true;
            this.btn5Star.Click += new System.EventHandler(this.btn1Star_Click);
            this.btn5Star.MouseEnter += new System.EventHandler(this.btn5Star_MouseEnter);
            // 
            // panStars
            // 
            this.panStars.AccessibleName = "c";
            this.panStars.Controls.Add(this.btn5Star);
            this.panStars.Controls.Add(this.btn2Star);
            this.panStars.Controls.Add(this.btn3Star);
            this.panStars.Controls.Add(this.btn4Star);
            this.panStars.Controls.Add(this.btn1Star);
            this.panStars.Location = new System.Drawing.Point(331, 383);
            this.panStars.Name = "panStars";
            this.panStars.Size = new System.Drawing.Size(114, 27);
            this.panStars.TabIndex = 34;
            this.totDicas.SetToolTip(this.panStars, "Quantidade de estrelas");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 36;
            this.label1.Text = "Dependente:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDependente
            // 
            this.lblDependente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDependente.ForeColor = System.Drawing.Color.Green;
            this.lblDependente.Location = new System.Drawing.Point(85, 122);
            this.lblDependente.Name = "lblDependente";
            this.lblDependente.Size = new System.Drawing.Size(236, 20);
            this.lblDependente.TabIndex = 35;
            this.lblDependente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.totDicas.SetToolTip(this.lblDependente, "Nome do Dependente");
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(168, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 13);
            this.label6.TabIndex = 37;
            this.label6.Text = "Atendente:";
            // 
            // lblAtendente
            // 
            this.lblAtendente.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAtendente.Location = new System.Drawing.Point(230, 59);
            this.lblAtendente.Name = "lblAtendente";
            this.lblAtendente.Size = new System.Drawing.Size(100, 23);
            this.lblAtendente.TabIndex = 38;
            this.lblAtendente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.totDicas.SetToolTip(this.lblAtendente, "Login do Atendente");
            // 
            // itemLocacaoDataGridView
            // 
            this.itemLocacaoDataGridView.AccessibleName = "1";
            this.itemLocacaoDataGridView.AllowUserToAddRows = false;
            this.itemLocacaoDataGridView.AllowUserToDeleteRows = false;
            this.itemLocacaoDataGridView.AllowUserToOrderColumns = true;
            this.itemLocacaoDataGridView.AllowUserToResizeRows = false;
            this.itemLocacaoDataGridView.AutoGenerateColumns = false;
            this.itemLocacaoDataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.itemLocacaoDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.itemLocacaoDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.itemLocacaoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemLocacaoDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Atrasado,
            this.Codigo,
            this.DVD,
            this.ite_Id,
            this.dvd_Id,
            this.dvd_Estrelas,
            this.Pago,
            this.dvd_NumeroLocacoes,
            this.loc_Id,
            this.ite_Valor,
            this.DataLocacao});
            this.itemLocacaoDataGridView.ContextMenuStrip = this.cmsColunasItemLocação;
            this.itemLocacaoDataGridView.DataSource = this.itemLocacaoBindingSource;
            this.itemLocacaoDataGridView.GridColor = System.Drawing.Color.CornflowerBlue;
            this.itemLocacaoDataGridView.Location = new System.Drawing.Point(14, 160);
            this.itemLocacaoDataGridView.Name = "itemLocacaoDataGridView";
            this.itemLocacaoDataGridView.ReadOnly = true;
            this.itemLocacaoDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.itemLocacaoDataGridView.RowHeadersVisible = false;
            this.itemLocacaoDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemLocacaoDataGridView.Size = new System.Drawing.Size(435, 187);
            this.itemLocacaoDataGridView.TabIndex = 1;
            this.totDicas.SetToolTip(this.itemLocacaoDataGridView, "Lista de Filmes Alugados");
            this.itemLocacaoDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.itemLocacaoDataGridView_CellContentClick);
            this.itemLocacaoDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.itemLocacaoDataGridView_ColumnDisplayIndexChanged);
            this.itemLocacaoDataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.itemLocacaoDataGridView_ColumnHeaderMouseClick);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(105, 247);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(220, 31);
            this.lblStatus.TabIndex = 39;
            this.lblStatus.Text = "Locação Inativa";
            this.lblStatus.Visible = false;
            // 
            // Atrasado
            // 
            this.Atrasado.HeaderText = "";
            this.Atrasado.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
            this.Atrasado.Name = "Atrasado";
            this.Atrasado.ReadOnly = true;
            this.Atrasado.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Atrasado.Width = 28;
            // 
            // Codigo
            // 
            this.Codigo.DataPropertyName = "Codigo";
            this.Codigo.HeaderText = "Código";
            this.Codigo.Name = "Codigo";
            this.Codigo.ReadOnly = true;
            this.Codigo.Width = 50;
            // 
            // DVD
            // 
            this.DVD.ContextMenuStrip = this.cmsColunasCell;
            this.DVD.DataPropertyName = "DVD";
            this.DVD.HeaderText = "Filme";
            this.DVD.Name = "DVD";
            this.DVD.ReadOnly = true;
            this.DVD.Width = 250;
            // 
            // ite_Id
            // 
            this.ite_Id.DataPropertyName = "ite_Id";
            this.ite_Id.HeaderText = "item";
            this.ite_Id.Name = "ite_Id";
            this.ite_Id.ReadOnly = true;
            this.ite_Id.Visible = false;
            // 
            // dvd_Id
            // 
            this.dvd_Id.DataPropertyName = "dvd_Id";
            this.dvd_Id.HeaderText = "IDDVD";
            this.dvd_Id.Name = "dvd_Id";
            this.dvd_Id.ReadOnly = true;
            this.dvd_Id.Visible = false;
            // 
            // dvd_Estrelas
            // 
            this.dvd_Estrelas.ContextMenuStrip = this.cmsColunasCell;
            this.dvd_Estrelas.DataPropertyName = "dvd_Estrelas";
            this.dvd_Estrelas.HeaderText = "Estrelas";
            this.dvd_Estrelas.Name = "dvd_Estrelas";
            this.dvd_Estrelas.ReadOnly = true;
            this.dvd_Estrelas.Visible = false;
            // 
            // Pago
            // 
            this.Pago.DataPropertyName = "Pago";
            this.Pago.HeaderText = "Pago?";
            this.Pago.Name = "Pago";
            this.Pago.ReadOnly = true;
            this.Pago.Visible = false;
            // 
            // dvd_NumeroLocacoes
            // 
            this.dvd_NumeroLocacoes.ContextMenuStrip = this.cmsColunasCell;
            this.dvd_NumeroLocacoes.DataPropertyName = "dvd_NumeroLocacoes";
            this.dvd_NumeroLocacoes.HeaderText = "Nº Locações";
            this.dvd_NumeroLocacoes.Name = "dvd_NumeroLocacoes";
            this.dvd_NumeroLocacoes.ReadOnly = true;
            this.dvd_NumeroLocacoes.Visible = false;
            // 
            // loc_Id
            // 
            this.loc_Id.ContextMenuStrip = this.cmsColunasCell;
            this.loc_Id.DataPropertyName = "loc_Id";
            this.loc_Id.HeaderText = "loc_Id";
            this.loc_Id.Name = "loc_Id";
            this.loc_Id.ReadOnly = true;
            this.loc_Id.Visible = false;
            // 
            // ite_Valor
            // 
            this.ite_Valor.ContextMenuStrip = this.cmsColunasCell;
            this.ite_Valor.DataPropertyName = "ite_Valor";
            this.ite_Valor.HeaderText = "Valor";
            this.ite_Valor.Name = "ite_Valor";
            this.ite_Valor.ReadOnly = true;
            this.ite_Valor.Width = 50;
            // 
            // DataLocacao
            // 
            this.DataLocacao.DataPropertyName = "ite_DtDevolucao";
            this.DataLocacao.HeaderText = "Devolucao";
            this.DataLocacao.Name = "DataLocacao";
            this.DataLocacao.ReadOnly = true;
            this.DataLocacao.Width = 75;
            // 
            // frmDev
            // 
            this.AcceptButton = this.btnDevolver;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 430);
            this.Controls.Add(this.lblAtendente);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDependente);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(dVDLabel);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cli_NomeLabel);
            this.Controls.Add(this.dVDLabel1);
            this.Controls.Add(this.lblPago);
            this.Controls.Add(this.btnDevolver);
            this.Controls.Add(this.loc_IdLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudTotal);
            this.Controls.Add(this.panStars);
            this.Controls.Add(this.itemLocacaoDataGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmDev";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Devolução";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmDev_FormClosing);
            this.Load += new System.EventHandler(this.frmDev_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTotal)).EndInit();
            this.cmsColunasCell.ResumeLayout(false);
            this.cmsColunasItemLocação.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panStars.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.itemLocacaoDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label loc_IdLabel;
        public System.Windows.Forms.BindingSource itemLocacaoBindingSource;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter itemLocacaoTableAdapter;
        public System.Windows.Forms.NumericUpDown nudTotal;
        public System.Windows.Forms.Label cli_NomeLabel;
        public System.Windows.Forms.Label lblPago;
        public System.Windows.Forms.Label lblDependente;
        public System.Windows.Forms.Label lblAtendente;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Button btnDevolver;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dvdTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.Label dVDLabel1;
        public System.Windows.Forms.Button btn1Star;
        public System.Windows.Forms.Button btn2Star;
        public System.Windows.Forms.Button btn3Star;
        public System.Windows.Forms.Button btn4Star;
        public System.Windows.Forms.Button btn5Star;
        public System.Windows.Forms.ContextMenuStrip cmsColunasItemLocação;
        public System.Windows.Forms.ToolStripMenuItem tsmlocDVDNome;
        public System.Windows.Forms.ToolStripMenuItem tsmlociteValor;
        public System.Windows.Forms.Panel panStars;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.ContextMenuStrip cmsColunasCell;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ite_DtDevolucao;
        private System.Windows.Forms.DataGridViewTextBoxColumn ite_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Id0;
        private System.Windows.Forms.ToolTip totDicas;
        public System.Windows.Forms.ToolStripMenuItem devolverFilmeToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem verDadosFilmeToolStripMenuItem;
        public System.Windows.Forms.DataGridView itemLocacaoDataGridView;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ToolStripMenuItem devoluçãoToolStripMenuItem;
        private System.Windows.Forms.DataGridViewImageColumn Atrasado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn DVD;
        private System.Windows.Forms.DataGridViewTextBoxColumn ite_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_Estrelas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pago;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvd_NumeroLocacoes;
        private System.Windows.Forms.DataGridViewTextBoxColumn loc_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ite_Valor;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataLocacao;
    }
}