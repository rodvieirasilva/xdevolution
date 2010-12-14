namespace XDEvolution.Extensoes
{
    partial class frmNavegador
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNavegador));
            this.webBuscaFilme = new System.Windows.Forms.WebBrowser();
            this.bwgCarrega = new System.ComponentModel.BackgroundWorker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // webBuscaFilme
            // 
            this.webBuscaFilme.Location = new System.Drawing.Point(0, 87);
            this.webBuscaFilme.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBuscaFilme.Name = "webBuscaFilme";
            this.webBuscaFilme.Size = new System.Drawing.Size(681, 556);
            this.webBuscaFilme.TabIndex = 0;
            this.webBuscaFilme.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.webBuscaFilme_DocumentCompleted);
            this.webBuscaFilme.Navigated += new System.Windows.Forms.WebBrowserNavigatedEventHandler(this.webBuscaFilme_Navigated);
            this.webBuscaFilme.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(this.webBuscaFilme_Navigating);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(681, 97);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // frmNavegador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 643);
            this.Controls.Add(this.webBuscaFilme);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmNavegador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "XDBusca";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmNavegador_FormClosing);
            this.Load += new System.EventHandler(this.frmNavegador_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.WebBrowser webBuscaFilme;
        private System.ComponentModel.BackgroundWorker bwgCarrega;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}