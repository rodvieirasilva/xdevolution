namespace XDEvolution.Relatorios
{
    partial class frmTopClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTopClientes));
            this.crvTopClientes = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.crTopClientes1 = new XDEvolution.Relatorios.crTopClientes();
            this.dataSet_Dados_Do_Banco_All1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.clienteTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).BeginInit();
            this.SuspendLayout();
            // 
            // crvTopClientes
            // 
            this.crvTopClientes.ActiveViewIndex = 0;
            this.crvTopClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvTopClientes.Cursor = System.Windows.Forms.Cursors.Default;
            this.crvTopClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvTopClientes.Location = new System.Drawing.Point(0, 0);
            this.crvTopClientes.Name = "crvTopClientes";
            this.crvTopClientes.ReportSource = this.crTopClientes1;
            this.crvTopClientes.Size = new System.Drawing.Size(588, 493);
            this.crvTopClientes.TabIndex = 0;
            // 
            // dataSet_Dados_Do_Banco_All1
            // 
            this.dataSet_Dados_Do_Banco_All1.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // clienteTableAdapter1
            // 
            this.clienteTableAdapter1.ClearBeforeFill = true;
            // 
            // frmTopClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 493);
            this.Controls.Add(this.crvTopClientes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmTopClientes";
            this.ShowIcon = false;
            this.Text = "Top Clientes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTopClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crvTopClientes;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ClienteTableAdapter clienteTableAdapter1;
        public crTopClientes crTopClientes1;
    }
}