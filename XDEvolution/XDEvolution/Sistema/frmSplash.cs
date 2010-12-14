//Download from
//Visual C# Kicks - http://www.vcskicks.com/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices; //Needed
using XDEvolution.Classes;
using System.IO;
namespace XDEvolution.Sistema
{
    public partial class frmSplash : Form
    {
        public void mImagemSeMovendo(int XFim, int XInicio, int YFim, int YInicio, bool x)
        {
            try
            {
                this.Visible = true;
                int iLocation = 0;
                Point plocation;
                if (x == true)
                {
                    iLocation = this.Location.X;
                    if (iLocation >= XFim)
                    {
                        
                        timerTour.Enabled = false;                        
                        this.Hide();
                        this.frmMenu.Show();
                        
                    }
                    else
                    {

                        iLocation += 12;
                        plocation = new System.Drawing.Point(iLocation, YFim);
                        // 114,12; 
                        this.Location = plocation;
                    }
                }
              /*  else
                {
                    iLocation = this.Location.Y;
                    {
                        if (iLocation >= YFim)
                        {
                            timerTour.Enabled = false;
                            this.Hide();
                            frmMenu.ShowDialog();                 

                        }
                        else
                        {
                            iLocation += 12;
                            plocation = new System.Drawing.Point(this.Location.X, iLocation);
                            // 114,12; 
                            this.Location = plocation;
                        }
                    }
                }*/

            }
            catch { }
        }

        frmLogin frmLogin;
        public frmMenu frmMenu;
        public frmSplash(frmLogin frmLogin)
        {
            this.frmLogin = frmLogin;
            InitializeComponent();
        }

        #region
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00080000; // Required: set WS_EX_LAYERED extended style
                return cp;
            }
        }

        //Updates the Form's display using API calls
        public void UpdateFormDisplay(Image backgroundImage)
        {
            IntPtr screenDc = API.GetDC(IntPtr.Zero);
            IntPtr memDc = API.CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;

            try
            {
                //Display-image
                Bitmap bmp = new Bitmap(backgroundImage);
                hBitmap = bmp.GetHbitmap(Color.FromArgb(0));  //Set the fact that background is transparent
                oldBitmap = API.SelectObject(memDc, hBitmap);

                //Display-rectangle
                Size size = bmp.Size;
                Point pointSource = new Point(0, 0);
                Point topPos = new Point(this.Left, this.Top);

                //Set up blending options
                API.BLENDFUNCTION blend = new API.BLENDFUNCTION();
                blend.BlendOp = API.AC_SRC_OVER;
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = API.AC_SRC_ALPHA;

                API.UpdateLayeredWindow(this.Handle, screenDc, ref topPos, ref size, memDc, ref pointSource, 0, ref blend, API.ULW_ALPHA);

                //Clean-up
                bmp.Dispose();
                API.ReleaseDC(IntPtr.Zero, screenDc);
                if (hBitmap != IntPtr.Zero)
                {
                    API.SelectObject(memDc, oldBitmap);
                    API.DeleteObject(hBitmap);
                }
                API.DeleteDC(memDc);
            }
            catch (Exception)
            {
            }
        } 
        #endregion

        #region
        public bool vbCarrregaLis;
        bool vbParar;
        void mCarregaTudo()
        {
            if (vbParar)
            {
                timerTour.Enabled = false;
                clFuncoes ceFuncoes = new clFuncoes();
                //Criando Confirações do usr
                if (File.Exists("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml") == false)
                {
                    ceFuncoes.mResetaConfsDoUser();

                }
                //Lendo as Confis Após criar
                ceFuncoes.mLerAsConfis();
                frmLogin.frmPai = this.frmMenu = new frmMenu(this.frmLogin);

                //Carregando as Miniaturas caso ele esteja logando a primeira vez no dia...se foi loggof nem faz isso
                if (vbCarrregaLis)
                {
                    ceFuncoes.mPegaMiniaturasDoBanco();
                    this.frmMenu.mCarregaFilmesList();
                }

                System.Threading.Thread.Sleep(1000);
                timerTour.Enabled = true;
                vbParar = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            UpdateFormDisplay(this.BackgroundImage);
            vbParar = true;
            timerTour.Enabled = true;
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            //Call our drawing function
            UpdateFormDisplay(this.BackgroundImage);
        } 
        #endregion

        private void timerTour_Tick(object sender, EventArgs e)
        {
            mCarregaTudo();
            timerTour.Interval = 5;
            mImagemSeMovendo(Screen.PrimaryScreen.WorkingArea.Width + 500, this.Location.X, this.Location.Y, this.Location.Y,true);

        }



        public static bool ApenasLiv { get; set; }
    }

    internal class API
    {
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;
        public const Int32 ULW_ALPHA = 0x00000002;

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref Point pptDst, ref Size psize, IntPtr hdcSrc, ref Point pprSrc, Int32 crKey, ref BLENDFUNCTION pblend, Int32 dwFlags);

        
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);
        
        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteDC(IntPtr hdc);


        [DllImport("gdi32.dll", ExactSpelling = true)]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteObject(IntPtr hObject);
    }
}