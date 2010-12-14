using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms; using XDEvolution.Sistema;using XDEvolution.Extensoes;
using System.Web;
using System.Net;
using XDEvolution;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime;
using XDEvolution.Classes;
using XDEvolution.Properties;



namespace XDEvolution.Extensoes
{
    public partial class frmNavegador : Form
    {
        string DocumentoTxt;
        HtmlDocument DocumentoTxt01;
        clFuncoes ceFuncoes = new clFuncoes();

        [DllImport("wininet.dll")]
        private static extern Boolean InternetGetConnectedState(Int64 descricao, Int64 reservado);
        int i = 0;
        public frmNavegador(Form frmPai)
        {
            InitializeComponent();
            this.achou = false;
            this.frmPai = frmPai;
        }
        private string _CorrenteFilme;
        public string _CorrenteSite;
        public string CorrenteFilme
        {
            get { return _CorrenteFilme; }
            set { _CorrenteFilme = value; }
        }
        private void frmNavegador_Load(object sender, EventArgs e)
        {
            XDEvolution.Properties.Settings.Default.FilmeImagem = null;
            if (InternetGetConnectedState(0, 0) == false)
            {
                MessageBox.Show(@"Verifique sua conexão com a Internet", "Falha na Conexão!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            
            else if (XDEvolution.Properties.Settings.Default.vbImagemOuFilme)
                webBuscaFilme.Navigate("http://www.google.com.br/search?hl=pt-BR&q=" + "site:" + _CorrenteSite + " " + CorrenteFilme + "&aq=f&aqi=&aql=&oq=&gs_rfai=");
            else
            {
                webBuscaFilme.Navigate("http://www.google.com.br/images?q=" + CorrenteFilme + "&um=1&ie=UTF-8&source=og&sa=N&hl=pt-BR&tab=wi&biw=1024&bih=667");

            }
        }
        private void frmNavegador_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.achou == true)
                {

                    if (webBuscaFilme.Document.Url.ToString().StartsWith(_CorrenteSite))
                    {
                        XDEvolution.Properties.Settings.Default.vbCondicao = true;
                        this.Dispose();
                    }
                }
                else
                {
                    XDEvolution.Properties.Settings.Default.vbCondicao = false;
                    this.Dispose();
                }
            }
            catch { }
        }

        public string traURl(string url) {
            url = url.Substring(0,url.IndexOf(@"&imgrefurl="));
            url=url.Replace(@"&imgrefurl=","");
            url = url.Replace(@"&imgrefurl", "");
            url = url.Replace(@"&imgre", "");
            url = url.Replace(@"http://www.google.com.br/imgres?imgurl=","");

            return url;
        }
        private void webBuscaFilme_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            
            if (XDEvolution.Properties.Settings.Default.vbImagemOuFilme == false)
            {
                System.Net.WebClient wc = new System.Net.WebClient();
                HtmlElementCollection imgs = webBuscaFilme.Document.GetElementsByTagName("img");
                if (webBuscaFilme.Url.ToString().IndexOf("http://www.google.com.br") == -1)
                {
                    try
                    {
                        XDEvolution.Properties.Settings.Default.FilmeImagem = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(wc.DownloadData(traURl(webBuscaFilme.Url.ToString()))));
                        this.achou = true;
                        this.Close();
                    }
                    catch
                    {
                        this.Close();
                    }
                }
                if (webBuscaFilme.Url.ToString().StartsWith(@"http://www.google.com.br/imgres?imgurl="))
                {
                    try
                    {
                        XDEvolution.Properties.Settings.Default.FilmeImagem = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(wc.DownloadData(traURl(webBuscaFilme.Url.ToString()))));
                        this.achou = true;
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem!=null)
                        this.Close();
                    }
                    catch
                    {
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                }


            }

            else
            {
                if (webBuscaFilme.Document.Url.ToString().StartsWith(_CorrenteSite))
                {
                    XDEvolution.Properties.Settings.Default.UrlCurrent = webBuscaFilme.Document.Url.ToString();
                    this.achou = true;
                    this.Close();
                }
            }
        }

        public Form frmPai { get; set; }

        public bool achou { get; set; }

        private void webBuscaFilme_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.vbImagemOuFilme == false)
            {
                System.Net.WebClient wc = new System.Net.WebClient();
                HtmlElementCollection imgs = webBuscaFilme.Document.GetElementsByTagName("img");
                if (webBuscaFilme.Url.ToString().IndexOf("http://www.google.com.br") == -1)
                {
                    try
                    {
                        XDEvolution.Properties.Settings.Default.FilmeImagem = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(wc.DownloadData(traURl(webBuscaFilme.Url.ToString()))));
                        this.achou = true;
                        this.Close();
                    }
                    catch
                    {
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                }
                if (webBuscaFilme.Url.ToString().StartsWith(@"http://www.google.com.br/imgres?imgurl="))
                {
                    try
                    {
                        XDEvolution.Properties.Settings.Default.FilmeImagem = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(wc.DownloadData(traURl(webBuscaFilme.Url.ToString()))));
                        this.achou = true;
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                    catch
                    {
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                }



            }
            else
            {
                if (webBuscaFilme.Document.Url.ToString().StartsWith(_CorrenteSite))
                {
                    XDEvolution.Properties.Settings.Default.UrlCurrent = webBuscaFilme.Document.Url.ToString();
                    this.achou = true;
                    this.Close();
                }
            }
        }

        private void webBuscaFilme_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            if (XDEvolution.Properties.Settings.Default.vbImagemOuFilme == false)
            {
                
                System.Net.WebClient wc = new System.Net.WebClient();
                HtmlElementCollection imgs = webBuscaFilme.Document.GetElementsByTagName("img");
                if (webBuscaFilme.Url.ToString().IndexOf("http://www.google.com.br") == -1)
                {
                    try
                    {
                        XDEvolution.Properties.Settings.Default.FilmeImagem = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(wc.DownloadData(traURl(webBuscaFilme.Url.ToString()))));
                        this.achou = true;
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                    catch
                    {
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                }
                if (webBuscaFilme.Url.ToString().StartsWith(@"http://www.google.com.br/imgres?imgurl="))
                {
                    try
                    {
                        XDEvolution.Properties.Settings.Default.FilmeImagem = ceFuncoes.mRedimensionaImagem(ceFuncoes.LerImagem(wc.DownloadData(traURl(webBuscaFilme.Url.ToString()))));
                        this.achou = true;
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                    catch
                    {
                        if (XDEvolution.Properties.Settings.Default.FilmeImagem != null)
                        this.Close();
                    }
                }

            }
            else
            {
                if (webBuscaFilme.Document.Url.ToString().StartsWith(_CorrenteSite))
                {
                    XDEvolution.Properties.Settings.Default.UrlCurrent = webBuscaFilme.Document.Url.ToString();
                    this.achou = true;
                    this.Close();
                }
            }
        }
    }
}

