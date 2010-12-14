namespace XDEvolution.Relatorios
{
    partial class frmTopFilmes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTopFilmes));
            this.crvVisualizador = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.crTopAlugados1 = new XDEvolution.Relatorios.crTopAlugados();
            this.dataSet_Dados_Do_Banco_All1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_All();
            this.dvdTableAdapter1 = new XDEvolution.Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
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
            this.crvVisualizador.ReportSource = this.crTopAlugados1;
            this.crvVisualizador.Size = new System.Drawing.Size(689, 498);
            this.crvVisualizador.TabIndex = 0;
            // 
            // dataSet_Dados_Do_Banco_All1
            // 
            this.dataSet_Dados_Do_Banco_All1.DataSetName = "DataSet_Dados_Do_Banco_All";
            this.dataSet_Dados_Do_Banco_All1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dvdTableAdapter1
            // 
            this.dvdTableAdapter1.ClearBeforeFill = true;
            // 
            // frmTopFilmes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(689, 498);
            this.Controls.Add(this.crvVisualizador);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmTopFilmes";
            this.ShowIcon = false;
            this.Text = "Top Filmes";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmRelatorio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet_Dados_Do_Banco_All1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public CrystalDecisions.Windows.Forms.CrystalReportViewer crvVisualizador;
        public crTopAlugados crTopAlugados1;
        public Dados.DataSet_Dados_Do_Banco_All dataSet_Dados_Do_Banco_All1;
        public Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dvdTableAdapter1;



    }
}