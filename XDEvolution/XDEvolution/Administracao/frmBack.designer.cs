namespace XDEvolution.Administracao
{
    partial class frmBack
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBack));
            this.btnSqlComand = new System.Windows.Forms.Button();
            this.btnDMO = new System.Windows.Forms.Button();
            this.ofdProcuraXdb = new System.Windows.Forms.OpenFileDialog();
            this.sfdBack = new System.Windows.Forms.SaveFileDialog();
            this.bgwBackup = new System.ComponentModel.BackgroundWorker();
            this.bgwRestaurar = new System.ComponentModel.BackgroundWorker();
            this.pgbStatus = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblAR = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSqlComand
            // 
            this.btnSqlComand.Location = new System.Drawing.Point(70, 70);
            this.btnSqlComand.Name = "btnSqlComand";
            this.btnSqlComand.Size = new System.Drawing.Size(169, 23);
            this.btnSqlComand.TabIndex = 4;
            this.btnSqlComand.Text = "Gerar Backup";
            this.btnSqlComand.UseVisualStyleBackColor = true;
            this.btnSqlComand.Click += new System.EventHandler(this.btnSqlComand_Click);
            // 
            // btnDMO
            // 
            this.btnDMO.Location = new System.Drawing.Point(70, 112);
            this.btnDMO.Name = "btnDMO";
            this.btnDMO.Size = new System.Drawing.Size(169, 23);
            this.btnDMO.TabIndex = 5;
            this.btnDMO.Text = "Restaurar";
            this.btnDMO.UseVisualStyleBackColor = true;
            this.btnDMO.Click += new System.EventHandler(this.btnDMO_Click);
            // 
            // ofdProcuraXdb
            // 
            this.ofdProcuraXdb.Filter = "Arquivo de dados XDEvolution|*.xdb";
            this.ofdProcuraXdb.InitialDirectory = "Backup";
            // 
            // sfdBack
            // 
            this.sfdBack.Filter = "Arquivo de dados XDEvolution|*.xdb";
            // 
            // bgwBackup
            // 
            this.bgwBackup.WorkerReportsProgress = true;
            this.bgwBackup.WorkerSupportsCancellation = true;
            this.bgwBackup.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwBackup_DoWork);
            this.bgwBackup.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgwBackup_ProgressChanged);
            this.bgwBackup.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgwBackup_RunWorkerCompleted);
            // 
            // bgwRestaurar
            // 
            this.bgwRestaurar.WorkerReportsProgress = true;
            this.bgwRestaurar.WorkerSupportsCancellation = true;
            this.bgwRestaurar.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwRestaurar_DoWork);
            this.bgwRestaurar.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgwRestaurar_ProgressChanged);
            this.bgwRestaurar.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgwRestaurar_RunWorkerCompleted);
            // 
            // pgbStatus
            // 
            this.pgbStatus.Location = new System.Drawing.Point(12, 160);
            this.pgbStatus.Name = "pgbStatus";
            this.pgbStatus.Size = new System.Drawing.Size(283, 10);
            this.pgbStatus.TabIndex = 7;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 196);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 8;
            // 
            // lblAR
            // 
            this.lblAR.AutoSize = true;
            this.lblAR.Location = new System.Drawing.Point(39, 42);
            this.lblAR.Name = "lblAR";
            this.lblAR.Size = new System.Drawing.Size(0, 13);
            this.lblAR.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(307, 55);
            this.panel1.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(3, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Para garantir a segurança de seus registros, é recomendável gerar um BackUp perio" +
                "dicamente.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmBack
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(307, 182);
            this.Controls.Add(this.lblAR);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pgbStatus);
            this.Controls.Add(this.btnDMO);
            this.Controls.Add(this.btnSqlComand);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmBack";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Backup";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmBack_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSqlComand;
        private System.Windows.Forms.Button btnDMO;
        private System.Windows.Forms.OpenFileDialog ofdProcuraXdb;
        private System.Windows.Forms.SaveFileDialog sfdBack;
        private System.ComponentModel.BackgroundWorker bgwBackup;
        private System.ComponentModel.BackgroundWorker bgwRestaurar;
        private System.Windows.Forms.ProgressBar pgbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblAR;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}

