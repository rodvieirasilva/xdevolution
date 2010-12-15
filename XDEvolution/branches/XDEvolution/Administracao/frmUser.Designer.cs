namespace XDEvolution.Administracao
{
    partial class frmUser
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
            System.Windows.Forms.Label usr_LoginLabel;
            System.Windows.Forms.Label usr_SenhaLabel;
            System.Windows.Forms.Label usr_NivelLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUser));
            this.dataSet_Dados_Do_Banco_All = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.usuarioTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.UsuarioTableAdapter();
            this.locacaoTableAdapter = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.usr_LoginTextBox = new System.Windows.Forms.TextBox();
            this.usuarioBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usr_SenhaTextBox = new System.Windows.Forms.TextBox();
            this.usuarioDataGridView = new System.Windows.Forms.DataGridView();
            this.usr_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usr_Login = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usr_Nivel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasUser = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.loginToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nivelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usr_NivelNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.usr_IdLabel1 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtConfirmaSenha = new System.Windows.Forms.TextBox();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.usr_FotoPictureBox = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.tableAdapterManager = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            usr_LoginLabel = new System.Windows.Forms.Label();
            usr_SenhaLabel = new System.Windows.Forms.Label();
            usr_NivelLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuarioBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuarioDataGridView)).BeginInit();
            this.cmsColunasUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usr_NivelNumericUpDown)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usr_FotoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // usr_LoginLabel
            // 
            usr_LoginLabel.AutoSize = true;
            usr_LoginLabel.Location = new System.Drawing.Point(70, 89);
            usr_LoginLabel.Name = "usr_LoginLabel";
            usr_LoginLabel.Size = new System.Drawing.Size(36, 13);
            usr_LoginLabel.TabIndex = 3;
            usr_LoginLabel.Text = "Login:";
            // 
            // usr_SenhaLabel
            // 
            usr_SenhaLabel.AutoSize = true;
            usr_SenhaLabel.Location = new System.Drawing.Point(65, 119);
            usr_SenhaLabel.Name = "usr_SenhaLabel";
            usr_SenhaLabel.Size = new System.Drawing.Size(41, 13);
            usr_SenhaLabel.TabIndex = 5;
            usr_SenhaLabel.Text = "Senha:";
            // 
            // usr_NivelLabel
            // 
            usr_NivelLabel.AutoSize = true;
            usr_NivelLabel.Location = new System.Drawing.Point(227, 89);
            usr_NivelLabel.Name = "usr_NivelLabel";
            usr_NivelLabel.Size = new System.Drawing.Size(34, 13);
            usr_NivelLabel.TabIndex = 10;
            usr_NivelLabel.Text = "Nivel:";
            // 
            // dataSet_Dados_Do_Banco_All
            // 
            this.dataSet_Dados_Do_Banco_All.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usuarioTableAdapter
            // 
            this.usuarioTableAdapter.ClearBeforeFill = true;
            // 
            // locacaoTableAdapter
            // 
            this.locacaoTableAdapter.ClearBeforeFill = true;
            // 
            // usr_LoginTextBox
            // 
            this.usr_LoginTextBox.AccessibleName = "0";
            this.usr_LoginTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.usuarioBindingSource, "usr_Login", true));
            this.usr_LoginTextBox.Location = new System.Drawing.Point(112, 85);
            this.usr_LoginTextBox.MaxLength = 15;
            this.usr_LoginTextBox.Name = "usr_LoginTextBox";
            this.usr_LoginTextBox.Size = new System.Drawing.Size(100, 20);
            this.usr_LoginTextBox.TabIndex = 1;
            this.ttpDicas.SetToolTip(this.usr_LoginTextBox, "Não é permitdo \\,:,*,?,\\,<,>,|,^,/, [, \"-, ¨, #, +, %, *, ], =, ~ neste campo!!!");
            this.usr_LoginTextBox.TextChanged += new System.EventHandler(this.usr_LoginTextBox_TextChanged);
            // 
            // usuarioBindingSource
            // 
            this.usuarioBindingSource.DataMember = "Usuario";
            this.usuarioBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All;
            // 
            // usr_SenhaTextBox
            // 
            this.usr_SenhaTextBox.AccessibleName = "0";
            this.usr_SenhaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.usuarioBindingSource, "usr_Senha", true));
            this.usr_SenhaTextBox.Location = new System.Drawing.Point(112, 115);
            this.usr_SenhaTextBox.MaxLength = 8;
            this.usr_SenhaTextBox.Name = "usr_SenhaTextBox";
            this.usr_SenhaTextBox.PasswordChar = '*';
            this.usr_SenhaTextBox.Size = new System.Drawing.Size(100, 20);
            this.usr_SenhaTextBox.TabIndex = 2;
            this.ttpDicas.SetToolTip(this.usr_SenhaTextBox, "Senha Usuário");
            // 
            // usuarioDataGridView
            // 
            this.usuarioDataGridView.AccessibleName = "3";
            this.usuarioDataGridView.AllowUserToAddRows = false;
            this.usuarioDataGridView.AllowUserToDeleteRows = false;
            this.usuarioDataGridView.AllowUserToOrderColumns = true;
            this.usuarioDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.usuarioDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.usuarioDataGridView.AutoGenerateColumns = false;
            this.usuarioDataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.usuarioDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.usuarioDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.usuarioDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.usuarioDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.usuarioDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.usr_Id,
            this.usr_Login,
            this.dataGridViewTextBoxColumn3,
            this.usr_Nivel});
            this.usuarioDataGridView.ContextMenuStrip = this.cmsColunasUser;
            this.usuarioDataGridView.DataSource = this.usuarioBindingSource;
            this.usuarioDataGridView.GridColor = System.Drawing.Color.White;
            this.usuarioDataGridView.Location = new System.Drawing.Point(9, 274);
            this.usuarioDataGridView.Name = "usuarioDataGridView";
            this.usuarioDataGridView.ReadOnly = true;
            this.usuarioDataGridView.RowHeadersVisible = false;
            this.usuarioDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.usuarioDataGridView.Size = new System.Drawing.Size(204, 126);
            this.usuarioDataGridView.TabIndex = 8;
            this.ttpDicas.SetToolTip(this.usuarioDataGridView, "Navegue entre os Usuários Cadastrados");
            this.usuarioDataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.usuarioDataGridView_ColumnDisplayIndexChanged);
            // 
            // usr_Id
            // 
            this.usr_Id.DataPropertyName = "usr_Id";
            this.usr_Id.HeaderText = "usr_Id";
            this.usr_Id.Name = "usr_Id";
            this.usr_Id.ReadOnly = true;
            this.usr_Id.Visible = false;
            // 
            // usr_Login
            // 
            this.usr_Login.DataPropertyName = "usr_Login";
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            this.usr_Login.DefaultCellStyle = dataGridViewCellStyle2;
            this.usr_Login.HeaderText = "Login";
            this.usr_Login.Name = "usr_Login";
            this.usr_Login.ReadOnly = true;
            this.usr_Login.Width = 150;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "usr_Senha";
            this.dataGridViewTextBoxColumn3.HeaderText = "usr_Senha";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Visible = false;
            // 
            // usr_Nivel
            // 
            this.usr_Nivel.DataPropertyName = "usr_Nivel";
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            this.usr_Nivel.DefaultCellStyle = dataGridViewCellStyle3;
            this.usr_Nivel.HeaderText = "Nível";
            this.usr_Nivel.Name = "usr_Nivel";
            this.usr_Nivel.ReadOnly = true;
            this.usr_Nivel.Width = 50;
            // 
            // cmsColunasUser
            // 
            this.cmsColunasUser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loginToolStripMenuItem,
            this.nivelToolStripMenuItem});
            this.cmsColunasUser.Name = "cmsColunasUser";
            this.cmsColunasUser.Size = new System.Drawing.Size(153, 70);
            // 
            // loginToolStripMenuItem
            // 
            this.loginToolStripMenuItem.Checked = true;
            this.loginToolStripMenuItem.CheckOnClick = true;
            this.loginToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            this.loginToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.loginToolStripMenuItem.Text = "Login";
            this.loginToolStripMenuItem.CheckedChanged += new System.EventHandler(this.nomeUsuárioToolStripMenuItem_CheckedChanged);
            // 
            // nivelToolStripMenuItem
            // 
            this.nivelToolStripMenuItem.Checked = true;
            this.nivelToolStripMenuItem.CheckOnClick = true;
            this.nivelToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.nivelToolStripMenuItem.Name = "nivelToolStripMenuItem";
            this.nivelToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.nivelToolStripMenuItem.Text = "Nível";
            this.nivelToolStripMenuItem.CheckedChanged += new System.EventHandler(this.nomeUsuárioToolStripMenuItem_CheckedChanged);
            // 
            // usr_NivelNumericUpDown
            // 
            this.usr_NivelNumericUpDown.AccessibleName = "3";
            this.usr_NivelNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.usuarioBindingSource, "usr_Nivel", true));
            this.usr_NivelNumericUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usr_NivelNumericUpDown.Location = new System.Drawing.Point(230, 113);
            this.usr_NivelNumericUpDown.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.usr_NivelNumericUpDown.Name = "usr_NivelNumericUpDown";
            this.usr_NivelNumericUpDown.Size = new System.Drawing.Size(49, 49);
            this.usr_NivelNumericUpDown.TabIndex = 4;
            this.ttpDicas.SetToolTip(this.usr_NivelNumericUpDown, "Nivel zero apenas vizualizar, 1 apenas locação e cadastros , 2 locação cadastros " +
                    "e exclusões!!!");
            // 
            // panel1
            // 
            this.panel1.AccessibleName = "c";
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.usr_IdLabel1);
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtConfirmaSenha);
            this.panel1.Controls.Add(this.usr_NivelNumericUpDown);
            this.panel1.Controls.Add(usr_NivelLabel);
            this.panel1.Controls.Add(this.btnDel);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnSalvar);
            this.panel1.Controls.Add(this.usr_SenhaTextBox);
            this.panel1.Controls.Add(usr_SenhaLabel);
            this.panel1.Controls.Add(usr_LoginLabel);
            this.panel1.Controls.Add(this.usr_LoginTextBox);
            this.panel1.Location = new System.Drawing.Point(0, 51);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(352, 189);
            this.panel1.TabIndex = 37;
            // 
            // usr_IdLabel1
            // 
            this.usr_IdLabel1.AutoSize = true;
            this.usr_IdLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.usuarioBindingSource, "usr_Id", true));
            this.usr_IdLabel1.Location = new System.Drawing.Point(3, 14);
            this.usr_IdLabel1.Name = "usr_IdLabel1";
            this.usr_IdLabel1.Size = new System.Drawing.Size(19, 13);
            this.usr_IdLabel1.TabIndex = 45;
            this.usr_IdLabel1.Text = "00";
            this.usr_IdLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.usr_IdLabel1.TextChanged += new System.EventHandler(this.usr_IdLabel1_TextChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(3, 1);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(75, 13);
            this.lblStatus.TabIndex = 44;
            this.lblStatus.Text = "Consultando...";
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 144);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 36;
            this.label1.Text = "Confirmar Senha:";
            // 
            // txtConfirmaSenha
            // 
            this.txtConfirmaSenha.AccessibleName = "0";
            this.txtConfirmaSenha.Location = new System.Drawing.Point(112, 142);
            this.txtConfirmaSenha.MaxLength = 8;
            this.txtConfirmaSenha.Name = "txtConfirmaSenha";
            this.txtConfirmaSenha.PasswordChar = '*';
            this.txtConfirmaSenha.Size = new System.Drawing.Size(100, 20);
            this.txtConfirmaSenha.TabIndex = 3;
            this.ttpDicas.SetToolTip(this.txtConfirmaSenha, "Confirme a senha do Usuário");
            // 
            // btnDel
            // 
            this.btnDel.AccessibleName = "3";
            this.btnDel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDel.BackgroundImage")));
            this.btnDel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDel.FlatAppearance.BorderSize = 0;
            this.btnDel.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Location = new System.Drawing.Point(205, 12);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 45);
            this.btnDel.TabIndex = 7;
            this.ttpDicas.SetToolTip(this.btnDel, "Excluir Usuário Atual");
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            this.btnDel.MouseEnter += new System.EventHandler(this.btnDel_MouseEnter);
            this.btnDel.MouseLeave += new System.EventHandler(this.btnDel_MouseLeave);
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleName = "3";
            this.btnAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAdd.BackgroundImage")));
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(98, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 5;
            this.ttpDicas.SetToolTip(this.btnAdd, "Adicionar Novo Usuário");
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // btnSalvar
            // 
            this.btnSalvar.AccessibleName = "0";
            this.btnSalvar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSalvar.BackgroundImage")));
            this.btnSalvar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Location = new System.Drawing.Point(149, 7);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(50, 50);
            this.btnSalvar.TabIndex = 6;
            this.ttpDicas.SetToolTip(this.btnSalvar, "Salvar");
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            this.btnSalvar.MouseEnter += new System.EventHandler(this.btnSalvar_MouseEnter);
            this.btnSalvar.MouseLeave += new System.EventHandler(this.btnSalvar_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Gray;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(352, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 38;
            this.pictureBox1.TabStop = false;
            // 
            // usr_FotoPictureBox
            // 
            this.usr_FotoPictureBox.AccessibleName = "3";
            this.usr_FotoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.usr_FotoPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.usuarioBindingSource, "usr_Foto", true));
            this.usr_FotoPictureBox.Location = new System.Drawing.Point(236, 274);
            this.usr_FotoPictureBox.Name = "usr_FotoPictureBox";
            this.usr_FotoPictureBox.Size = new System.Drawing.Size(106, 126);
            this.usr_FotoPictureBox.TabIndex = 35;
            this.usr_FotoPictureBox.TabStop = false;
            this.ttpDicas.SetToolTip(this.usr_FotoPictureBox, "Clique para escolher uma Foto");
            this.usr_FotoPictureBox.Click += new System.EventHandler(this.usr_FotoPictureBox_DoubleClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 257);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 13);
            this.label2.TabIndex = 39;
            this.label2.Text = "Usuários Cadastrados:";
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
            // frmUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(352, 416);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.usr_FotoPictureBox);
            this.Controls.Add(this.usuarioDataGridView);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmUser";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Contas de Usuário";
            this.Load += new System.EventHandler(this.frmUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuarioBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usuarioDataGridView)).EndInit();
            this.cmsColunasUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.usr_NivelNumericUpDown)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usr_FotoPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.UsuarioTableAdapter usuarioTableAdapter;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager;
        public System.Windows.Forms.TextBox usr_LoginTextBox;
        public System.Windows.Forms.TextBox usr_SenhaTextBox;
        public System.Windows.Forms.BindingSource usuarioBindingSource;
        public System.Windows.Forms.DataGridView usuarioDataGridView;
        public System.Windows.Forms.NumericUpDown usr_NivelNumericUpDown;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.Button btnSalvar;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtConfirmaSenha;
        public System.Windows.Forms.PictureBox usr_FotoPictureBox;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label lblStatus;
        public System.Windows.Forms.Label usr_IdLabel1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter;
        public System.Windows.Forms.ToolTip ttpDicas;
        public System.Windows.Forms.ContextMenuStrip cmsColunasUser;
        public System.Windows.Forms.ToolStripMenuItem loginToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem nivelToolStripMenuItem;
        public System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn usr_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn usr_Login;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn usr_Nivel;

    }
}