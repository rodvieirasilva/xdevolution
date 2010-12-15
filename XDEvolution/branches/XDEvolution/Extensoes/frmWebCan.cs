using System;
using System.Linq;
using System.Text;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Collections.Generic;
using XDEvolution.Classes;

namespace XDEvolution.Extensoes
{
    //Design by Pongsakorn Poosankam
    public partial class frmWebCan : Form
    {
        clFuncoes ceFuncoes = new clFuncoes();
        public frmWebCan()
        {
            InitializeComponent();
        }
        WebCam webcam;
        private void mainWinForm_Load(object sender, EventArgs e)
        {
            webcam = new WebCam();
            XDEvolution.Properties.Settings.Default.GenteFoto = null;
            webcam.InitializeWebCam(ref imgVideo);
        }

        private void bntStart_Click(object sender, EventArgs e)
        {

            webcam.Start();
        }

        private void bntStop_Click(object sender, EventArgs e)
        {
            webcam.Stop();
        }
        private void bntCapture_Click(object sender, EventArgs e)
        {

            XDEvolution.Properties.Settings.Default.GenteFoto = imgCapture.Image = ceFuncoes.mRedimensionaImagem(imgVideo.Image);

        }
        private void btnImagemArquivo_Click(object sender, EventArgs e)
        {

            ofdEscolheImagem.ShowDialog();

            try
            {
                if (Image.FromFile(ofdEscolheImagem.FileName) != null)
                {
                    imgCapture.Image = XDEvolution.Properties.Settings.Default.GenteFoto = ceFuncoes.mRedimensionaImagem(Image.FromFile(ofdEscolheImagem.FileName));
                }
            }
            catch { imgCapture.Image = XDEvolution.Properties.Settings.Default.GenteFoto = null; }


        }

    }
}
