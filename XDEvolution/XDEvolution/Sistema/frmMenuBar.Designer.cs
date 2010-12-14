namespace XDEvolution.Sistema
{
    partial class frmMenuBar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuBar));
            this.btnLocacao = new System.Windows.Forms.Button();
            this.btnFilmes = new System.Windows.Forms.Button();
            this.btnClientes = new System.Windows.Forms.Button();
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // btnLocacao
            // 
            this.btnLocacao.BackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLocacao.BackgroundImage")));
            this.btnLocacao.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLocacao.FlatAppearance.BorderSize = 0;
            this.btnLocacao.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnLocacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLocacao.ForeColor = System.Drawing.Color.Black;
            this.btnLocacao.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLocacao.Location = new System.Drawing.Point(12, 12);
            this.btnLocacao.Name = "btnLocacao";
            this.btnLocacao.Size = new System.Drawing.Size(64, 64);
            this.btnLocacao.TabIndex = 0;
            this.btnLocacao.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ttpDicas.SetToolTip(this.btnLocacao, "Nova Locação");
            this.btnLocacao.UseVisualStyleBackColor = false;
            this.btnLocacao.Click += new System.EventHandler(this.btnLocacao_Click);
            // 
            // btnFilmes
            // 
            this.btnFilmes.BackColor = System.Drawing.Color.Transparent;
            this.btnFilmes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFilmes.BackgroundImage")));
            this.btnFilmes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFilmes.FlatAppearance.BorderSize = 0;
            this.btnFilmes.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnFilmes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnFilmes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnFilmes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilmes.ForeColor = System.Drawing.Color.Black;
            this.btnFilmes.Location = new System.Drawing.Point(82, 12);
            this.btnFilmes.Name = "btnFilmes";
            this.btnFilmes.Size = new System.Drawing.Size(64, 64);
            this.btnFilmes.TabIndex = 1;
            this.btnFilmes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ttpDicas.SetToolTip(this.btnFilmes, " Cadastro de Filmes");
            this.btnFilmes.UseVisualStyleBackColor = false;
            this.btnFilmes.Click += new System.EventHandler(this.btnFilmes_Click);
            // 
            // btnClientes
            // 
            this.btnClientes.BackColor = System.Drawing.Color.Transparent;
            this.btnClientes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClientes.BackgroundImage")));
            this.btnClientes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClientes.FlatAppearance.BorderSize = 0;
            this.btnClientes.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnClientes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClientes.ForeColor = System.Drawing.Color.Black;
            this.btnClientes.Location = new System.Drawing.Point(151, 12);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(64, 64);
            this.btnClientes.TabIndex = 2;
            this.btnClientes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ttpDicas.SetToolTip(this.btnClientes, "Cadastro de Clientes");
            this.btnClientes.UseVisualStyleBackColor = false;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // frmMenuBar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.White;
            this.CausesValidation = false;
            this.ClientSize = new System.Drawing.Size(227, 87);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.btnFilmes);
            this.Controls.Add(this.btnLocacao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMenuBar";
            this.RightToLeftLayout = true;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "XDevolution";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.White;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMenuBar_FormClosed);
            this.Load += new System.EventHandler(this.frmMenuBar_Load);
            this.LocationChanged += new System.EventHandler(this.frmMenuBar_LocationChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLocacao;
        private System.Windows.Forms.Button btnFilmes;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.ToolTip ttpDicas;
    }
}