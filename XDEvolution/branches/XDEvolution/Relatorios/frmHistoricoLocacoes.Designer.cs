namespace XDEvolution.Relatorios
{
    partial class frmHistoricoLocacoes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHistoricoLocacoes));
            this.crvVisualizador = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.crLocacoes = new XDEvolution.Relatorios.crLocacoes();
            this.dataSet_Dados_Do_Banco_All1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.locacaoTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter();
            this.itemLocacaoTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).BeginInit();
            this.SuspendLayout();
            // 
            // crvVisualizador
            // 
            this.crvVisualizador.ActiveViewIndex = 0;
            this.crvVisualizador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvVisualizador.Cursor = System.Windows.Forms.Cursors.Default;
            this.crvVisualizador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvVisualizador.Location = new System.Drawing.Point(0, 0);
            this.crvVisualizador.Name = "crvVisualizador";
            this.crvVisualizador.ReportSource = this.crLocacoes;
            this.crvVisualizador.Size = new System.Drawing.Size(724, 441);
            this.crvVisualizador.TabIndex = 0;
            // 
            // dataSet_Dados_Do_Banco_All1
            // 
            this.dataSet_Dados_Do_Banco_All1.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // locacaoTableAdapter1
            // 
            this.locacaoTableAdapter1.ClearBeforeFill = true;
            // 
            // itemLocacaoTableAdapter1
            // 
            this.itemLocacaoTableAdapter1.ClearBeforeFill = true;
            // 
            // frmHistoricoLocacoes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 441);
            this.Controls.Add(this.crvVisualizador);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmHistoricoLocacoes";
            this.ShowIcon = false;
            this.Text = "Histórico de Locações";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmHistoricoLocacoes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public crLocacoes crLocacoes;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.LocacaoTableAdapter locacaoTableAdapter1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.ItemLocacaoTableAdapter itemLocacaoTableAdapter1;
        public CrystalDecisions.Windows.Forms.CrystalReportViewer crvVisualizador;
    }
}