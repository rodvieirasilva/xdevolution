namespace XDEvolution.Extensoes
{
    //Design by Pongsakorn Poosankam
    partial class frmWebCan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWebCan));
            this.imgVideo = new System.Windows.Forms.PictureBox();
            this.imgCapture = new System.Windows.Forms.PictureBox();
            this.bntStart = new System.Windows.Forms.Button();
            this.bntCapture = new System.Windows.Forms.Button();
            this.webCamCapture1 = new WebCam_Capture.WebCamCapture();
            this.btnImagemArquivo = new System.Windows.Forms.Button();
            this.ofdEscolheImagem = new System.Windows.Forms.OpenFileDialog();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.totDicas = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.imgVideo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCapture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // imgVideo
            // 
            this.imgVideo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.imgVideo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.imgVideo.Location = new System.Drawing.Point(12, 69);
            this.imgVideo.Name = "imgVideo";
            this.imgVideo.Size = new System.Drawing.Size(387, 263);
            this.imgVideo.TabIndex = 0;
            this.imgVideo.TabStop = false;
            // 
            // imgCapture
            // 
            this.imgCapture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.imgCapture.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.imgCapture.Location = new System.Drawing.Point(425, 196);
            this.imgCapture.Name = "imgCapture";
            this.imgCapture.Size = new System.Drawing.Size(116, 136);
            this.imgCapture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCapture.TabIndex = 1;
            this.imgCapture.TabStop = false;
            // 
            // bntStart
            // 
            this.bntStart.Location = new System.Drawing.Point(427, 95);
            this.bntStart.Name = "bntStart";
            this.bntStart.Size = new System.Drawing.Size(112, 23);
            this.bntStart.TabIndex = 0;
            this.bntStart.Text = "Iniciar Captura";
            this.totDicas.SetToolTip(this.bntStart, "Iniciar captura de imagens pela webcam");
            this.bntStart.UseVisualStyleBackColor = true;
            this.bntStart.Click += new System.EventHandler(this.bntStart_Click);
            // 
            // bntCapture
            // 
            this.bntCapture.Location = new System.Drawing.Point(427, 124);
            this.bntCapture.Name = "bntCapture";
            this.bntCapture.Size = new System.Drawing.Size(112, 23);
            this.bntCapture.TabIndex = 3;
            this.bntCapture.Text = "Capturar Imagem";
            this.totDicas.SetToolTip(this.bntCapture, "Capturar a imagem atual");
            this.bntCapture.UseVisualStyleBackColor = true;
            this.bntCapture.Click += new System.EventHandler(this.bntCapture_Click);
            // 
            // webCamCapture1
            // 
            this.webCamCapture1.CaptureHeight = 240;
            this.webCamCapture1.CaptureWidth = 320;
            this.webCamCapture1.FrameNumber = ((ulong)(0ul));
            this.webCamCapture1.Location = new System.Drawing.Point(0, 0);
            this.webCamCapture1.Name = "WebCamCapture";
            this.webCamCapture1.Size = new System.Drawing.Size(342, 252);
            this.webCamCapture1.TabIndex = 0;
            this.webCamCapture1.TimeToCapture_milliseconds = 100;
            // 
            // btnImagemArquivo
            // 
            this.btnImagemArquivo.Location = new System.Drawing.Point(429, 153);
            this.btnImagemArquivo.Name = "btnImagemArquivo";
            this.btnImagemArquivo.Size = new System.Drawing.Size(112, 23);
            this.btnImagemArquivo.TabIndex = 4;
            this.btnImagemArquivo.Text = "Imagem do Arquivo";
            this.totDicas.SetToolTip(this.btnImagemArquivo, "Procurar imagem no computador");
            this.btnImagemArquivo.UseVisualStyleBackColor = true;
            this.btnImagemArquivo.Click += new System.EventHandler(this.btnImagemArquivo_Click);
            // 
            // ofdEscolheImagem
            // 
            this.ofdEscolheImagem.Filter = resources.GetString("ofdEscolheImagem.Filter");
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-1, -5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(590, 73);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // frmWebCan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 362);
            this.Controls.Add(this.imgVideo);
            this.Controls.Add(this.btnImagemArquivo);
            this.Controls.Add(this.bntCapture);
            this.Controls.Add(this.bntStart);
            this.Controls.Add(this.imgCapture);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmWebCan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Captura de Imagem";
            this.Load += new System.EventHandler(this.mainWinForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.imgVideo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgCapture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox imgVideo;
        private System.Windows.Forms.PictureBox imgCapture;
        private System.Windows.Forms.Button bntStart;
        private System.Windows.Forms.Button bntCapture;
        private WebCam_Capture.WebCamCapture webCamCapture1;
        private System.Windows.Forms.Button btnImagemArquivo;
        public System.Windows.Forms.OpenFileDialog ofdEscolheImagem;
        private System.Windows.Forms.ToolTip totDicas;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

