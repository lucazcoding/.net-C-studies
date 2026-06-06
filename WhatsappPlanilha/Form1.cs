using ClosedXML.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace WhatsappPlanilha
{
    public partial class Form1 : Form
    {
        string token = "m4EgC9t9eI4rc44YXUQ7UmeuVDI9bx2q";
        string uuid = "75ff0d77-2303-444f-ab3f-9b918928d94f";
        string endpoint = "https://api-whatsapp.api-alisson.com.br/api/v1/chat/check-number";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string caminhoDoArquivo = openFileDialog.FileName;

                try
                {
                    using (var workbook = new XLWorkbook(caminhoDoArquivo))
                    {
                        var worksheet = workbook.Worksheets.Worksheet(1); // Primeira aba da planilha

                        // Limpa as linhas atuais do DataGridView
                        dataGridView1.Rows.Clear();

                        // Começa a leitura a partir da primeira linha com dados
                        foreach (var row in worksheet.RowsUsed())
                        {
                            string nome = row.Cell(1).GetValue<string>();   // Coluna A
                            string numero = row.Cell(2).GetValue<string>(); // Coluna B

                            // Adiciona "55" antes do número, caso não tenha
                            if (!numero.StartsWith("55"))
                            {
                                numero = "55" + numero;
                            }

                            dataGridView1.Rows.Add(nome, numero);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao ler o Excel: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Nenhum arquivo selecionado.");
            }
        }

        private async void btnTransformar_Click(object sender, EventArgs e)
        {
            string token = "m4EgC9t9eI4rc44YXUQ7UmeuVDI9bx2q";
            string uuid = "1256084f-1c0d-401c-b6bc-dfea58dc864d";
            string endpoint = "https://api-whatsapp.api-alisson.com.br/api/v1/chat/check-number";

            // Garante que a coluna "status" exista
            if (!dataGridView1.Columns.Contains("status"))
            {
                dataGridView1.Columns.Add("status", "Status");
            }

            // Lista para armazenar números válidos
            List<(string nome, string numero)> numerosValidos = new List<(string, string)>();

            using (HttpClient client = new HttpClient())
            {
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    var row = dataGridView1.Rows[i];
                    if (row.IsNewRow) continue;

                    string nome = row.Cells[0].Value?.ToString();    // Coluna 0 = Nome
                    string numero = row.Cells[1].Value?.ToString();  // Coluna 1 = Número


                    if (!string.IsNullOrWhiteSpace(numero))
                    {
                        var payload = new
                        {
                            token = token,
                            uuid = uuid,
                            number = numero
                        };

                        string json = System.Text.Json.JsonSerializer.Serialize(payload); // Usando System.Text.Json
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        try
                        {
                            var response = await client.PostAsync(endpoint, content);
                            var responseBody = await response.Content.ReadAsStringAsync();

                            // Desserializar a resposta JSON de forma segura
                            ValidaNumeroResponse resultado = null;
                            try
                            {
                                Console.WriteLine(responseBody);
                                resultado = System.Text.Json.JsonSerializer.Deserialize<ValidaNumeroResponse>(responseBody);
                            }
                            catch (System.Text.Json.JsonException ex)
                            {
                                MessageBox.Show("Erro ao desserializar resposta: " + ex.Message);
                            }

                            // Verifica o campo "valid" na resposta
                            if (response.IsSuccessStatusCode && resultado != null && resultado.valid)
                            {
                                row.Cells["status"].Value = "Válido";
                                // Adiciona os números válidos à lista
                                numerosValidos.Add((nome, numero));
                            }
                            else
                            {
                                row.Cells["status"].Value = "Inválido";
                            }
                        }
                        catch (Exception ex)
                        {
                            row.Cells["status"].Value = "Erro";
                            MessageBox.Show("Erro ao verificar número: " + ex.Message);
                        }
                    }
                }

                // Após a validação, cria a planilha apenas com os números válidos
                if (numerosValidos.Any())
                {
                    // Cria o arquivo Excel
                    var workbook = new XLWorkbook();
                    var worksheet = workbook.AddWorksheet("Valid Numbers");

                    // Adiciona o cabeçalho
                    worksheet.Cell(1, 1).Value = "Nome";
                    worksheet.Cell(1, 2).Value = "Número";
                    

                    // Preenche a planilha com os dados válidos
                    for (int i = 0; i < numerosValidos.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = numerosValidos[i].nome;
                        worksheet.Cell(i + 2, 2).Value = numerosValidos[i].numero;
                    }

                    // Salva o arquivo na área de trabalho
                    worksheet.Row(1).Delete();
                    string caminho = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "NumerosValidos.xlsx");
                    
                    workbook.SaveAs(caminho);

                    // Notifica o usuário
                    MessageBox.Show($"Validação finalizada. Planilha salva em: {caminho}");
                }
                else
                {
                    MessageBox.Show("Nenhum número válido encontrado.");
                }
            }
        }






        public class ValidaNumeroResponse
        {
            public bool valid { get; set; }
        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }
    }
}
