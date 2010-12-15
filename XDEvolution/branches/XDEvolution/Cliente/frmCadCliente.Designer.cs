namespace XDEvolution.Cliente
{
    partial class frmCadCliente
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
            System.Windows.Forms.Label cli_NomeLabel;
            System.Windows.Forms.Label cli_LogradouroLabel;
            System.Windows.Forms.Label cli_BairroLabel;
            System.Windows.Forms.Label cli_CidadeLabel;
            System.Windows.Forms.Label cli_DtNascimentoLabel;
            System.Windows.Forms.Label cli_CPFLabel;
            System.Windows.Forms.Label cli_Fone2Label;
            System.Windows.Forms.Label cli_FoneLabel;
            System.Windows.Forms.Label cli_EmailLabel;
            System.Windows.Forms.Label cli_ApelidoLabel;
            System.Windows.Forms.Label cli_RGLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadCliente));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.clienteBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.clienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet_Dados_Do_Banco_All1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.cli_NomeTextBox = new System.Windows.Forms.TextBox();
            this.cli_LogradouroTextBox = new System.Windows.Forms.TextBox();
            this.cli_BairroTextBox = new System.Windows.Forms.TextBox();
            this.cli_CidadeTextBox = new System.Windows.Forms.TextBox();
            this.cli_DtNascimentoDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.cli_CPFMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.cli_IdLabel1 = new System.Windows.Forms.Label();
            this.btnAddDep = new System.Windows.Forms.Button();
            this.cli_Fone2MaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.cli_FoneMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cli_EmailTextBox = new System.Windows.Forms.TextBox();
            this.dependenteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.depcli_dataGridView = new System.Windows.Forms.DataGridView();
            this.cli_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasCell = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adicionarDependenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirDependenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verDadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dep_DtNascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.depId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_Rg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_Cpf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dep_DtCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsColunasDepenente = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmDepRg = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepNome = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepDtCadastro = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDepCpf = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmdataNascimento = new System.Windows.Forms.ToolStripMenuItem();
            this.depCliBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.chbMostraDependentes = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cli_FotoPictureBox = new System.Windows.Forms.PictureBox();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.cli_ApelidoTextBox = new System.Windows.Forms.TextBox();
            this.btnDelDep = new System.Windows.Forms.Button();
            this.cli_RGMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.clienteTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
            this.depCliTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter();
            this.tableAdapterManager1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager();
            this.listaEsperaTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter();
            this.locacaoTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.pcbCpf = new System.Windows.Forms.PictureBox();
            cli_NomeLabel = new System.Windows.Forms.Label();
            cli_LogradouroLabel = new System.Windows.Forms.Label();
            cli_BairroLabel = new System.Windows.Forms.Label();
            cli_CidadeLabel = new System.Windows.Forms.Label();
            cli_DtNascimentoLabel = new System.Windows.Forms.Label();
            cli_CPFLabel = new System.Windows.Forms.Label();
            cli_Fone2Label = new System.Windows.Forms.Label();
            cli_FoneLabel = new System.Windows.Forms.Label();
            cli_EmailLabel = new System.Windows.Forms.Label();
            cli_ApelidoLabel = new System.Windows.Forms.Label();
            cli_RGLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingNavigator)).BeginInit();
            this.clienteBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depcli_dataGridView)).BeginInit();
            this.cmsColunasCell.SuspendLayout();
            this.cmsColunasDepenente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.depCliBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cli_FotoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbCpf)).BeginInit();
            this.SuspendLayout();
            // 
            // cli_NomeLabel
            // 
            cli_NomeLabel.BackColor = System.Drawing.Color.White;
            cli_NomeLabel.Location = new System.Drawing.Point(123, 103);
            cli_NomeLabel.Name = "cli_NomeLabel";
            cli_NomeLabel.Size = new System.Drawing.Size(38, 13);
            cli_NomeLabel.TabIndex = 20;
            cli_NomeLabel.Text = "Nome:";
            // 
            // cli_LogradouroLabel
            // 
            cli_LogradouroLabel.BackColor = System.Drawing.Color.White;
            cli_LogradouroLabel.Location = new System.Drawing.Point(97, 215);
            cli_LogradouroLabel.Name = "cli_LogradouroLabel";
            cli_LogradouroLabel.Size = new System.Drawing.Size(64, 13);
            cli_LogradouroLabel.TabIndex = 7;
            cli_LogradouroLabel.Text = "Logradouro:";
            // 
            // cli_BairroLabel
            // 
            cli_BairroLabel.BackColor = System.Drawing.Color.White;
            cli_BairroLabel.Location = new System.Drawing.Point(124, 241);
            cli_BairroLabel.Name = "cli_BairroLabel";
            cli_BairroLabel.Size = new System.Drawing.Size(37, 13);
            cli_BairroLabel.TabIndex = 9;
            cli_BairroLabel.Text = "Bairro:";
            // 
            // cli_CidadeLabel
            // 
            cli_CidadeLabel.BackColor = System.Drawing.Color.White;
            cli_CidadeLabel.Location = new System.Drawing.Point(118, 269);
            cli_CidadeLabel.Name = "cli_CidadeLabel";
            cli_CidadeLabel.Size = new System.Drawing.Size(43, 13);
            cli_CidadeLabel.TabIndex = 11;
            cli_CidadeLabel.Text = "Cidade:";
            // 
            // cli_DtNascimentoLabel
            // 
            cli_DtNascimentoLabel.BackColor = System.Drawing.Color.White;
            cli_DtNascimentoLabel.Location = new System.Drawing.Point(112, 185);
            cli_DtNascimentoLabel.Name = "cli_DtNascimentoLabel";
            cli_DtNascimentoLabel.Size = new System.Drawing.Size(49, 13);
            cli_DtNascimentoLabel.TabIndex = 19;
            cli_DtNascimentoLabel.Text = "Dt Nasc:";
            // 
            // cli_CPFLabel
            // 
            cli_CPFLabel.BackColor = System.Drawing.Color.White;
            cli_CPFLabel.Location = new System.Drawing.Point(131, 157);
            cli_CPFLabel.Name = "cli_CPFLabel";
            cli_CPFLabel.Size = new System.Drawing.Size(30, 13);
            cli_CPFLabel.TabIndex = 31;
            cli_CPFLabel.Text = "CPF:";
            // 
            // cli_Fone2Label
            // 
            cli_Fone2Label.BackColor = System.Drawing.Color.White;
            cli_Fone2Label.Location = new System.Drawing.Point(119, 328);
            cli_Fone2Label.Name = "cli_Fone2Label";
            cli_Fone2Label.Size = new System.Drawing.Size(42, 13);
            cli_Fone2Label.TabIndex = 39;
            cli_Fone2Label.Text = "Celular:";
            // 
            // cli_FoneLabel
            // 
            cli_FoneLabel.BackColor = System.Drawing.Color.White;
            cli_FoneLabel.Location = new System.Drawing.Point(109, 301);
            cli_FoneLabel.Name = "cli_FoneLabel";
            cli_FoneLabel.Size = new System.Drawing.Size(52, 13);
            cli_FoneLabel.TabIndex = 40;
            cli_FoneLabel.Text = "Telefone:";
            // 
            // cli_EmailLabel
            // 
            cli_EmailLabel.BackColor = System.Drawing.Color.White;
            cli_EmailLabel.Location = new System.Drawing.Point(126, 356);
            cli_EmailLabel.Name = "cli_EmailLabel";
            cli_EmailLabel.Size = new System.Drawing.Size(35, 13);
            cli_EmailLabel.TabIndex = 41;
            cli_EmailLabel.Text = "Email:";
            // 
            // cli_ApelidoLabel
            // 
            cli_ApelidoLabel.BackColor = System.Drawing.Color.White;
            cli_ApelidoLabel.Location = new System.Drawing.Point(116, 129);
            cli_ApelidoLabel.Name = "cli_ApelidoLabel";
            cli_ApelidoLabel.Size = new System.Drawing.Size(45, 13);
            cli_ApelidoLabel.TabIndex = 52;
            cli_ApelidoLabel.Text = "Apelido:";
            // 
            // cli_RGLabel
            // 
            cli_RGLabel.BackColor = System.Drawing.Color.White;
            cli_RGLabel.Location = new System.Drawing.Point(342, 157);
            cli_RGLabel.Name = "cli_RGLabel";
            cli_RGLabel.Size = new System.Drawing.Size(26, 13);
            cli_RGLabel.TabIndex = 53;
            cli_RGLabel.Text = "RG:";
            // 
            // clienteBindingNavigator
            // 
            this.clienteBindingNavigator.AccessibleName = "c";
            this.clienteBindingNavigator.AddNewItem = null;
            this.clienteBindingNavigator.BackColor = System.Drawing.Color.White;
            this.clienteBindingNavigator.BindingSource = this.clienteBindingSource;
            this.clienteBindingNavigator.CanOverflow = false;
            this.clienteBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.clienteBindingNavigator.CountItemFormat = "de {0}";
            this.clienteBindingNavigator.DeleteItem = null;
            this.clienteBindingNavigator.Dock = System.Windows.Forms.DockStyle.None;
            this.clienteBindingNavigator.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.clienteBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem});
            this.clienteBindingNavigator.Location = new System.Drawing.Point(168, 372);
            this.clienteBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.clienteBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.clienteBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.clienteBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.clienteBindingNavigator.Name = "clienteBindingNavigator";
            this.clienteBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.clienteBindingNavigator.Size = new System.Drawing.Size(196, 25);
            this.clienteBindingNavigator.TabIndex = 12;
            this.clienteBindingNavigator.TabStop = true;
            this.clienteBindingNavigator.Text = "bindingNavigator1";
            // 
            // clienteBindingSource
            // 
            this.clienteBindingSource.DataMember = "Cliente";
            this.clienteBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All1;
            // 
            // dataSet_Dados_Do_Banco_All1
            // 
            this.dataSet_Dados_Do_Banco_All1.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            this.bindingNavigatorPositionItem.BackColor = System.Drawing.Color.White;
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
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            this.bindingNavigatorMoveNextItem.ToolTipText = "Próximo";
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
            // cli_NomeTextBox
            // 
            this.cli_NomeTextBox.AccessibleName = "1";
            this.cli_NomeTextBox.BackColor = System.Drawing.Color.White;
            this.cli_NomeTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_NomeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.cli_NomeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Nome", true));
            this.cli_NomeTextBox.Location = new System.Drawing.Point(164, 103);
            this.cli_NomeTextBox.MaxLength = 80;
            this.cli_NomeTextBox.Name = "cli_NomeTextBox";
            this.cli_NomeTextBox.Size = new System.Drawing.Size(262, 13);
            this.cli_NomeTextBox.TabIndex = 0;
            this.ttpDicas.SetToolTip(this.cli_NomeTextBox, "Nome cliente");
            // 
            // cli_LogradouroTextBox
            // 
            this.cli_LogradouroTextBox.AccessibleName = "1";
            this.cli_LogradouroTextBox.BackColor = System.Drawing.Color.White;
            this.cli_LogradouroTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_LogradouroTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.cli_LogradouroTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Logradouro", true));
            this.cli_LogradouroTextBox.Location = new System.Drawing.Point(164, 215);
            this.cli_LogradouroTextBox.MaxLength = 80;
            this.cli_LogradouroTextBox.Name = "cli_LogradouroTextBox";
            this.cli_LogradouroTextBox.Size = new System.Drawing.Size(279, 13);
            this.cli_LogradouroTextBox.TabIndex = 6;
            this.ttpDicas.SetToolTip(this.cli_LogradouroTextBox, "Endereço, não esqueça de por o numero da casa");
            // 
            // cli_BairroTextBox
            // 
            this.cli_BairroTextBox.AccessibleName = "1";
            this.cli_BairroTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cli_BairroTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.cli_BairroTextBox.BackColor = System.Drawing.Color.White;
            this.cli_BairroTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_BairroTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.cli_BairroTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Bairro", true));
            this.cli_BairroTextBox.Location = new System.Drawing.Point(164, 241);
            this.cli_BairroTextBox.MaxLength = 30;
            this.cli_BairroTextBox.Name = "cli_BairroTextBox";
            this.cli_BairroTextBox.Size = new System.Drawing.Size(147, 13);
            this.cli_BairroTextBox.TabIndex = 7;
            this.ttpDicas.SetToolTip(this.cli_BairroTextBox, "Bairro do cliente");
            // 
            // cli_CidadeTextBox
            // 
            this.cli_CidadeTextBox.AccessibleName = "1";
            this.cli_CidadeTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cli_CidadeTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.cli_CidadeTextBox.BackColor = System.Drawing.Color.White;
            this.cli_CidadeTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_CidadeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.cli_CidadeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Cidade", true));
            this.cli_CidadeTextBox.Location = new System.Drawing.Point(164, 269);
            this.cli_CidadeTextBox.MaxLength = 40;
            this.cli_CidadeTextBox.Name = "cli_CidadeTextBox";
            this.cli_CidadeTextBox.Size = new System.Drawing.Size(147, 13);
            this.cli_CidadeTextBox.TabIndex = 8;
            this.ttpDicas.SetToolTip(this.cli_CidadeTextBox, "Cidade do cliente");
            // 
            // cli_DtNascimentoDateTimePicker
            // 
            this.cli_DtNascimentoDateTimePicker.AccessibleName = "1";
            this.cli_DtNascimentoDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_DtNascimento", true));
            this.cli_DtNascimentoDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.cli_DtNascimentoDateTimePicker.Location = new System.Drawing.Point(164, 181);
            this.cli_DtNascimentoDateTimePicker.Name = "cli_DtNascimentoDateTimePicker";
            this.cli_DtNascimentoDateTimePicker.Size = new System.Drawing.Size(83, 20);
            this.cli_DtNascimentoDateTimePicker.TabIndex = 5;
            this.ttpDicas.SetToolTip(this.cli_DtNascimentoDateTimePicker, "Data de Nascimento do Cliente");
            this.cli_DtNascimentoDateTimePicker.Value = new System.DateTime(1990, 2, 14, 0, 0, 0, 0);
            // 
            // cli_CPFMaskedTextBox
            // 
            this.cli_CPFMaskedTextBox.AccessibleName = "1";
            this.cli_CPFMaskedTextBox.BackColor = System.Drawing.Color.White;
            this.cli_CPFMaskedTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_CPFMaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_CPF", true));
            this.cli_CPFMaskedTextBox.Location = new System.Drawing.Point(164, 157);
            this.cli_CPFMaskedTextBox.Mask = "000.000.000-00";
            this.cli_CPFMaskedTextBox.Name = "cli_CPFMaskedTextBox";
            this.cli_CPFMaskedTextBox.PromptChar = '0';
            this.cli_CPFMaskedTextBox.Size = new System.Drawing.Size(83, 13);
            this.cli_CPFMaskedTextBox.TabIndex = 2;
            this.cli_CPFMaskedTextBox.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludePromptAndLiterals;
            this.ttpDicas.SetToolTip(this.cli_CPFMaskedTextBox, "CPF pode ser nulo");
            this.cli_CPFMaskedTextBox.TextChanged += new System.EventHandler(this.cli_CPFMaskedTextBox_TextChanged);
            // 
            // cli_IdLabel1
            // 
            this.cli_IdLabel1.BackColor = System.Drawing.Color.White;
            this.cli_IdLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Id", true));
            this.cli_IdLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cli_IdLabel1.ForeColor = System.Drawing.Color.Red;
            this.cli_IdLabel1.Location = new System.Drawing.Point(48, 71);
            this.cli_IdLabel1.Name = "cli_IdLabel1";
            this.cli_IdLabel1.Size = new System.Drawing.Size(40, 16);
            this.cli_IdLabel1.TabIndex = 35;
            this.cli_IdLabel1.Text = "0000";
            this.cli_IdLabel1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.cli_IdLabel1.TextChanged += new System.EventHandler(this.cli_IdLabel1_TextChanged);
            // 
            // btnAddDep
            // 
            this.btnAddDep.AccessibleName = "1";
            this.btnAddDep.Location = new System.Drawing.Point(156, 493);
            this.btnAddDep.Name = "btnAddDep";
            this.btnAddDep.Size = new System.Drawing.Size(130, 23);
            this.btnAddDep.TabIndex = 15;
            this.btnAddDep.Text = "Adicionar Dependentes";
            this.ttpDicas.SetToolTip(this.btnAddDep, "Adicionar dependentes");
            this.btnAddDep.UseVisualStyleBackColor = true;
            this.btnAddDep.Click += new System.EventHandler(this.button1_Click);
            // 
            // cli_Fone2MaskedTextBox
            // 
            this.cli_Fone2MaskedTextBox.AccessibleName = "1";
            this.cli_Fone2MaskedTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_Fone2MaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Fone2", true));
            this.cli_Fone2MaskedTextBox.Location = new System.Drawing.Point(164, 328);
            this.cli_Fone2MaskedTextBox.Mask = "(99) 0000-0000";
            this.cli_Fone2MaskedTextBox.Name = "cli_Fone2MaskedTextBox";
            this.cli_Fone2MaskedTextBox.Size = new System.Drawing.Size(83, 13);
            this.cli_Fone2MaskedTextBox.TabIndex = 10;
            this.ttpDicas.SetToolTip(this.cli_Fone2MaskedTextBox, "Celular do cliente");
            // 
            // cli_FoneMaskedTextBox
            // 
            this.cli_FoneMaskedTextBox.AccessibleName = "1";
            this.cli_FoneMaskedTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_FoneMaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Fone", true));
            this.cli_FoneMaskedTextBox.Location = new System.Drawing.Point(164, 301);
            this.cli_FoneMaskedTextBox.Mask = "(99) 0000-0000";
            this.cli_FoneMaskedTextBox.Name = "cli_FoneMaskedTextBox";
            this.cli_FoneMaskedTextBox.Size = new System.Drawing.Size(77, 13);
            this.cli_FoneMaskedTextBox.TabIndex = 9;
            this.ttpDicas.SetToolTip(this.cli_FoneMaskedTextBox, "Telefone do cliente");
            // 
            // btnSalvar
            // 
            this.btnSalvar.AccessibleName = "1";
            this.btnSalvar.BackColor = System.Drawing.Color.White;
            this.btnSalvar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSalvar.BackgroundImage")));
            this.btnSalvar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvar.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Location = new System.Drawing.Point(236, 400);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(50, 50);
            this.btnSalvar.TabIndex = 12;
            this.ttpDicas.SetToolTip(this.btnSalvar, "Salvar");
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            this.btnSalvar.MouseEnter += new System.EventHandler(this.btnSalvar_MouseEnter);
            this.btnSalvar.MouseLeave += new System.EventHandler(this.btnSalvar_MouseLeave);
            // 
            // btnDel
            // 
            this.btnDel.AccessibleName = "2";
            this.btnDel.BackColor = System.Drawing.Color.White;
            this.btnDel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDel.BackgroundImage")));
            this.btnDel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDel.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.BorderSize = 0;
            this.btnDel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Location = new System.Drawing.Point(292, 405);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 45);
            this.btnDel.TabIndex = 13;
            this.ttpDicas.SetToolTip(this.btnDel, "Excluir Cliente Atual");
            this.btnDel.UseVisualStyleBackColor = false;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            this.btnDel.MouseEnter += new System.EventHandler(this.btnDel_MouseEnter);
            this.btnDel.MouseLeave += new System.EventHandler(this.btnDel_MouseLeave);
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleName = "1";
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAdd.BackgroundImage")));
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(185, 405);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 11;
            this.ttpDicas.SetToolTip(this.btnAdd, "Adicionar Novo Cliente");
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // cli_EmailTextBox
            // 
            this.cli_EmailTextBox.AccessibleName = "1";
            this.cli_EmailTextBox.BackColor = System.Drawing.Color.White;
            this.cli_EmailTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_EmailTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.cli_EmailTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Email", true));
            this.cli_EmailTextBox.Location = new System.Drawing.Point(164, 356);
            this.cli_EmailTextBox.MaxLength = 80;
            this.cli_EmailTextBox.Name = "cli_EmailTextBox";
            this.cli_EmailTextBox.Size = new System.Drawing.Size(262, 13);
            this.cli_EmailTextBox.TabIndex = 11;
            this.ttpDicas.SetToolTip(this.cli_EmailTextBox, "Email do cliente");
            // 
            // dependenteBindingSource
            // 
            this.dependenteBindingSource.DataMember = "Dependente";
            // 
            // depcli_dataGridView
            // 
            this.depcli_dataGridView.AccessibleName = "0";
            this.depcli_dataGridView.AllowUserToAddRows = false;
            this.depcli_dataGridView.AllowUserToDeleteRows = false;
            this.depcli_dataGridView.AllowUserToOrderColumns = true;
            this.depcli_dataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.depcli_dataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.depcli_dataGridView.AutoGenerateColumns = false;
            this.depcli_dataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            this.depcli_dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.depcli_dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.depcli_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.depcli_dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cli_Id,
            this.dep_DtNascimento,
            this.depId,
            this.dep_Nome,
            this.dep_Rg,
            this.dep_Cpf,
            this.dep_DtCadastro});
            this.depcli_dataGridView.ContextMenuStrip = this.cmsColunasDepenente;
            this.depcli_dataGridView.DataSource = this.depCliBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.depcli_dataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            this.depcli_dataGridView.GridColor = System.Drawing.SystemColors.Control;
            this.depcli_dataGridView.Location = new System.Drawing.Point(11, 12);
            this.depcli_dataGridView.Name = "depcli_dataGridView";
            this.depcli_dataGridView.ReadOnly = true;
            this.depcli_dataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.depcli_dataGridView.RowHeadersVisible = false;
            this.depcli_dataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.depcli_dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.depcli_dataGridView.Size = new System.Drawing.Size(480, 110);
            this.depcli_dataGridView.TabIndex = 17;
            this.ttpDicas.SetToolTip(this.depcli_dataGridView, "Lista de dependentes cadastrados");
            this.depcli_dataGridView.ColumnDisplayIndexChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.depcli_dataGridView_ColumnDisplayIndexChanged);
            // 
            // cli_Id
            // 
            this.cli_Id.ContextMenuStrip = this.cmsColunasCell;
            this.cli_Id.DataPropertyName = "cli_Id";
            this.cli_Id.HeaderText = "ID Cliente";
            this.cli_Id.Name = "cli_Id";
            this.cli_Id.ReadOnly = true;
            this.cli_Id.Visible = false;
            // 
            // cmsColunasCell
            // 
            this.cmsColunasCell.AccessibleName = "0";
            this.cmsColunasCell.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adicionarDependenteToolStripMenuItem,
            this.excluirDependenteToolStripMenuItem,
            this.verDadosToolStripMenuItem});
            this.cmsColunasCell.Name = "cmsColunasCell";
            this.cmsColunasCell.Size = new System.Drawing.Size(128, 70);
            // 
            // adicionarDependenteToolStripMenuItem
            // 
            this.adicionarDependenteToolStripMenuItem.AccessibleName = "1";
            this.adicionarDependenteToolStripMenuItem.Name = "adicionarDependenteToolStripMenuItem";
            this.adicionarDependenteToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.adicionarDependenteToolStripMenuItem.Text = "Adicionar";
            this.adicionarDependenteToolStripMenuItem.Click += new System.EventHandler(this.button1_Click);
            // 
            // excluirDependenteToolStripMenuItem
            // 
            this.excluirDependenteToolStripMenuItem.AccessibleName = "2";
            this.excluirDependenteToolStripMenuItem.Name = "excluirDependenteToolStripMenuItem";
            this.excluirDependenteToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.excluirDependenteToolStripMenuItem.Text = "Excluir";
            this.excluirDependenteToolStripMenuItem.Click += new System.EventHandler(this.btnDelDep_Click);
            // 
            // verDadosToolStripMenuItem
            // 
            this.verDadosToolStripMenuItem.AccessibleName = "0";
            this.verDadosToolStripMenuItem.Name = "verDadosToolStripMenuItem";
            this.verDadosToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.verDadosToolStripMenuItem.Text = "Ver Dados";
            this.verDadosToolStripMenuItem.Click += new System.EventHandler(this.verDadosToolStripMenuItem_Click);
            // 
            // dep_DtNascimento
            // 
            this.dep_DtNascimento.ContextMenuStrip = this.cmsColunasCell;
            this.dep_DtNascimento.DataPropertyName = "dep_DtNascimento";
            this.dep_DtNascimento.HeaderText = "Dt Nascimento";
            this.dep_DtNascimento.Name = "dep_DtNascimento";
            this.dep_DtNascimento.ReadOnly = true;
            // 
            // depId
            // 
            this.depId.ContextMenuStrip = this.cmsColunasCell;
            this.depId.DataPropertyName = "dep_Id";
            this.depId.HeaderText = "ID Dependente";
            this.depId.Name = "depId";
            this.depId.ReadOnly = true;
            this.depId.Visible = false;
            // 
            // dep_Nome
            // 
            this.dep_Nome.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Nome.DataPropertyName = "dep_Nome";
            this.dep_Nome.HeaderText = "Nome";
            this.dep_Nome.Name = "dep_Nome";
            this.dep_Nome.ReadOnly = true;
            this.dep_Nome.Width = 200;
            // 
            // dep_Rg
            // 
            this.dep_Rg.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Rg.DataPropertyName = "dep_Rg";
            this.dep_Rg.HeaderText = "RG";
            this.dep_Rg.Name = "dep_Rg";
            this.dep_Rg.ReadOnly = true;
            this.dep_Rg.Width = 90;
            // 
            // dep_Cpf
            // 
            this.dep_Cpf.ContextMenuStrip = this.cmsColunasCell;
            this.dep_Cpf.DataPropertyName = "dep_Cpf";
            this.dep_Cpf.HeaderText = "CPF";
            this.dep_Cpf.Name = "dep_Cpf";
            this.dep_Cpf.ReadOnly = true;
            this.dep_Cpf.Width = 90;
            // 
            // dep_DtCadastro
            // 
            this.dep_DtCadastro.ContextMenuStrip = this.cmsColunasCell;
            this.dep_DtCadastro.DataPropertyName = "dep_DtCadastro";
            this.dep_DtCadastro.HeaderText = "Dt Cadastro";
            this.dep_DtCadastro.Name = "dep_DtCadastro";
            this.dep_DtCadastro.ReadOnly = true;
            this.dep_DtCadastro.Width = 90;
            // 
            // cmsColunasDepenente
            // 
            this.cmsColunasDepenente.AccessibleName = "0";
            this.cmsColunasDepenente.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmDepRg,
            this.tsmDepNome,
            this.tsmDepDtCadastro,
            this.tsmDepCpf,
            this.tsmdataNascimento});
            this.cmsColunasDepenente.Name = "cmsColunasDepenente";
            this.cmsColunasDepenente.Size = new System.Drawing.Size(154, 114);
            // 
            // tsmDepRg
            // 
            this.tsmDepRg.AccessibleName = "0";
            this.tsmDepRg.Checked = true;
            this.tsmDepRg.CheckOnClick = true;
            this.tsmDepRg.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepRg.Name = "tsmDepRg";
            this.tsmDepRg.Size = new System.Drawing.Size(153, 22);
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
            this.tsmDepNome.Size = new System.Drawing.Size(153, 22);
            this.tsmDepNome.Text = "Nome";
            // 
            // tsmDepDtCadastro
            // 
            this.tsmDepDtCadastro.AccessibleName = "0";
            this.tsmDepDtCadastro.Checked = true;
            this.tsmDepDtCadastro.CheckOnClick = true;
            this.tsmDepDtCadastro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepDtCadastro.Name = "tsmDepDtCadastro";
            this.tsmDepDtCadastro.Size = new System.Drawing.Size(153, 22);
            this.tsmDepDtCadastro.Text = "Dt Cadastro";
            this.tsmDepDtCadastro.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // tsmDepCpf
            // 
            this.tsmDepCpf.AccessibleName = "0";
            this.tsmDepCpf.Checked = true;
            this.tsmDepCpf.CheckOnClick = true;
            this.tsmDepCpf.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmDepCpf.Name = "tsmDepCpf";
            this.tsmDepCpf.Size = new System.Drawing.Size(153, 22);
            this.tsmDepCpf.Text = "Cpf";
            this.tsmDepCpf.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // tsmdataNascimento
            // 
            this.tsmdataNascimento.AccessibleName = "0";
            this.tsmdataNascimento.Checked = true;
            this.tsmdataNascimento.CheckOnClick = true;
            this.tsmdataNascimento.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmdataNascimento.Name = "tsmdataNascimento";
            this.tsmdataNascimento.Size = new System.Drawing.Size(153, 22);
            this.tsmdataNascimento.Text = "Dt Nascimento";
            this.tsmdataNascimento.CheckedChanged += new System.EventHandler(this.tsmDepId_CheckedChanged);
            // 
            // depCliBindingSource
            // 
            this.depCliBindingSource.DataMember = "DepCli";
            this.depCliBindingSource.DataSource = this.dataSet_Dados_Do_Banco_All1;
            // 
            // chbMostraDependentes
            // 
            this.chbMostraDependentes.AccessibleName = "1";
            this.chbMostraDependentes.AutoSize = true;
            this.chbMostraDependentes.Location = new System.Drawing.Point(24, 496);
            this.chbMostraDependentes.Name = "chbMostraDependentes";
            this.chbMostraDependentes.Size = new System.Drawing.Size(128, 17);
            this.chbMostraDependentes.TabIndex = 14;
            this.chbMostraDependentes.Text = "Mostrar Dependentes";
            this.ttpDicas.SetToolTip(this.chbMostraDependentes, "Mostrar os dependentes do cliente");
            this.chbMostraDependentes.UseVisualStyleBackColor = true;
            this.chbMostraDependentes.CheckedChanged += new System.EventHandler(this.chbMostraDependentes_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.AccessibleName = "c";
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.depcli_dataGridView);
            this.panel1.Location = new System.Drawing.Point(0, 521);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(504, 127);
            this.panel1.TabIndex = 48;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.White;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(96, 23);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(131, 24);
            this.lblStatus.TabIndex = 49;
            this.lblStatus.Text = "Consultando...";
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.AccessibleName = "0";
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(524, 471);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 50;
            this.pictureBox1.TabStop = false;
            // 
            // cli_FotoPictureBox
            // 
            this.cli_FotoPictureBox.AccessibleName = "1";
            this.cli_FotoPictureBox.BackColor = System.Drawing.Color.White;
            this.cli_FotoPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cli_FotoPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.clienteBindingSource, "cli_Foto", true));
            this.cli_FotoPictureBox.Location = new System.Drawing.Point(343, 238);
            this.cli_FotoPictureBox.Name = "cli_FotoPictureBox";
            this.cli_FotoPictureBox.Size = new System.Drawing.Size(83, 98);
            this.cli_FotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.cli_FotoPictureBox.TabIndex = 51;
            this.cli_FotoPictureBox.TabStop = false;
            this.ttpDicas.SetToolTip(this.cli_FotoPictureBox, "Foto do Cliente");
            this.cli_FotoPictureBox.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // cli_ApelidoTextBox
            // 
            this.cli_ApelidoTextBox.AccessibleName = "1";
            this.cli_ApelidoTextBox.BackColor = System.Drawing.Color.White;
            this.cli_ApelidoTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_ApelidoTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.cli_ApelidoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_Apelido", true));
            this.cli_ApelidoTextBox.Location = new System.Drawing.Point(164, 129);
            this.cli_ApelidoTextBox.MaxLength = 80;
            this.cli_ApelidoTextBox.Name = "cli_ApelidoTextBox";
            this.cli_ApelidoTextBox.Size = new System.Drawing.Size(262, 13);
            this.cli_ApelidoTextBox.TabIndex = 1;
            this.ttpDicas.SetToolTip(this.cli_ApelidoTextBox, "Apelido cliente");
            // 
            // btnDelDep
            // 
            this.btnDelDep.AccessibleName = "1";
            this.btnDelDep.Location = new System.Drawing.Point(292, 493);
            this.btnDelDep.Name = "btnDelDep";
            this.btnDelDep.Size = new System.Drawing.Size(130, 23);
            this.btnDelDep.TabIndex = 16;
            this.btnDelDep.Text = "Excluir Dependentes";
            this.ttpDicas.SetToolTip(this.btnDelDep, "Excluir dependente atual");
            this.btnDelDep.UseVisualStyleBackColor = true;
            this.btnDelDep.Click += new System.EventHandler(this.btnDelDep_Click);
            // 
            // cli_RGMaskedTextBox
            // 
            this.cli_RGMaskedTextBox.AccessibleName = "1";
            this.cli_RGMaskedTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cli_RGMaskedTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.clienteBindingSource, "cli_RG", true));
            this.cli_RGMaskedTextBox.Location = new System.Drawing.Point(374, 157);
            this.cli_RGMaskedTextBox.Mask = "00.000.000-A";
            this.cli_RGMaskedTextBox.Name = "cli_RGMaskedTextBox";
            this.cli_RGMaskedTextBox.PromptChar = '0';
            this.cli_RGMaskedTextBox.Size = new System.Drawing.Size(69, 13);
            this.cli_RGMaskedTextBox.TabIndex = 4;
            this.cli_RGMaskedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.cli_RGMaskedTextBox.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludePromptAndLiterals;
            this.ttpDicas.SetToolTip(this.cli_RGMaskedTextBox, "RG pode ser nulo");
            // 
            // clienteTableAdapter1
            // 
            this.clienteTableAdapter1.ClearBeforeFill = true;
            // 
            // depCliTableAdapter1
            // 
            this.depCliTableAdapter1.ClearBeforeFill = true;
            // 
            // tableAdapterManager1
            // 
            this.tableAdapterManager1.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager1.CategoriaTableAdapter = null;
            this.tableAdapterManager1.ClienteTableAdapter = this.clienteTableAdapter1;
            this.tableAdapterManager1.DependenteTableAdapter = null;
            this.tableAdapterManager1.GeneroTableAdapter = null;
            this.tableAdapterManager1.LocacaoTableAdapter = null;
            this.tableAdapterManager1.UpdateOrder = XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager1.UsuarioTableAdapter = null;
            // 
            // listaEsperaTableAdapter1
            // 
            this.listaEsperaTableAdapter1.ClearBeforeFill = true;
            // 
            // locacaoTableAdapter1
            // 
            this.locacaoTableAdapter1.ClearBeforeFill = true;
            // 
            // pcbCpf
            // 
            this.pcbCpf.BackColor = System.Drawing.Color.Transparent;
            this.pcbCpf.Image = ((System.Drawing.Image)(resources.GetObject("pcbCpf.Image")));
            this.pcbCpf.Location = new System.Drawing.Point(246, 149);
            this.pcbCpf.Name = "pcbCpf";
            this.pcbCpf.Size = new System.Drawing.Size(22, 21);
            this.pcbCpf.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbCpf.TabIndex = 54;
            this.pcbCpf.TabStop = false;
            // 
            // frmCadCliente
            // 
            this.AccessibleName = "1";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(524, 668);
            this.Controls.Add(this.pcbCpf);
            this.Controls.Add(this.cli_ApelidoTextBox);
            this.Controls.Add(cli_RGLabel);
            this.Controls.Add(this.cli_RGMaskedTextBox);
            this.Controls.Add(cli_ApelidoLabel);
            this.Controls.Add(this.btnDelDep);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cli_NomeTextBox);
            this.Controls.Add(this.cli_FotoPictureBox);
            this.Controls.Add(this.chbMostraDependentes);
            this.Controls.Add(this.cli_EmailTextBox);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(cli_EmailLabel);
            this.Controls.Add(cli_FoneLabel);
            this.Controls.Add(this.cli_FoneMaskedTextBox);
            this.Controls.Add(cli_Fone2Label);
            this.Controls.Add(this.cli_Fone2MaskedTextBox);
            this.Controls.Add(this.btnAddDep);
            this.Controls.Add(cli_CPFLabel);
            this.Controls.Add(this.cli_CPFMaskedTextBox);
            this.Controls.Add(cli_NomeLabel);
            this.Controls.Add(this.cli_LogradouroTextBox);
            this.Controls.Add(cli_BairroLabel);
            this.Controls.Add(this.cli_BairroTextBox);
            this.Controls.Add(cli_LogradouroLabel);
            this.Controls.Add(this.cli_IdLabel1);
            this.Controls.Add(cli_CidadeLabel);
            this.Controls.Add(this.cli_CidadeTextBox);
            this.Controls.Add(this.clienteBindingNavigator);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cli_DtNascimentoDateTimePicker);
            this.Controls.Add(cli_DtNascimentoLabel);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmCadCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Clientes";
            this.Load += new System.EventHandler(this.frmCadCliente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingNavigator)).EndInit();
            this.clienteBindingNavigator.ResumeLayout(false);
            this.clienteBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clienteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dependenteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depcli_dataGridView)).EndInit();
            this.cmsColunasCell.ResumeLayout(false);
            this.cmsColunasDepenente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.depCliBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cli_FotoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbCpf)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Id;
        public System.Windows.Forms.Button btnDel;
        public System.Windows.Forms.BindingNavigator clienteBindingNavigator;
        public System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        public System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        public System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        public System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        public System.Windows.Forms.TextBox cli_NomeTextBox;
        public System.Windows.Forms.TextBox cli_LogradouroTextBox;
        public System.Windows.Forms.TextBox cli_BairroTextBox;
        public System.Windows.Forms.TextBox cli_CidadeTextBox;
        public System.Windows.Forms.DateTimePicker cli_DtNascimentoDateTimePicker;
        public System.Windows.Forms.MaskedTextBox cli_CPFMaskedTextBox;
        public System.Windows.Forms.Label cli_IdLabel1;
        public System.Windows.Forms.Button btnAddDep;
        public System.Windows.Forms.BindingSource dependenteBindingSource;
        public System.Windows.Forms.MaskedTextBox cli_Fone2MaskedTextBox;
        public System.Windows.Forms.MaskedTextBox cli_FoneMaskedTextBox;
        public System.Windows.Forms.Button btnSalvar;
        public System.Windows.Forms.Button btnAdd;
        public System.Windows.Forms.TextBox cli_EmailTextBox;
        public System.Windows.Forms.DataGridView depcli_dataGridView;
        public System.Windows.Forms.CheckBox chbMostraDependentes;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ContextMenuStrip cmsColunasDepenente;
        public System.Windows.Forms.ToolStripMenuItem tsmDepRg;
        public System.Windows.Forms.ToolStripMenuItem tsmDepNome;
        public System.Windows.Forms.ToolStripMenuItem tsmDepCpf;
        public System.Windows.Forms.ToolStripMenuItem tsmDepDtCadastro;
        public System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.PictureBox cli_FotoPictureBox;
        public System.Windows.Forms.ToolTip ttpDicas;
        public System.Windows.Forms.Button btnDelDep;
        public System.Windows.Forms.MaskedTextBox cli_RGMaskedTextBox;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All1;
        public System.Windows.Forms.BindingSource clienteBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter clienteTableAdapter1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DepCliTableAdapter depCliTableAdapter1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.TableAdapterManager tableAdapterManager1;
        public System.Windows.Forms.BindingSource depCliBindingSource;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ListaEsperaTableAdapter listaEsperaTableAdapter1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter1;
        public System.Windows.Forms.ToolStripMenuItem tsmdataNascimento;
        public System.Windows.Forms.TextBox cli_ApelidoTextBox;
        private System.Windows.Forms.ContextMenuStrip cmsColunasCell;
        private System.Windows.Forms.ToolStripMenuItem adicionarDependenteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excluirDependenteToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn cli_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_DtNascimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn depId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Rg;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_Cpf;
        private System.Windows.Forms.DataGridViewTextBoxColumn dep_DtCadastro;
        private System.Windows.Forms.ToolStripMenuItem verDadosToolStripMenuItem;
        private System.Windows.Forms.PictureBox pcbCpf;
    }
}