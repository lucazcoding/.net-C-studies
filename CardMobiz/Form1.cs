using EasyAutomationFramework;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 

namespace CardMobiz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Reduz flickering
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicialização, se necessário
        }

        private async void btnSelect_Click(object sender, EventArgs e)
        {
            // Abrir explorador de arquivos para o usuário selecionar o cardápio
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "PDF Files|*.pdf|All Files|*.*" // Filtro para PDF e outros arquivos
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Caminho do arquivo selecionado
                string caminhodoArquivo = openFileDialog.FileName;
                string caminhoURL = "file:///" + caminhodoArquivo;

                //Texto do PDF Cardápio
                var textoPDF = Base.ExtractTextPdf(caminhoURL);               

            }
            else
            {
                MessageBox.Show("Erro ao processar o arquivo");
                
            }







        }
    }
}