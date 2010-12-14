using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using XDEvolution.Classes;
using System.IO;


namespace XDEvolution.Extensoes
{
    /// <summary>
    /// Interaction logic for Flow.xaml
    /// </summary>
    public partial class Flow : UserControl
    {
        clFuncoes ceFuncoe = new clFuncoes();
        public int NumberFim;
        public class FileInfoComparer : IComparer<FileInfo>
        {
            #region IComparer<FileInfo> Membres
            public int Compare(FileInfo x, FileInfo y)
            {
                return string.Compare(x.FullName, y.FullName);
            }
            #endregion
        }

        
        
        #region Handlers
        private void DoKeyDown(Key key)
        {

            switch (key)
            {
                case Key.Right:
                    flow.GoToNext();
                    break;
                case Key.Left:
                    flow.GoToPrevious();
                    break;
                case Key.PageUp:
                    flow.GoToNextPage();
                    break;
                case Key.PageDown:
                    flow.GoToPreviousPage();
                    break;
            }
            if (flow.Index != Convert.ToInt32(slider.Value))
                slider.Value = flow.Index;
        }
        
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            DoKeyDown(e.Key);
        }
        private void slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            flow.Index = Convert.ToInt32(slider.Value);
           
        }
        #endregion
        #region Private stuff
        public void Load(string @imagePath)
        {
            try
            {
                var imageDir = new DirectoryInfo(@imagePath);
                var images = new List<FileInfo>(imageDir.GetFiles("*.j*g"));
                images.Sort(new FileInfoComparer());
                foreach (FileInfo f in images)
                    flow.Add(Environment.MachineName, f.FullName);
            }
            catch (Exception ex) { if (ex.ToString().IndexOf("Miniaturas") == -1) { MessageBox.Show("É necessário carregar as Miniaturas Primeiro, para isso basta acessar a opção no menu Ferramentas."); } }
            
        }
        #endregion
        double vdHeight;
        double vdWidth;
        public Flow(string @Patch,int Pagina,double viHeight,double viWidth)
        {
            String[] Diretorios = Directory.GetDirectories(@"Miniaturas\");
            NumberFim=Diretorios.Count()-1;
           //  foreach (string dir in Diretorios)
          //  {

               // if (Convert.ToInt16(clFuncoes.mRetornaApenasNumeros(dir)) > NumberFim)
                  //  NumberFim = Convert.ToInt16(clFuncoes.mRetornaApenasNumeros(dir));
           // }
            vdHeight = viHeight;
            vdWidth = viWidth;
            InitializeComponent();
            flow.Cache = new ThumbnailManager();
            flow.Height = viHeight;
            flow.Width = viWidth;
            Load(Diretorios[Pagina]);
            slider.Minimum = 0;
            slider.Maximum = flow.Count - 1;
            flow.UpdateIndex((flow.Count - 1) / 2);
            
        }

        public void flow_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void flow_MouseDown2(object sender, MouseButtonEventArgs e)
        {
            slider.Value = flow.Number;
            try
            {

                
                if (Pagina == 0)
                {
                    richTextBox1.Document = new FlowDocument();
                    richTextBox1.AppendText(ceFuncoe.RetornaDadosTot((flow.Number + 1).ToString()));
                }
                else
                {
                    richTextBox1.Document = new FlowDocument();
                    richTextBox1.AppendText(ceFuncoe.RetornaDadosTot(((flow.Number + 1)+(Pagina*5)).ToString()));
                }
            }
            catch { richTextBox1.Document = new FlowDocument(); richTextBox1.AppendText("Impossível carregar Dados"); }
        }

        public int Pagina { get; set; }
    }
}
