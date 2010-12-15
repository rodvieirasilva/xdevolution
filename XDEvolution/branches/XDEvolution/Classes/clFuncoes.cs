using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Data.SqlClient;
using System.Net.Mime;
using System.Media;
using System.Web;
using System.Drawing;
using System.Data.SqlTypes;
using System.Xml;
using System.Windows.Forms;
using XDEvolution.Sistema;
using XDEvolution.Extensoes;
using XDEvolution.Dados;
using System.Net;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Web.UI.Design.Util;
using System.Web;
using System.Web.UI;
using href.Utils;
using CrystalDecisions.Windows.Forms;
using System.ServiceProcess;
using System.Configuration;

namespace XDEvolution.Classes
{
    public class clFuncoes
    {
		
		public void mColocaNaLista(string qualTab,string[] xnList)
		{
			bool achou = false;
		  XmlDocument XmlDocumento = new XmlDocument();
          DataSet ds = new DataSet();
            
          ds.Tables.Add(qualTab);
           
          ds.Tables[0].Columns.Add(qualTab+"9");
          ds.Tables[0].Columns.Add(qualTab+"3");
          ds.Tables[0].Columns.Add(qualTab+"5");
          ds.Tables[0].Columns.Add(qualTab+"1");
            XmlNodeList xnLis;
            int i = 0;
          /*  XmlDocumento.Load("xmlLysDown.xml");
            xnLis = XmlDocumento.SelectNodes("/FilmesDown/" + qualTab);
			
			for (int i=0;i<xnList.Length;i++)// string xn in xnList)
            {
                string xn=xnList[i];

                for(int i2=0;i<xnLis.Count;i++)
                {
                    if( xn==xnLis[i2].InnerText)
                    achou=true;
                }
               XmlNodeList xnLis1 = XmlDocumento.SelectNodes("/FilmesDown/" + qualTab);
				if(!achou)
				{*/
                    achou=false;
                    XmlNode nde;
                    // Node(false);
                        //XmlDocumento.CreateNode(XmlNodeType.CDATA, "url" + (xnLis.Count + i).ToString(), "/FilmesDown/"+qualTab+"/");
                    nde = XmlDocumento.SelectSingleNode("/FilmesDown/" + qualTab + "/Exemplo");
                    //XmlDocumento.SelectSingleNode("/FilmesDown/" + qualTab + "/Exemplo").Clone();
                   
                    
                    ds.Tables[0].Rows.Add();
                    ds.Tables[0].Rows[i][0] = "url" + (i).ToString();
                    ds.Tables[0].Rows[i][1] = "url" + (i).ToString();
                    ds.Tables[0].Rows[i][2] = "url" + (i).ToString();
                    ds.Tables[0].Rows[i][3] = "url" + (i).ToString();
                    i++;
                   // XmlDocumento.SelectSingleNode("/FilmesDown/" + qualTab).AppendChild(nde);
               //     XmlDocumento.Save("xmlLysDown.xml");
                 //   XmlDocumento.SelectSingleNode("/FilmesDown/"+qualTab+"/"+"url"+(xnLis.Count+i).ToString()).InnerText=xn;
				
              //  }
				
			//}
            ds.WriteXml("xmlLysDown.xml");
		}
		public void mExcluiDaLista(string qualTab)
		{
		  XmlDocument XmlDocumento = new XmlDocument();
            XmlNodeList xnList;
            XmlDocumento.Load("xmlLysDown.xml");
            xnList = XmlDocumento.SelectNodes("/FilmesDown/" + qualTab);
            if (xnList.Count > 0) 
            {

              
                for (int i = xnList.Count - 1; i >= 0; i--)
                {
                    XmlDocumento.SelectSingleNode("/FilmesDown/" + qualTab).ParentNode.RemoveChild(xnList[i]);
                }
           //     foreach (XmlNode xn in xnList)
         //       {

             //       xnList[i].ParentNode.RemoveChild(nodes[i]);
          //          XmlDocumento.RemoveChild(xn);//  xn.Delete();	
          //      }
            }
			XmlDocumento.Save("xmlLysDown.xml");
		}
		public string[] mPegaOqueFicou(string qualTab)
		{
            string[] vsOqFalta = new string[]{};
		    XmlDocument XmlDocumento = new XmlDocument();
            XmlNodeList xnList;
            XmlDocumento.Load("xmlLysDown.xml");
            xnList = XmlDocumento.SelectNodes("/FilmesDown/" + qualTab);
            int i = 0;
            foreach (XmlNode xn in xnList)
            {
                i++;
			   vsOqFalta[i]=(xn.InnerText);		
			}
			return vsOqFalta;		
		}
        public string mGetmeSQL()
        {
            string servicename = "MSSQL";
            string servicename2 = "SQLAgent";
            string servicename3 = "SQL Server";
            string servicename4 = "msftesql";

            string serviceoutput = string.Empty;
            ServiceController[] services = ServiceController.GetServices();
            foreach (ServiceController service in services)
            {
                if (service == null)
                    continue;
                if (service.ServiceName.Contains(servicename) || service.ServiceName.Contains(servicename2) || service.ServiceName.Contains(servicename3) || service.ServiceName.Contains(servicename4))
                {
                    serviceoutput = serviceoutput + System.Environment.NewLine + "Service Name = " + service.ServiceName + System.Environment.NewLine + "Display Name = " + service.DisplayName + System.Environment.NewLine + "Status = " + service.Status + System.Environment.NewLine;
                }
            }

            return serviceoutput;
        }

        public static void mTraduzirCRV(CrystalReportViewer Cntl)
        {
            foreach (System.Windows.Forms.Control Ctl in Cntl.Controls)
            {
                #region Dicionario
                //Aqui está o dicionário para fazer a trudução, para quem quiser o texto em portugues que vai 		permanecer é só alterar aqui.

                Dictionary<string, string> Traducoes = new Dictionary<string, string>();
                Traducoes.Add("Export Report", "Exportar");
                Traducoes.Add("Print Report", "Imprimir");
                Traducoes.Add("Refresh", "Atualizar");
                Traducoes.Add("Toggle Parameter Panel", "Invisible");
                Traducoes.Add("Toggle Group Tree", "Invisible");
                Traducoes.Add("Go to First Page", "Primeira página");
                Traducoes.Add("Go to Previous Page", "Página anterior");
                Traducoes.Add("Go to Next Page", "Próxima página");
                Traducoes.Add("Go to Last Page", "Última página");
                Traducoes.Add("Go to Page", "Ir para página");
                Traducoes.Add("Find Text", "Procurar");
                Traducoes.Add("Zoom", "Zoom");
                Traducoes.Add("Close Current View", "Fechar");
                Traducoes.Add("Page Width", "Largura da página");
                Traducoes.Add("Whole Page", "Página Inteira");
                Traducoes.Add("Customize...", "Customizar...");
                Traducoes.Add("Current Page No.", "Nr. página atual");
                Traducoes.Add("Total Page No.", "Nr. Total páginas");
                Traducoes.Add("Zoom Factor", "Nível de zoom");
                #endregion Dicionario
 
                #region TraduzindoItens
                //Alterando o texto da tabpage principal(Onde está escrito Main Report).
                if (Ctl.GetType() == typeof(PageView))
                    try
                    {
                        ((TabControl)Ctl.Controls[0]).TabPages[0].Text = "Relatório";
                    }
                    catch {
                    }
 
                //Alterando o texto dos componente que ficam na barra superior.
                else if (Ctl.GetType() == typeof(System.Windows.Forms.ToolStrip))
                {
 
 
                    foreach (ToolStripItem Ti in ((ToolStrip)Ctl).Items)
                    {
                        if (Ti.ToolTipText != null)
                        {
                            Ti.ToolTipText = Traducoes[Ti.ToolTipText];
 
                            //Aqui eu escondo dois itens da barra superior que no meu contexto são irrelevantes 			   o que mostra uma barra com os parametros
                            // e o que mostra uma treeview com os grupos do relatório.
                            if (Ti.ToolTipText == "Invisible")
                            {
                                Ti.Visible = false;
                            }
                            //Aqui traduzindo os itens dentro do dropdown Zoom.
                            else if (Ti.ToolTipText == "Zoom" && Ti.GetType() ==typeof(ToolStripDropDownButton))
                            {
                                string[,] ItensDD = new string[30, 4];
                                foreach (ToolStripItem TiF in ((ToolStripDropDownButton)Ti).DropDownItems)
                                {
                                    try
                                    {
                                        TiF.Text = Traducoes[TiF.Text];
                                    }
                                    catch
                                    {
 
                                    }
                                }
                            }
                        }
                    }
 
                }
                //Alterando os textos da status bar
                else if (Ctl.GetType() == typeof(StatusBar))
                {
                    foreach (StatusBarPanel StBrPnl in ((StatusBar)Ctl).Panels)
                    {
                        string Texto = StBrPnl.Text.Substring(0, StBrPnl.Text.IndexOf(":"));
                        StBrPnl.Text = StBrPnl.Text.Replace(Texto, Traducoes[Texto]);
                    }
                }
                #endregion TraduzindoItens
 
            }
        }

        public void mLendoConfsWeb(string NumeroSite)
        {
            XmlDocument XmlDocumento = new XmlDocument();
            XmlNodeList xnList;
            XmlDocumento.Load("xmlSys.xml");
            xnList = XmlDocumento.SelectNodes("/Propriedades/Web/Tags/SITE" + NumeroSite);
            foreach (XmlNode xn in xnList)
            {

                XDEvolution.Properties.Settings.Default.xmlSiteBusca01 = xn["NOME"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlDURACAO_INICIO = xn["DURACAO_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlDURACAO_FIM = xn["DURACAO_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlANO_INICIO = xn["ANO_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlANO_FIM = xn["ANO_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlGENERO_INICIO = xn["GENERO_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlGENERO_FIM = xn["GENERO_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlDIRECAO_INICIO = xn["DIRECAO_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlDIRECAO_FIM = xn["DIRECAO_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlESTUDIO_INICIO = xn["ESTUDIO_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlESTUDIO_FIM = xn["ESTUDIO_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlNOME_INICIO = xn["NOME_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlNOME_FIM = xn["NOME_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlNOMEOR_INICIO = xn["NOMEOR_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlNOMEOR_FIM = xn["NOMEOR_FIM"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlSINOPSE_INICIO = xn["SINOPSE_INICIO"].InnerText;
                XDEvolution.Properties.Settings.Default.xmlSINOPSE_FIM = xn["SINOPSE_FIM"].InnerText;
            }


        }
        public string mTrocaAcentos(string textoStringBuilder01)
        {
            StringBuilder textoStringBuilder = new StringBuilder(textoStringBuilder01);
            if (textoStringBuilder.ToString().IndexOf(@"&") != -1 && textoStringBuilder.ToString().IndexOf(@";") != -1)
            {
                string[] vsSub2 = new string[]{"&nbsp;","&iexcl;","&cent;","&pound;","&curren;",
                "&yen;","&brvbar;","&sect;","&uml;","&copy;","&ordf;","&laquo;","&not;",
                "&shy;","&reg;","&macr;","&deg;","&plusmn;","&sup2;","&sup3;","&acute;",
                "&micro;","&para;","&middot;","&cedil;","&sup1;","&ordm;","&raquo;","&frac14;",
                "&frac12;","&frac34;","&iquest;","&Agrave;","&Aacute;","&Acirc;","&Atilde;",
                "&Auml;","&Aring;","&AElig;","&Ccedil;","&Egrave;","&Eacute;","&Ecirc;",
                "&Euml;","&Igrave;","&Iacute;","&Icirc;","&Iuml;","&ETH;","&Ntilde;"
                ,"&Ograve;","&Oacute;","&Ocirc;","&Otilde;","&Ouml;",
                "&times;","&Oslash;","&Ugrave;","&Uacute;","&Ucirc;","&Uuml;"
                ,"&Yacute;","&THORN;","&szlig;","&agrave;","&aacute;","&acirc;"
                ,"&atilde;","&auml;","&aring;","&aelig;","&ccedil;","&egrave;","&eacute;",
                "&ecirc;","&euml;","&igrave;","&iacute;","&icirc;","&iuml;","&eth;",
                "&ntilde;","&ograve;","&oacute;","&ocirc;","&otilde;","&ouml;","&divide;",
                "&oslash;","&ugrave;","&uacute;","&ucirc;","&uuml;","&yacute;","&thorn;","&yuml;"
 };
                string[] vsChar = new string[]{" ","¡","¢","£","¤","¥","¦","§","¨","©","ª","«","¬","","®","¯","°","±","²","³","´","µ","¶","·","¸","¹","º","»","¼","½","¾","¿","À","Á","Â"
                ,"Ã","Ä","Å","Æ","Ç","È","É","Ê","Ë","Ì","Í","Î","Ï","Ð","Ñ","Ò","Ó","Ô","Õ","Ö","×","Ø","Ù","Ú","Û","Ü","Ý","Þ","ß","à","á","â","ã","ä","å","æ","ç",
                "è","é","ê","ë","ì","í","î","ï","ð","ñ","ò","ó","ô","õ","ö","÷","ø","ù","ú","û","ü","ý","þ","ÿ"};
                string[] vsSub = new string[]{            
                "&#xA0;","&#xA1;","&#xA2;","&#xA3;","&#xA4;","&#xA5;","&#xA6;","&#xA7;","&#xA8;","&#xA9;","&#xAA;"
             ,"&#xAB;","&#xAC;","&#xAD;","&#xAE;","&#xAF;","&#xB0;","&#xB1;","&#xB2;","&#xB3;",
              "&#xB4;","&#xB5;","&#xB6;","&#xB7;","&#xB8;","&#xB9;","&#xBA;","&#xBB;","&#xBC;",
              "&#xBD;","&#xBE;","&#xBF;","&#xC0;","&#xC1;","&#xC2;","&#xC3;","&#xC4;","&#xC5;","&#xC6;","&#xC7;",
              "&#xC8;","&#xC9;","&#xCA;","&#xCB;","&#xCC;","&#xCD;","&#xCE;","&#xCF;","&#xD0;"
               ,"&#xD1;","&#xD2;","&#xD3;","&#xD4;","&#xD5;","&#xD6;","&#xD7;","&#xD8;",
               "&#xD9;","&#xDA;","&#xDB;","&#xDC;","&#xDD;","&#xDE;","&#xDF;","&#xE0;",
                "&#xE1;","&#xE2;","&#xE3;","&#xE4;","&#xE5;","&#xE6;","&#xE7;","&#xE8;","&#xE9;",
              "&#xEA;","&#xEB;","&#xEC;","&#xED;","&#xEE;","&#xEF;","&#xF0;","&#xF1;",
                "&#xF2;","&#xF3;","&#xF4;","&#xF5;","&#xF6;","&#xF7;","&#xF8;","&#xF9;","&#xFA;",
               "&#xFB;","&#xFC;","&#xFD;","&#xFE;","&#xFF;"};

                for (int i2 = 2; i2 < 95; i2++)
                {
                    while (textoStringBuilder.ToString().IndexOf(@vsSub2[i2]) != -1)
                    {
                        textoStringBuilder.Replace(@vsSub2[i2], @vsChar[i2]);
                    }
                }
                for (int i2 = 1; i2 < 95; i2++)
                {
                    while (textoStringBuilder.ToString().IndexOf(@vsSub[i2]) != -1)
                    {
                        textoStringBuilder.Replace(@vsSub[i2], @vsChar[i2]);
                    }
                }

                for (int i = 160; i < 256; i++)
                {
                    while (textoStringBuilder.ToString().IndexOf(@"&#" + i + ";") != -1)
                    {
                        textoStringBuilder.Replace(@"&#" + i + ";", @vsChar[i - 159]);
                    }
                }
                return textoStringBuilder.ToString();
            }
            return textoStringBuilder.ToString();
        }
        public bool mDownloadWebPage(string Url)
        {
            try
            {
                WebClient wc = new WebClient();
                byte[] bTempPage = wc.DownloadData(Url);
                Encoding eCodPage = EncodingTools.DetectInputCodepage(bTempPage);
                PaginaBaixada = mTrocaAcentos(Encoding.UTF8.GetString(Encoding.Convert(eCodPage, Encoding.UTF8, bTempPage)));
                return true;

            }
            catch { MessageBox.Show("Verifique sua conexão com a Internet","Erro de Conexão!!! ",MessageBoxButtons.OK,MessageBoxIcon.Exclamation); return false; };
        }
        public string mPegaDados(string Comeco, string Fim)
        {

            try
            {
                if (PaginaBaixada != String.Empty)
                {
                    string HtmlTemp = PaginaBaixada;
                    StringBuilder AltHtml = new StringBuilder(HtmlTemp);
                    #region Qualquer dado de qualquer de coisa....

                    if (Comeco != String.Empty && AltHtml.ToString().IndexOf(Comeco) != -1)
                    {
                        AltHtml = new StringBuilder(AltHtml.ToString().Substring(AltHtml.ToString().IndexOf(Comeco), AltHtml.Length - AltHtml.ToString().IndexOf(Comeco)));
                    }
                    else { return ""; }
                    if (Comeco != String.Empty && Fim != String.Empty && AltHtml.ToString().IndexOf(Fim) != -1 && AltHtml.ToString().IndexOf(Comeco) != -1)
                    {
                        AltHtml = new StringBuilder(AltHtml.ToString().Substring(AltHtml.ToString().IndexOf(Comeco), AltHtml.ToString().IndexOf(Fim) - AltHtml.ToString().IndexOf(Comeco)));
                    }
                    else { return ""; }
                    while (AltHtml.ToString().IndexOf(Comeco) != -1 && Comeco != String.Empty)
                    {
                        AltHtml.Replace(Comeco, "");
                    }
                    while (AltHtml.ToString().IndexOf(Fim) != -1 && Fim != String.Empty)
                    {
                        AltHtml.Replace(Fim, "");
                    }
                    while (AltHtml.ToString().IndexOf("&nbsp") != -1)
                    {
                        AltHtml.Replace("&nbsp", " ");
                    }
                    while (AltHtml.ToString().IndexOf("&NBSP") != -1)
                    {
                        AltHtml.Replace("&NBSP", " ");
                    }
                    while (AltHtml.ToString().IndexOf("\r") != -1)
                    {
                        AltHtml.Replace("\r", "");
                    }
                    while (AltHtml.ToString().IndexOf("\n") != -1)
                    {
                        AltHtml.Replace("\n", "");
                    }
                    AltHtml = new StringBuilder(System.Text.RegularExpressions.Regex.Replace(AltHtml.ToString(), @"<(.|\n)*?>", string.Empty));
                    while (AltHtml.ToString().IndexOf("<br>") != -1)
                    {
                        AltHtml.Replace("<br>", "");
                    }
                    while (AltHtml.ToString().ToString().IndexOf("<") != -1)
                    {
                        AltHtml.Replace("<", "");
                    }
                    while (AltHtml.ToString().ToString().IndexOf(">") != -1)
                    {
                        AltHtml.Replace(">", "");
                    }

                    while (AltHtml.ToString().ToString().IndexOf("  ") != -1)
                    {
                        AltHtml.Replace("  ", " ");
                    }
                    return AltHtml.ToString();
                    #endregion
                }
                else return "";
            }
            catch { return ""; }
        }
        public void mDesativaBtns(System.Windows.Forms.Control Menu)
        {
            try
            {
                foreach (System.Windows.Forms.Control con in Menu.Controls)
                {
                    if (con.AccessibleName == "c")
                    {
                        try
                        {
                            foreach (System.Windows.Forms.Control con2 in con.Controls)
                            {
                                con2.Enabled = Convert.ToInt16(con2.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        try
                        {
                            con.Enabled = Convert.ToInt16(con.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                        }
                        catch { }
                    }
                }
            }
            catch { }

        }
        public void mDesativaBtns(Form Menu)
        {
            try
            {
                foreach (System.Windows.Forms.Control con in Menu.Controls)
                {
                    if (con.AccessibleName == "c")
                    {
                        try
                        {
                            foreach (System.Windows.Forms.Control con2 in con.Controls)
                            {
                                con2.Enabled = Convert.ToInt16(con2.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        try
                        {
                            con.Enabled = Convert.ToInt16(con.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                        }
                        catch { }
                    }                  
                }
            }
           catch { }
           
        }
        public void TrataData(DataGridView con)
        {
            if (con is DataGridView)
            {
                DataGridView con2 = con as DataGridView;
                con.Enabled = Convert.ToInt16(con.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                 try
                {
                    foreach (ToolStripItem tsi in con2.ContextMenuStrip.Items)// dgv.Conte
                    {
                        tsi.Enabled = Convert.ToInt16(tsi.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                    }
                }
                catch { }
                   try
                {
                    foreach (ToolStripMenuItem tsi2 in con2.ContextMenuStrip.Items)// dgv.Conte
                    {
                        tsi2.Enabled = Convert.ToInt16(tsi2.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                    }
                }
                  catch { }
                   try
                {
                    foreach (DataGridViewColumn dc in con2.Columns)
                    {
                           try
                        {
                            foreach (ToolStripItem tsi in dc.ContextMenuStrip.Items)// dgv.Conte
                            {
                                tsi.Enabled = Convert.ToInt16(tsi.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                            }
                        }
                           catch { }
                               try
                        {
                            foreach (ToolStripMenuItem tsi2 in dc.ContextMenuStrip.Items)// dgv.Conte
                            {
                                tsi2.Enabled = Convert.ToInt16(tsi2.AccessibleName) <= XDEvolution.Properties.Settings.Default.CurrentUser_Nivel ? true : false;
                            }
                        }
                               catch { }


                    }
                }
                  catch { }

            }

        }
        public string RetornaDadosTot(string valor)
        {
            try
            {
                StringBuilder accLista = new StringBuilder(); ;
                SqlDataReader dReader;
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = XDEvolution.Properties.Settings.Default.sqlDVD + " WHERE ( dvd_Id >= " + valor + " ) order by dvd_Id asc";
                conn.Open();
                dReader = cmd.ExecuteReader();
                dReader.Read();
                for (int i = 0; i < dReader.FieldCount; i++)
                {
                    if (dReader.GetFieldType(i) != System.Type.GetType("System.Byte[]"))
                    {
                        accLista.Append("\n" + dReader.GetName(i) + ": ");
                        accLista.Append(dReader[i].ToString());

                    }

                }


                dReader.Close();
                conn.Close();
                cmd.Dispose();
                return accLista.ToString();
            }
            catch { return "Erro ao Carregar Dados\n\n"; }

        }


        public void mResetaAprimeira()
        {

            XmlDocument XmlDocumento = new XmlDocument();
            XmlNodeList xnList;
            XmlDocumento.Load("xmlSys.xml");
            xnList = XmlDocumento.SelectNodes("/Propriedades/Sistema");
            foreach (XmlNode xn in xnList)
            {
                xn["Primeiro"].InnerText = "0";
                XmlDocumento.Save("xmlSys.xml");

            }
        }

        public void mLendoAprimeira() {

            XmlDocument XmlDocumento = new XmlDocument();

            XmlDocumento.Load("xmlSys.xml");
                XDEvolution.Properties.Settings.Default.SimAPrimeiraVez = (XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Primeiro").InnerText == "0");
                XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Primeiro").InnerText = "1";
            XmlDocumento.Save("xmlSys.xml");

            
        }
        public string mCriaOBanco()
        {
         XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            return XmlDocumento.SelectSingleNode("/Propriedades/QuerySql/QueryBD").InnerText;
        }
        public string mLerAConexao(int Conexao)
        {

            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Conexao").InnerText = Conexao.ToString();
            XmlDocumento.Save("xmlSys.xml");
            return XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Conexao"+Conexao).InnerText;

        }

        public bool mLerSql()
        {

            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            return XmlDocumento.SelectSingleNode("/Propriedades/Sistema/SqlServer").InnerText=="Yes";
        }

        public string mLerConexMaster()
        {
            string vsConex;
            string vsConex2;
            vsConex = XDEvolution.Properties.Settings.Default.TCCConnectionString.Substring(0, XDEvolution.Properties.Settings.Default.TCCConnectionString.IndexOf("Initial Catalog="));
            vsConex2 = XDEvolution.Properties.Settings.Default.TCCConnectionString.Substring(vsConex.IndexOf(";") + 1, XDEvolution.Properties.Settings.Default.TCCConnectionString.Length - (vsConex.IndexOf(";") + 1));
            vsConex2 = vsConex2.Substring(vsConex2.IndexOf(";") + 1, vsConex2.Length - (vsConex2.IndexOf(";") + 1));
            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            if (
            XmlDocumento.SelectSingleNode("/Propriedades/Sistema/eBanco").InnerText == "SIM")
                return XmlDocumento.SelectSingleNode("/Propriedades/Sistema/BancoMaster").InnerText;
            else
                return vsConex + @"Initial Catalog=Master;" + vsConex2 ;
        }
        public string mLerOBanco()
        {
            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            return XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Banco").InnerText;
        }
        public void mSalvarAberto()
        {
            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
           XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Aberto").InnerText = "0";
           XmlDocumento.Save("xmlSys.xml");
        }
        public bool mLerAberto()
        {
            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            if (XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Aberto").InnerText == "1")
            return false;
            else
            XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Aberto").InnerText="1";
          //  XmlDocumento.Save("xmlSys.xml");
            return true;
        
        }
        public void mLerAConexao()
        {

            XmlDocument XmlDocumento = new XmlDocument();
            XmlDocumento.Load("xmlSys.xml");
            XDEvolution.Properties.Settings.Default.Conexao = Convert.ToInt16(XmlDocumento.SelectSingleNode("/Propriedades/Sistema/Conexao").InnerText);

        }


        private string mCriptSenha(string Senha)
        {
            int result;
            System.Security.Cryptography.MD5CryptoServiceProvider x = new System.Security.Cryptography.MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.ASCII.GetBytes(Senha);
            string ret = "";

            for (int i = 0; i < data.Length; i++)
            {
                ret = data[i].ToString("x2").ToLower();
                result = int.Parse(ret, System.Globalization.NumberStyles.AllowHexSpecifier);
                // ret = result.ToString();                
            }
            return ret;
        }

        public void mPegaMiniaturasDoBanco()
        {


            Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter dvd = new Dados.DataSet_Dados_Do_Banco_AllTableAdapters.DVDTableAdapter();
            foreach(string dc in Directory.GetDirectories(@"Miniaturas\") )
            {
            Directory.Delete(dc,true);
            }
            string @Caminho = @"Miniaturas\Miniaturas";
            Image Imagem;
            try
            {
                SqlDataReader dReader;
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT        dvd_Id , dvd_NomePt " + " FROM   DVD " + " ORDER BY (dvd_Id)";
                conn.Open();
                dReader = cmd.ExecuteReader();

                while (dReader.Read())
                {
                    if (!Directory.Exists(@Caminho))
                    {
                        Directory.CreateDirectory(@Caminho + ((int)dReader.GetValue(0) / 5).ToString());
                    }

                    try
                    {
                        SaveJPG(LerImagem(dvd.RetornaImagem((int)dReader.GetValue(0))), @Caminho + ((int)dReader.GetValue(0) / 5).ToString() + @"\" + dReader.GetValue(0).ToString() + ".jpeg");

                    }
                    catch
                    {
                        SaveJPG(Image.FromFile(@"Miniaturas\Image.jpg"), @Caminho + ((int)dReader.GetValue(0) / 5).ToString() + @"\" + dReader.GetValue(0).ToString() + ".jpeg");
                    }

                }

                dReader.Close();
                conn.Close();
                cmd.Dispose();
            }
            catch { }

            dvd.Dispose();
            return;

        }
        public void abrirForm(Form FormPai, Form FormFilho)
        {
            // ver se o form já está aberto, se estiver nada a fazer, se não estiver abre.
            for (int index = 0; index < Application.OpenForms.Count; index++)
            {
                if (Application.OpenForms[index].Name == FormFilho.Name)
                    return;
            }

            //posiciona o novo form no centro do form pai
            iTop = ((FormPai.Height - FormFilho.Height) / 2);
            iLeft = ((FormPai.Width - FormFilho.Width) / 2);

            //mostra forms
            FormFilho.TopLevel = false;
            FormFilho.MdiParent = FormPai;
            FormFilho.Show();
            FormFilho.Location = new System.Drawing.Point(iLeft, iTop);
        }
        public static string mRetornaApenasNumeros(string toNormalize)
        {
            List<char> numbers = new List<char>("0123456789");
            StringBuilder toReturn = new StringBuilder(toNormalize.Length);
            CharEnumerator enumerator = toNormalize.GetEnumerator();

            while (enumerator.MoveNext())
            {
                if (numbers.Contains(enumerator.Current))
                    toReturn.Append(enumerator.Current);
            }

            return toReturn.ToString();
        }
        public string PaginaBaixada;
        #region Download da Página nada de importante

        #endregion
        public string RetornaDadosTot(string Query,string coluna, string valor)
        {
            try
            {
                StringBuilder accLista = new StringBuilder(); ;
                SqlDataReader dReader;
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = Query + " WHERE ( " + coluna + " = '" + valor + "' ) ";
                conn.Open();
                dReader = cmd.ExecuteReader();
                dReader.Read();
                for (int i = 0; i < dReader.FieldCount; i++)
                {

                    if (dReader.GetFieldType(i) != System.Type.GetType("System.Byte[]"))
                    {
                        accLista.Append(dReader.GetName(i) + ": ");
                        accLista.Append(dReader[i].ToString() + "\n");
                    }

                }
                dReader.Close();
                conn.Close();
                cmd.Dispose();
                return accLista.ToString();
            }
            catch (Exception e) { return "Erro ao Carregar Dados\n\n"; }
        
        }

        public AutoCompleteStringCollection mRetornaDadosComplete(string Coluna, string Tabela)
        {
            AutoCompleteStringCollection accLista = new AutoCompleteStringCollection();
            SqlDataReader dReader;
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = XDEvolution.Properties.Settings.Default.TCCConnectionString;
            SqlCommand cmd = new SqlCommand();
            //  XDEvolution.Properties.Settings.Default.TCCConnectionString();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            //DataSet_Dados_Do_Banco_All.ClienteDataTable a = new DataSet_Dados_Do_Banco_All.ClienteDataTable();
            cmd.CommandText =
            "Select distinct " + Coluna + " from " + Tabela + " order by " + Coluna + " asc";
            conn.Open();
            dReader = cmd.ExecuteReader();
            if (dReader.HasRows == true)
            {
                while (dReader.Read())
                    accLista.Add(dReader[Coluna].ToString());

            }
            dReader.Close();
            conn.Close();
            cmd.Dispose();
            return accLista;
        }
        #region XMLs Confs Tudo pronto Aqui Revisado e Revisado sem mais nada a Fazer
        public void mResetaConfsDoUser()
        {
            try
            {
                XmlDocument XmlDocumento = new XmlDocument();
                XmlDocumento.Load("xmlConfsPadrao.xml");
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
            }
            catch{ }
        }
        public void mSalvarConfs()
        {
            try
            {
                XmlDocument XmlDocumento = new XmlDocument();
                XmlDocumento.Load("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                XmlNodeList xnList;
                #region Salvando Colunas Cliente frmLoc
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmLoc/ColunasCliente");
                foreach (XmlNode xn in xnList)
                {
                    //lebael = xn["cli_Bairro"].InnerText;
                    xn["cli_Bairro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliBairro0).ToString();
                    xn["cli_BairroI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliBairro0I.ToString();
                    xn["cli_Cidade"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliCidade0).ToString();
                    xn["cli_CidadeI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliCidade0I.ToString();
                    xn["cli_CPF"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliCPF0).ToString();
                    xn["cli_CPFI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliCPF0I.ToString();
                    xn["cli_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliDtCadastro0).ToString();
                    xn["cli_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliDtCadastro0I.ToString();
                    xn["cli_DtNascimento"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliDtNascimento0).ToString();
                    xn["cli_DtNascimentoI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliDtNascimento0I.ToString();
                    xn["cli_Email"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliEmail0).ToString();
                    xn["cli_EmailI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliEmail0I.ToString();
                    xn["cli_Fone"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliFone0).ToString();
                    xn["cli_FoneI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliFone0I.ToString();
                    xn["cli_Fone2"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliFone20).ToString();
                    xn["cli_Fone2I"].InnerText = XDEvolution.Properties.Settings.Default.t0cliFone20I.ToString();
                    xn["cli_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliId0).ToString();
                    xn["cli_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliId0I.ToString();
                    xn["cli_Logradouro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliLogradouro0).ToString();
                    xn["cli_LogradouroI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliLogradouro0I.ToString();
                    xn["cli_Nome"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliNome0).ToString();
                    // xn["cli_NomeI"].InnerText =XDEvolution.Properties.Settings.Default.t0cliNome0I.ToString();
                    xn["cli_QtAlugados"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0cliQtAlugados0).ToString();
                    xn["cli_QtAlugadosI"].InnerText = XDEvolution.Properties.Settings.Default.t0cliQtAlugados0I.ToString();
                    xn["cli_Rg"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tloccliRg).ToString();
                    xn["cli_RgI"].InnerText = XDEvolution.Properties.Settings.Default.tloccliRgI.ToString();
                    xn["cli_Apelido"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tloccliApelido).ToString();
                    xn["cli_ApelidoI"].InnerText = XDEvolution.Properties.Settings.Default.tloccliApelidoI.ToString();
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando Colunas Locação frmLoc
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmLoc/ColunasLocacao");
                foreach (XmlNode xn in xnList)
                {

                    xn["dvd_Codigo"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01).ToString();
                    xn["dvd_CodigoI"].InnerText = XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01I.ToString();
                    xn["DVD"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locDVD01).ToString();
                    xn["DVDI"].InnerText = XDEvolution.Properties.Settings.Default.t0locDVD01I.ToString();
                    xn["ite_Valor"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locite_Valor01).ToString();
                    xn["ite_ValorI"].InnerText = XDEvolution.Properties.Settings.Default.t0locite_Valor01I.ToString();
                    xn["loc_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locId01).ToString();
                    xn["loc_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0locId01I.ToString();
                    xn["DtDevolucao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locDtDevolucao01).ToString();
                    xn["DtDevolucaoI"].InnerText = XDEvolution.Properties.Settings.Default.t0locDtDevolucao01I.ToString();

                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando FrmLoc DVD
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmLoc/ColunasDVD");
                foreach (XmlNode xn in xnList)
                {
                    //string firstName = xn["gen_Descricao"].InnerText;
                    //string lastName = xn["cli_Nome"].InnerText;
                    xn["preco"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdPreco).ToString();
                    xn["precoI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdPrecoI.ToString();
                    xn["prazo"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdPrazo).ToString();
                    xn["prazoI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdPrazoI.ToString();
                    xn["gen_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdGenId0).ToString();
                    xn["gen_Id"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdGenId0I.ToString();
                    xn["dvd_AnoLancamento"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0).ToString();
                    xn["dvd_AnoLancamentoI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0I.ToString();
                    //xn["cat_Descricao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdCatDescricao0).ToString();
                    xn["cat_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdCatId0).ToString();
                    xn["cat_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdCatId0I.ToString();
                    xn["dvd_Censura"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdCensura0).ToString();
                    xn["dvd_CensuraI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdCensura0I.ToString();
                    xn["dvd_Codigo"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdCodigo0).ToString();
                    xn["dvd_CodigoI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdCodigo0I.ToString();
                    xn["dvd_Diretor"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdDiretor0).ToString();
                    xn["dvd_DiretorI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdDiretor0I.ToString();
                    xn["dvd_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0).ToString();
                    xn["dvd_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0I.ToString();
                    xn["dvd_Duracao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdDuracao0).ToString();
                    xn["dvd_DuracaoI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdDuracao0I.ToString();
                    xn["dvd_Estrelas"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdEstrelas0).ToString();
                    xn["dvd_EstrelasI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdEstrelas0I.ToString();
                    xn["gen_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdGenId0).ToString();
                    xn["gen_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdGenId0I.ToString();
                    xn["dvd_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdId0).ToString();
                    xn["dvd_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdId0I.ToString();
                    //xn["dvd_Imagem"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdImagem0).ToString();
                    //xn["dvd__ImagemCensura"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdImagemCensura0).ToString();
                    xn["dvd_NomeOr"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdNomeOr0).ToString();
                    xn["dvd_NomeOrI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdNomeOr0I.ToString();
                    xn["dvd_NomePt"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdNomePt0).ToString();
                    xn["dvd_NomePtI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdNomePt0I.ToString();
                    xn["dvd_Produtora"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdProdutora0).ToString();
                    xn["dvd_ProdutoraI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdProdutora0I.ToString();
                    //xn["dvd_Qtd"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdQtd0).ToString();
                    xn["dvd_Status"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0dvdStatus0).ToString();
                    xn["dvd_StatusI"].InnerText = XDEvolution.Properties.Settings.Default.t0dvdStatus0I.ToString();
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");

                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                // return false;
                #endregion  
                #region Salvando frmUser
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmUser");
                foreach (XmlNode xn in xnList)
                {
                    xn["usr_Login"].InnerText = Convert.ToInt16(Properties.Settings.Default.usrLogin).ToString();

                     xn["usr_Nome"].InnerText = Convert.ToInt16(Properties.Settings.Default.usrNome).ToString();

                    xn["usr_Nivel"].InnerText = Convert.ToInt16(Properties.Settings.Default.usrNivel).ToString();


                    xn["usr_LoginI"].InnerText = XDEvolution.Properties.Settings.Default.usrLoginI.ToString();

                    xn["usr_NomeI"].InnerText=XDEvolution.Properties.Settings.Default.usrNomeI.ToString();

                    xn["usr_NivelI"].InnerText = XDEvolution.Properties.Settings.Default.usrNivelI.ToString();

                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando FrmCadDep
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadDependente/ColunasDependente");
                foreach (XmlNode xn in xnList)
                {

                    xn["dep_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdepId).ToString();
                    xn["dep_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tdepIdI.ToString();
                    xn["dep_Nome"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdepNome).ToString();
                    xn["dep_NomeI"].InnerText = XDEvolution.Properties.Settings.Default.tdepNomeI.ToString();
                    xn["dep_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdepDtCadastro).ToString();
                    xn["dep_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.tdepDtCadastroI.ToString();
                    xn["dep_Cpf"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdepCpf).ToString();
                    xn["dep_CpfI"].InnerText = XDEvolution.Properties.Settings.Default.tdepCpfI.ToString();
                    xn["dep_Rg"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdepRg).ToString();
                    xn["dep_RgI"].InnerText = XDEvolution.Properties.Settings.Default.tdepRgI.ToString();

                    xn["dep_DtNascimentoI"].InnerText = XDEvolution.Properties.Settings.Default.tdepDtNascimentoI.ToString();
                    xn["dep_DtNascimento"].InnerText =Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdepDtNascimento).ToString();

                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando FrmCadCliente
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/CadCliente/ColunasDependente");
                foreach (XmlNode xn in xnList)
                {

                    xn["dep_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDepId).ToString();
                    xn["dep_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDepIdI.ToString();
                    xn["dep_Nome"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDepNome).ToString();
                    xn["dep_NomeI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDepNomeI.ToString();
                    xn["dep_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDepDtCadastro).ToString();
                    xn["dep_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDepDtCadastroI.ToString();
                    xn["dep_Cpf"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDepCpf).ToString();
                    xn["dep_CpfI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDepCpfI.ToString();
                    xn["dep_Rg"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDepRg).ToString();
                    xn["dep_RgI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDepRgI.ToString();

                    xn["dep_DtNascimento"].InnerText= XDEvolution.Properties.Settings.Default.tcliDepDtNascimentoI.ToString();
                    xn["dep_DtNascimento"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDepDtNascimento).ToString();
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando Colunas Dvd Menu
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadDvd/ColunasDVD");
                foreach (XmlNode xn in xnList)
                {
                    xn["dvd_AnoLancamento"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdAnoLancamento).ToString();
                    xn["dvd_AnoLancamentoI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdAnoLancamentoI.ToString();
                    xn["dvd_NumeroLocacoes"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoes).ToString();
                    xn["dvd_NumeroLocacoesI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoesI.ToString();

                    xn["cat_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdcatId).ToString();
                    xn["cat_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdcatIdI.ToString();

                    xn["dvd_Codigo"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdCodigo).ToString();
                    xn["dvd_CodigoI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdCodigoI.ToString();
                    xn["dvd_Diretor"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdDiretor).ToString();
                    xn["dvd_DiretorI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdDiretorI.ToString();
                    xn["dvd_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdDtCadastro).ToString();
                    xn["dvd_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdDtCadastroI.ToString();
                    xn["dvd_Duracao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdDuracao).ToString();
                    xn["dvd_DuracaoI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdDuracaoI.ToString();
                    xn["dvd_Estrelas"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdEstrelas).ToString();
                    xn["dvd_EstrelasI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdEstrelasI.ToString();
                    xn["gen_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdGenDescricao).ToString();
                    xn["gen_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdGenDescricaoI.ToString();

                    xn["dvd_ImagemCensura"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdImagemCensura).ToString();
                    xn["dvd_ImagemCensuraI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdImagemCensuraI.ToString();
                    xn["dvd_NomeOr"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdNomeOr).ToString();
                    xn["dvd_NomeOrI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdNomeOrI.ToString();
                    xn["dvd_NomePt"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdNomePt).ToString();
                    xn["dvd_NomePtI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdNomePtI.ToString();
                    xn["dvd_Produtora"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdProdutora).ToString();
                    xn["dvd_ProdutoraI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdProdutoraI.ToString();

                    xn["dvd_Status"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tdvdStatus).ToString();
                    xn["dvd_StatusI"].InnerText = XDEvolution.Properties.Settings.Default.tdvdStatusI.ToString();



                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando Colunas Cliente Menu
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/CadCliente/ColunasCliente");
                foreach (XmlNode xn in xnList)
                {

                    xn["cli_Bairro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliBairro).ToString();
                    xn["cli_BairroI"].InnerText = XDEvolution.Properties.Settings.Default.tcliBairroI.ToString();
                    xn["cli_Cidade"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliCidade).ToString();
                    xn["cli_CidadeI"].InnerText = XDEvolution.Properties.Settings.Default.tcliCidadeI.ToString();
                    xn["cli_CPF"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliCPF).ToString();
                    xn["cli_CPFI"].InnerText = XDEvolution.Properties.Settings.Default.tcliCPFI.ToString();
                    xn["cli_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDtCadastro).ToString();
                    xn["cli_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDtCadastroI.ToString();
                    xn["cli_DtNascimento"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliDtNascimento).ToString();
                    xn["cli_DtNascimentoI"].InnerText = XDEvolution.Properties.Settings.Default.tcliDtNascimentoI.ToString();
                    xn["cli_Email"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliEmail).ToString();
                    xn["cli_EmailI"].InnerText = XDEvolution.Properties.Settings.Default.tcliEmailI.ToString();
                    xn["cli_Fone"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliFone).ToString();
                    xn["cli_FoneI"].InnerText = XDEvolution.Properties.Settings.Default.tcliFoneII.ToString();
                    xn["cli_Fone2"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliFone2).ToString();
                    xn["cli_Fone2I"].InnerText = XDEvolution.Properties.Settings.Default.tcliFone2I.ToString();
                    xn["cli_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliId).ToString();
                    xn["cli_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tcliIdI.ToString();
                    xn["cli_Logradouro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliLogradouro).ToString();
                    xn["cli_LogradouroI"].InnerText = XDEvolution.Properties.Settings.Default.tcliLogradouroI.ToString();
                    xn["cli_Nome"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliNome).ToString();
                    xn["cli_NomeI"].InnerText = XDEvolution.Properties.Settings.Default.tcliNomeI.ToString();
                    xn["cli_QtAlugados"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliQtAlugados).ToString();
                    xn["cli_QtAlugadosI"].InnerText = XDEvolution.Properties.Settings.Default.tcliQtAlugadosI.ToString();
                    xn["cli_Rg"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliRg).ToString();
                    xn["cli_RgI"].InnerText = XDEvolution.Properties.Settings.Default.tcliRgI.ToString();
                    xn["cli_Apelido"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcliApelido).ToString();
                    xn["cli_ApelidoI"].InnerText = XDEvolution.Properties.Settings.Default.tcliApelidoI.ToString();
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando Colunas Locacao Menu
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/Locacao");

                foreach (XmlNode xn in xnList)
                {
                    xn["loc_Atrasos"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocAtrasos).ToString();
                    xn["loc_AtrasosI"].InnerText = XDEvolution.Properties.Settings.Default.tlocAtrasosI.ToString();
                    xn["cli_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tloccliId).ToString();
                    xn["cli_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tloccliIdI.ToString();
                    xn["loc_DtLocacao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocDtLocacao).ToString();
                    xn["loc_DtLocacaoI"].InnerText = XDEvolution.Properties.Settings.Default.tlocDtLocacaoI.ToString();
                    xn["loc_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocId).ToString();
                    xn["loc_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tlocIdI.ToString();
                    xn["loc_Pago"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocPago).ToString();
                    xn["loc_PagoI"].InnerText = XDEvolution.Properties.Settings.Default.tlocPagoI.ToString();
                     xn["loc_Status"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocStatus).ToString();
                     xn["loc_StatusI"].InnerText = XDEvolution.Properties.Settings.Default.tlocStatusI.ToString();
                    xn["Cliente"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocCliente).ToString();
                    xn["ClienteI"].InnerText = XDEvolution.Properties.Settings.Default.tlocClienteI.ToString();
                    xn["loc_ValorTotal"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocValorTotal).ToString();
                    xn["loc_ValorTotalI"].InnerText = XDEvolution.Properties.Settings.Default.tlocValorTotalI.ToString();
                   xn["loc_DepI"].InnerText =XDEvolution.Properties.Settings.Default.tlocDepI.ToString();

                   xn["loc_UsuI"].InnerText =XDEvolution.Properties.Settings.Default.tlocUsuI.ToString();

                   xn["loc_Dep"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocDep).ToString();

                   xn["loc_Usu"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tlocUsu).ToString();
                    
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando CadCategoria
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadCategoria/ColunasCategoria");
                foreach (XmlNode xn in xnList)
                {
                    xn["cat_Descricao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcatDescricao).ToString();
                    xn["cat_DescricaoI"].InnerText = XDEvolution.Properties.Settings.Default.tcatDescricaoI.ToString();
                    xn["cat_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcatDtCadastro).ToString();
                    xn["cat_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.tcatDtCadastroI.ToString();
                    xn["cat_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcatId).ToString();
                    xn["cat_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tcatIdI.ToString();
                    xn["cat_PrazoDevolucao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcatPrazoDevolucao).ToString();
                    xn["cat_PrazoDevolucaoI"].InnerText = XDEvolution.Properties.Settings.Default.tcatPrazoDevolucaoI.ToString();
                    xn["cat_Preco"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tcatPreco).ToString();
                    xn["cat_PrecoI"].InnerText = XDEvolution.Properties.Settings.Default.tcatPrecoI.ToString();
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando CadGenero
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadGenero/ColunasGenero");
                foreach (XmlNode xn in xnList)
                {
                    xn["gen_Descricao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tgenDescricao).ToString();
                    xn["gen_DescricaoI"].InnerText = XDEvolution.Properties.Settings.Default.tgenDescricaoI.ToString();
                    xn["gen_DtCadastro"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tgenDtCadastro).ToString();
                    xn["gen_DtCadastroI"].InnerText = XDEvolution.Properties.Settings.Default.tgenDtCadastroI.ToString();
                    xn["gen_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.tgenId).ToString();
                    xn["gen_IdI"].InnerText = XDEvolution.Properties.Settings.Default.tgenIdI.ToString();
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }

                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
                #region Salvando frmDev
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmDev/ColunasLocacao");
                foreach (XmlNode xn in xnList)
                {
                    xn["dvd_Codigo"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0).ToString();
                    xn["dvd_CodigoI"].InnerText = XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0I.ToString();
                    xn["DVD"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locDVD0).ToString();
                    xn["DVDI"].InnerText = XDEvolution.Properties.Settings.Default.t0locDVD0I.ToString();
                    xn["ite_Valor"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locite_Valor0).ToString();
                    xn["ite_ValorI"].InnerText = XDEvolution.Properties.Settings.Default.t0locite_Valor0I.ToString();
                    xn["ite_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locite_Id0).ToString();
                    xn["ite_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0locite_Id0I.ToString();
                    xn["loc_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locId0).ToString();
                    xn["loc_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0locId0I.ToString();
                    xn["ite_Status"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locite_Status0).ToString();
                    xn["ite_StatusI"].InnerText = XDEvolution.Properties.Settings.Default.t0locite_Status0I.ToString();
                    xn["dvd_Id"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locdvd_Id0).ToString();
                    xn["dvd_IdI"].InnerText = XDEvolution.Properties.Settings.Default.t0locdvd_Id0I.ToString();
                    xn["DtDevolucao"].InnerText = Convert.ToInt16(XDEvolution.Properties.Settings.Default.t0locDtDevolucao0).ToString();
                    xn["DtDevolucaoI"].InnerText = XDEvolution.Properties.Settings.Default.t0locDtDevolucao0I.ToString();
                    // MessageBox.Show("OK");
                    XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                }
                // return false;
                //MessageBox.Show("OKFIM");
                XmlDocumento.Save("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #endregion
            }
            catch { }
        }

        public void mLerAsConfis()
        {
            try
            {
                XmlDocument XmlDocumento = new XmlDocument();
                XmlNodeList xnList;
                XmlDocumento.Load("xmlSys.xml");
                #region Lendo e Salvando Configurações Sistema...Mais Simples Do Que o resto Excessão excessão
                #endregion
                #region Apenas Lendo  Configurações WEB...Mais Simples Do Que o resto Não se salvará nada aqui...NADANADANADANADANADANADANADANADA
                xnList = XmlDocumento.SelectNodes("/Web/Tags");
                foreach (XmlNode xn in xnList)
                {
                    XDEvolution.Properties.Settings.Default.xmlImagemGoogle = xn["ImagemGoogle"].InnerText;

                }
                #endregion
                #region Lendo As Querys Importante
                xnList = XmlDocumento.SelectNodes("/Propriedades/QuerySql");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.sqlDVD = xn["DVDFill"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlLOC = xn["ITELOC"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlUSR = xn["USR"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlGEN = xn["GEN"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlLIS = xn["LIS"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlCAT = xn["CAT"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlCLI = xn["CLI"].InnerText;
                    XDEvolution.Properties.Settings.Default.sqlDEP = xn["DEP"].InnerText;
                }

                #endregion
                XmlDocumento.Load("xmlConfs" + XDEvolution.Properties.Settings.Default.CurrentUserLogin + ".xml");
                #region Lendo FrmCadCliente
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/CadCliente/ColunasDependente");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.tcliDepId = (xn["dep_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDepNome = (xn["dep_Nome"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDepDtCadastro = (xn["dep_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDepCpf = (xn["dep_Cpf"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDepRg = (xn["dep_Rg"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDepIdI = Convert.ToInt32(xn["dep_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDepNomeI = Convert.ToInt32(xn["dep_NomeI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDepDtCadastroI = Convert.ToInt32(xn["dep_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDepCpfI = Convert.ToInt32(xn["dep_CpfI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDepRgI = Convert.ToInt32(xn["dep_RgI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDepDtNascimentoI = Convert.ToInt32(xn["dep_DtNascimentoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDepDtNascimento = (xn["dep_DtNascimento"].InnerText == "1");
                }

                #endregion
                #region Lendo Users
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmUsr");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.usrLogin = (xn["usr_Login"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.usrNome = (xn["usr_Nome"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.usrNivel = (xn["usr_Nivel"].InnerText == "1");


                    XDEvolution.Properties.Settings.Default.usrLoginI = Convert.ToInt16(xn["usr_LoginI"].InnerText);

                    XDEvolution.Properties.Settings.Default.usrNomeI = Convert.ToInt16(xn["usr_NomeI"].InnerText);

                    XDEvolution.Properties.Settings.Default.usrNivelI = Convert.ToInt16(xn["usr_NivelI"].InnerText);

                }
                #endregion
                #region Lendo FrmCadDep
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadDependente/ColunasDependente");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.tdepId = (xn["dep_Id"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.tdepNome = (xn["dep_Nome"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.tdepDtCadastro = (xn["dep_DtCadastro"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.tdepCpf = (xn["dep_Cpf"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.tdepRg = (xn["dep_Rg"].InnerText == "1");

                    XDEvolution.Properties.Settings.Default.tdepIdI = Convert.ToInt32(xn["dep_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdepNomeI = Convert.ToInt32(xn["dep_NomeI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdepDtCadastroI = Convert.ToInt32(xn["dep_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdepCpfI = Convert.ToInt32(xn["dep_CpfI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdepRgI = Convert.ToInt32(xn["dep_RgI"].InnerText);

                    XDEvolution.Properties.Settings.Default.tdepDtNascimentoI=Convert.ToInt16( xn["dep_DtNascimentoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdepDtNascimento = (xn["dep_DtNascimento"].InnerText == "1");

                }

                #endregion
                #region Lendo FrmLoc Locação Lendo Tudo
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmLoc/ColunasCliente");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.t0cliBairro0 = (xn["cli_Bairro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliBairro0I = Convert.ToInt16(xn["cli_BairroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliCidade0 = (xn["cli_Cidade"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliCidade0I = Convert.ToInt16(xn["cli_CidadeI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliCPF0 = (xn["cli_CPF"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliCPF0I = Convert.ToInt16(xn["cli_CPFI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliDtCadastro0 = (xn["cli_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliDtCadastro0I = Convert.ToInt16(xn["cli_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliDtNascimento0 = (xn["cli_DtNascimento"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliDtNascimento0I = Convert.ToInt16(xn["cli_DtNascimentoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliEmail0 = (xn["cli_Email"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliEmail0I = Convert.ToInt16(xn["cli_EmailI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliFone0 = (xn["cli_Fone"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliFone0I = Convert.ToInt16(xn["cli_FoneI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliFone20 = (xn["cli_Fone2"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliFone20I = Convert.ToInt16(xn["cli_Fone2I"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliId0 = (xn["cli_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliId0I = Convert.ToInt16(xn["cli_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliLogradouro0 = (xn["cli_LogradouroI"].InnerText == "1");
                    //tsmcliNome.Checked = clienteDataGridView.Columns["cli_Nome"].Visible =
                    //XDEvolution.Properties.Settings.Default.t0cliNome0 = (xn["cli_Nome"].InnerText=="1");
                    XDEvolution.Properties.Settings.Default.t0cliLogradouro0I = Convert.ToInt16(xn["cli_LogradouroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0cliQtAlugados0 = (xn["cli_QtAlugados"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0cliQtAlugados0I = Convert.ToInt16(xn["cli_QtAlugadosI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tloccliRg = (xn["cli_Rg"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tloccliRgI = Convert.ToInt16(xn["cli_RgI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tloccliApelidoI = Convert.ToInt16(xn["cli_Apelido"].InnerText);
                    XDEvolution.Properties.Settings.Default.tloccliApelido=(xn["cli_Apelido"].InnerText=="1");
                }

                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmLoc/ColunasDVD");

                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0 = (xn["dvd_AnoLancamento"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdAnoLancamento0I = Convert.ToInt16(xn["dvd_AnoLancamentoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdCatId0 = (xn["cat_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdCatId0I = Convert.ToInt16(xn["cat_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdCensura0 = (xn["dvd_Censura"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdCensura0I = Convert.ToInt16(xn["dvd_CensuraI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdPreco = (xn["preco"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdPrecoI = Convert.ToInt16(xn["precoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdPrazo = (xn["prazo"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdPrazoI = Convert.ToInt16(xn["prazoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdCodigo0 = (xn["dvd_Codigo"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdCodigo0I = Convert.ToInt16(xn["dvd_CodigoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdDiretor0 = (xn["dvd_Diretor"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdDiretor0I = Convert.ToInt16(xn["dvd_DiretorI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0 = (xn["dvd_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdDtCadastro0I = Convert.ToInt16(xn["dvd_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdDuracao0 = (xn["dvd_Duracao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdDuracao0I = Convert.ToInt16(xn["dvd_DuracaoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdEstrelas0 = (xn["dvd_Estrelas"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdEstrelas0I = Convert.ToInt16(xn["dvd_EstrelasI"].InnerText);
                    // XDEvolution.Properties.Settings.Default.t0dvdGenId0 = (xn["gen_Id"].InnerText=="1");
                    // XDEvolution.Properties.Settings.Default.t0dvdGenId0I = Convert.ToInt16(xn["gen_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdId0 = (xn["dvd_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdId0I = Convert.ToInt16(xn["dvd_IdI"].InnerText);

                    XDEvolution.Properties.Settings.Default.t0dvdNomeOr0 = (xn["dvd_NomeOr"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdNomeOr0I = Convert.ToInt16(xn["dvd_NomeOrI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdNomePt0 = (xn["dvd_NomePt"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdNomePt0I = Convert.ToInt16(xn["dvd_NomePtI"].InnerText);

                    XDEvolution.Properties.Settings.Default.t0dvdNumeroLocacoes0 = (xn["dvd_NumeroLocacoes"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdNumeroLocacoes0I = Convert.ToInt16(xn["dvd_NumeroLocacoesI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdProdutora0 = (xn["dvd_Produtora"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdProdutora0I = Convert.ToInt16(xn["dvd_ProdutoraI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0dvdStatus0 = (xn["dvd_Status"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0dvdStatus0I = Convert.ToInt16(xn["dvd_StatusI"].InnerText);
                }
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmLoc/ColunasLocacao");
                foreach (XmlNode xn in xnList)
                {
                    XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01 = (xn["dvd_Codigo"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locdvd_Codigo01I = Convert.ToInt16(xn["dvd_CodigoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locDVD01 = (xn["DVD"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locDVD01I = Convert.ToInt16(xn["DVDI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locite_Valor01 = (xn["ite_Valor"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locite_Valor01I = Convert.ToInt16(xn["ite_ValorI"].InnerText);
                    //itemLocacaoDataGridView.Columns["ite_Id"].Visible =
                    //XDEvolution.Properties.Settings.Default.t0locite_Id = tsmlociteId.Checked;
                    XDEvolution.Properties.Settings.Default.t0locId01 = (xn["loc_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locId01I = Convert.ToInt16(xn["loc_IdI"].InnerText);

                    //itemLocacaoDataGridView.Columns["dvd_Id0"].Visible =
                    //XDEvolution.Properties.Settings.Default.t0locdvd_Id = tsmlocdvdId.Checked;
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao01 = (xn["DtDevolucao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao01I = Convert.ToInt16(xn["DtDevolucaoI"].InnerText);
                }


                #endregion
                #region Lendo CadCategoria
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadCategoria/ColunasCategoria");
                //XmlNode xn2;
                //  xn2.            
                foreach (XmlNode xn in xnList)
                {
                    XDEvolution.Properties.Settings.Default.tcatDescricao = (xn["cat_Descricao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcatDescricaoI = Convert.ToInt16(xn["cat_DescricaoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcatDtCadastro = (xn["cat_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcatDtCadastroI = Convert.ToInt16(xn["cat_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcatId = (xn["cat_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcatIdI = Convert.ToInt16(xn["cat_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcatPrazoDevolucao = (xn["cat_PrazoDevolucao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcatPrazoDevolucaoI = Convert.ToInt16(xn["cat_PrazoDevolucaoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcatPreco = (xn["cat_Preco"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcatPrecoI = Convert.ToInt16(xn["cat_PrecoI"].InnerText);

                }
                #endregion
                #region Lendo CadGenero
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadGenero/ColunasGenero");
                foreach (XmlNode xn in xnList)
                {
                    XDEvolution.Properties.Settings.Default.tgenDescricao = (xn["gen_Descricao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tgenDescricaoI = Convert.ToInt16(xn["gen_DescricaoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tgenDtCadastro = (xn["gen_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tgenDtCadastroI = Convert.ToInt16(xn["gen_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tgenId = (xn["gen_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tgenIdI = Convert.ToInt16(xn["gen_IdI"].InnerText);

                }
                #endregion
                #region Colunas Locação Menu
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/Locacao");
                foreach (XmlNode xn in xnList)
                {
                    XDEvolution.Properties.Settings.Default.tlocAtrasos = (xn["loc_Atrasos"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocAtrasosI = Convert.ToInt16(xn["loc_AtrasosI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tloccliId = (xn["cli_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tloccliIdI = Convert.ToInt16(xn["cli_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocDtLocacao = (xn["loc_DtLocacao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocDtLocacaoI = Convert.ToInt16(xn["loc_DtLocacaoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocId = (xn["loc_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocIdI = Convert.ToInt16(xn["loc_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocPago = (xn["loc_Pago"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocPagoI = Convert.ToInt16(xn["loc_PagoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocCliente = (xn["Cliente"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocClienteI = Convert.ToInt16(xn["ClienteI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocValorTotal = (xn["loc_ValorTotal"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocValorTotalI = Convert.ToInt16(xn["loc_ValorTotalI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocDepI = Convert.ToInt16(xn["loc_DepI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tlocDep = (xn["loc_Dep"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocUsu = (xn["loc_Usu"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocUsuI = Convert.ToInt16(xn["loc_UsuI"].InnerText);

                    XDEvolution.Properties.Settings.Default.tlocStatus = (xn["loc_Status"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tlocStatusI = Convert.ToInt16(xn["loc_StatusI"].InnerText);
                }
                #endregion
                #region Lendo ColunasCliente Menu
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/CadCliente/ColunasCliente");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.tcliBairro = (xn["cli_Bairro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliBairroI = Convert.ToInt16(xn["cli_BairroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliCidade = (xn["cli_Cidade"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliCidadeI = Convert.ToInt16(xn["cli_CidadeI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliCPF = (xn["cli_CPF"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliCPFI = Convert.ToInt16(xn["cli_CPFI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDtCadastro = (xn["cli_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDtCadastroI = Convert.ToInt16(xn["cli_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliDtNascimento = (xn["cli_DtNascimento"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliDtNascimentoI = Convert.ToInt16(xn["cli_DtNascimentoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliEmail = (xn["cli_Email"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliEmailI = Convert.ToInt16(xn["cli_EmailI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliFone = (xn["cli_Fone"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliFoneII = Convert.ToInt16(xn["cli_FoneI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliFone2 = (xn["cli_Fone2"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliFone2I = Convert.ToInt16(xn["cli_Fone2I"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliId = (xn["cli_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliIdI = Convert.ToInt16(xn["cli_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliLogradouro = (xn["cli_Logradouro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliLogradouroI = Convert.ToInt16(xn["cli_LogradouroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliNome = (xn["cli_Nome"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliNomeI = Convert.ToInt16(xn["cli_NomeI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliQtAlugados = (xn["cli_QtAlugados"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliQtAlugadosI = Convert.ToInt16(xn["cli_QtAlugadosI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliApelido = xn["cli_Apelido"].InnerText == "1";
                    XDEvolution.Properties.Settings.Default.tcliApelidoI =Convert.ToInt16(xn["cli_ApelidoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tcliRg = (xn["cli_Rg"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tcliRgI = Convert.ToInt16(xn["cli_RgI"].InnerText);
                }
                #endregion
                #region Lendo colunas Dvd Menu
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/cadDvd/ColunasDVD");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.tdvdGenDescricao = (xn["gen_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdGenDescricaoI = Convert.ToInt16(xn["gen_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdAnoLancamento = (xn["dvd_AnoLancamento"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdAnoLancamentoI = Convert.ToInt16(xn["dvd_AnoLancamentoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdCodigo = (xn["dvd_Codigo"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdCodigoI = Convert.ToInt16(xn["dvd_CodigoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdDiretor = (xn["dvd_Diretor"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdDiretorI = Convert.ToInt16(xn["dvd_DiretorI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdDtCadastro = (xn["dvd_DtCadastro"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdDtCadastroI = Convert.ToInt16(xn["dvd_DtCadastroI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdDuracao = (xn["dvd_Duracao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdDuracaoI = Convert.ToInt16(xn["dvd_DuracaoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdEstrelas = (xn["dvd_Estrelas"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdEstrelasI = Convert.ToInt16(xn["dvd_EstrelasI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdImagemCensura = (xn["dvd_ImagemCensura"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdImagemCensuraI = Convert.ToInt16(xn["dvd_ImagemCensuraI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdNomeOr = (xn["dvd_NomeOr"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdNomeOrI = Convert.ToInt16(xn["dvd_NomeOrI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdNomePt = (xn["dvd_NomePt"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdNomePtI = Convert.ToInt16(xn["dvd_NomePtI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoes = (xn["dvd_NumeroLocacoes"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdNumeroLocacoesI = Convert.ToInt16(xn["dvd_NumeroLocacoesI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdProdutora = (xn["dvd_Produtora"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdProdutoraI = Convert.ToInt16(xn["dvd_ProdutoraI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdStatus = (xn["dvd_Status"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdStatusI = Convert.ToInt16(xn["dvd_StatusI"].InnerText);
                    XDEvolution.Properties.Settings.Default.tdvdcatId = (xn["cat_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.tdvdcatIdI = Convert.ToInt16(xn["cat_IdI"].InnerText);

                }
                #endregion
                #region Lendo frmDev
                xnList = XmlDocumento.SelectNodes("/Propriedades/Formularios/frmDev/ColunasLocacao");
                foreach (XmlNode xn in xnList)
                {

                    XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0 = (xn["dvd_Codigo"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locdvd_Codigo0I = Convert.ToInt16(xn["dvd_CodigoI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locDVD0 = (xn["DVD"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locDVD0I = Convert.ToInt16(xn["DVDI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locite_Valor0 = (xn["ite_Valor"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locite_Valor0I = Convert.ToInt16(xn["ite_ValorI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locite_Id0 = (xn["ite_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locite_Id0I = Convert.ToInt16(xn["ite_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locId0 = (xn["loc_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locId0I = Convert.ToInt16(xn["loc_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locite_Status0 = (xn["ite_Status"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locite_Status0I = Convert.ToInt16(xn["ite_StatusI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locdvd_Id0 = (xn["dvd_Id"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locdvd_Id0I = Convert.ToInt16(xn["dvd_IdI"].InnerText);
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao0 = (xn["DtDevolucao"].InnerText == "1");
                    XDEvolution.Properties.Settings.Default.t0locDtDevolucao0I = Convert.ToInt16(xn["DtDevolucaoI"].InnerText);
                }
                #endregion;
            }
            catch {}
            //  #endregion
        }
        #endregion
        public Image mRedimensionaImagem(Image Imagem)
        {
            try
            {
                // Carrega imagem original
                //Imagem. 
                // Bitmap para nova imagem com 50% do tamanho original
                Bitmap NewImagem = new Bitmap(115, 140);
                // Redimensiona imagem
                Graphics NewGrafic = Graphics.FromImage(NewImagem);
                NewGrafic.DrawImage(Imagem, new Rectangle(0, 0, NewImagem.Width, NewImagem.Height), 0, 0, Imagem.Width, Imagem.Height, GraphicsUnit.Pixel);
                NewGrafic.Dispose();
                // Grava imagem redimensionada como Jpeg
                //NewImagem.Save("Imgagem.jpeg", System.Drawing.Imaging.ImageFormat.Jpeg);

                return NewImagem;
            }
            catch { return null; }

        }
        public Image mRedimensionaImagem(Image Imagem, int viWidth, int viHeight)
        {
            try
            {
                // Carrega imagem original
                //Imagem. 
                // Bitmap para nova imagem com 50% do tamanho original
                Bitmap NewImagem = new Bitmap(viWidth, viHeight);
                // Redimensiona imagem
                Graphics NewGrafic = Graphics.FromImage(NewImagem);
                NewGrafic.DrawImage(Imagem, new Rectangle(0, 0, NewImagem.Width, NewImagem.Height), 0, 0, Imagem.Width, Imagem.Height, GraphicsUnit.Pixel);
                NewGrafic.Dispose();
                // Grava imagem redimensionada como Jpeg
                //NewImagem.Save("Imgagem.jpeg", System.Drawing.Imaging.ImageFormat.Jpeg);

                return NewImagem;
            }
            catch { return null; }
        }
        StringBuilder strQuery = new StringBuilder();
        /// <summary>
        /// Esse metodo faz alguma coisa 
        /// </summary>
        /// <param name="caminhoDaImagem">Isso aqui é um caminho para uma imagem</param>
        /// <returns>ele retorna um valor Byte da imagem</returns>
        public Byte[] GravaImagem(string caminhoDaImagem)
        {
            try
            {

                Byte[] result2;
                byte[] vByImg;
                FileStream vCaminhoFile = new FileStream(caminhoDaImagem, FileMode.Open);
                BinaryReader vTransformaBinary = new BinaryReader(vCaminhoFile);
                vByImg = vTransformaBinary.ReadBytes((int)vCaminhoFile.Length);
                result2 = vByImg;
                return result2;

            }
            catch { return null; }

        }
        public Byte[] GravaImagem(Image Imagem)
        {
            try
            {

                Byte[] result2;
                byte[] vByImg;
                Byte[] result = (Byte[])new ImageConverter().ConvertTo(Imagem, typeof(Byte[]));
                vByImg = result;
                result2 = (Byte[])new ImageConverter().ConvertTo(Imagem, typeof(Byte[]));
                return result2;

            }
            catch { return null; }

        }
        public Image LerImagem(object objImagem)
        {

            try
            {

                byte[] imgArray = new byte[0];
                imgArray = (byte[])objImagem;
                MemoryStream imgStream = new MemoryStream(imgArray);
                Image bmp = (Image)Image.FromStream(imgStream);

                return bmp;
            }
            catch { return null; }

        }
        public Boolean mVerificaCpf(string vCPF)
        {
            try
            {
                int vUtnum;
                int vVCPFRes = 0;
                int vVCPF = 0;
                string vsVCPF;
                int vcont;
                string var02="";
                for (int i = 0; i < 11; i++)
                {
                    var02 += vCPF.Substring(0, 1);
                }
                    if (vCPF.Length == 14 && mRetornaApenasNumeros(vCPF).IndexOf(var02) == -1)
                    {

                        // vVCPF = Convert.ToInt16(txtCPF.Text);
                        for (vcont = 0; vcont < 9; vcont++)
                        {
                            int var = vcont;
                            if (vcont >= 3 && vcont < 6)
                            {
                                var = vcont + 1;
                            }
                            else if (vcont < 9 && vcont > 3)
                            {
                                var = vcont + 2;
                            }
                            else if (vcont < 12 && vcont > 8)
                            {
                                var = vcont + 3;
                            }

                            vsVCPF = vCPF.Substring(var, 1);
                            vVCPF = Convert.ToInt32(vsVCPF);
                            vVCPF = vVCPF * (vcont + 1);
                            vVCPFRes = vVCPFRes + vVCPF;
                        }
                        if (vVCPFRes % 11 == 10)
                        {
                            vUtnum = 0;
                        }
                        else
                        {
                            vUtnum = vVCPFRes % 11;
                        }
                        vVCPFRes = 0;
                        for (vcont = 0; vcont < 10; vcont++)
                        {
                            int var = vcont;

                            if (vcont >= 3 && vcont < 6)
                            { var = vcont + 1; }
                            else if (vcont < 9 && vcont > 3)
                            { var = vcont + 2; }
                            else if (vcont < 12 && vcont > 8)
                            { var = vcont + 3; }
                            vsVCPF = vCPF.Substring(var, 1);
                            vVCPF = Convert.ToInt32(vsVCPF);
                            vVCPF = vVCPF * vcont;
                            vVCPFRes = vVCPFRes + vVCPF;


                        }
                        int vUtUtnum;
                        if (vVCPFRes % 11 == 10)
                        { vUtUtnum = 0; }
                        else
                        {
                            vUtUtnum = vVCPFRes % 11;
                        }
                        string St = vCPF.Substring(12, 1);
                        string St01 = vCPF.Substring(13, 1);
                        string St02 = vCPF.Substring(13, 1);

                        if (Convert.ToInt16(vCPF.Substring(12, 1)) == vUtnum && Convert.ToInt16(vCPF.Substring(13, 1)) == vUtUtnum)
                        { return true; }
                        else
                        { return false; }
                    }
                    else { return false; }
            }
            catch
            {
                return false;
            }

        }
        public int iTop { get; set; }
        public int iLeft { get; set; }
        public static ImageCodecInfo GetEnconderInfo(String mimeType)
        {
            int j;
            ImageCodecInfo[] encoders;
            encoders = ImageCodecInfo.GetImageEncoders();
            for (j = 0; j < encoders.Length; ++j)
            { 
            if(encoders[j].MimeType.ToLower()==mimeType.ToLower())
                return encoders[j];
            }
            return null;
        
        }
        public static EncoderParameters CreateJpegEncoder(int aQuality)
        {
            EncoderParameters encoderParams = new EncoderParameters();
            EncoderParameter encoderParam;
            long[] quality = new long[1];
            quality[0] = aQuality;
            encoderParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality,quality);
            encoderParams.Param[0] = encoderParam;
            return encoderParams;
        }
        public void SaveJPG(Image Imagem, String Filename)
        {
             ImageCodecInfo _imageCodecInfo = GetEnconderInfo("image/jpeg");
         //   ImageCodecInfo ici = new ImageCodecInfo();
            ImageConverter ic = new ImageConverter();
            //ic.
            //Imagem = LerImagem(ic.ConvertTo(Imagem,ImageFormat.Jpeg.GetType()));
            Imagem.Save(Filename ,_imageCodecInfo,CreateJpegEncoder(100));

        }
    }

}