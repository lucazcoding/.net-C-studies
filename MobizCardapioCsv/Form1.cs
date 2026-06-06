using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MobizCardapioCsv
{
    public partial class Form1 : Form
    {
        private string inputFilePath;              // Caminho do arquivo importado
        private DataTable dtTransformado;          // DataTable transformado (modelo com dados atualizados)
        private DataTable dtImportado;             // DataTable com os dados importados do CSV

        public Form1()
        {
            InitializeComponent();
        }

        // Botão Importar: Carrega o CSV original e exibe no dataGridView1
        private void btnImportar_Click(object sender, EventArgs e)
        {

        }

        // Botão Transformar: Lê o modelo CSV, cria o DataTable transformado e, linha a linha, substitui
        // o valor da coluna CATEGORIA pelo valor correspondente da coluna "Categoria" do CSV importado.


        // Método auxiliar para carregar um CSV em um DataGridView (não utilizado diretamente aqui)


        // Botão Baixar: Salva o DataTable transformado em um novo arquivo CSV
        private void btnBaixar_Click(object sender, EventArgs e)
        {
            if (dtTransformado == null || dtTransformado.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum dado para salvar. Execute a transformação primeiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string outputFilePath = Path.Combine(Path.GetDirectoryName(inputFilePath), "CSV_Transformado.csv");

            try
            {
                using (StreamWriter sw = new StreamWriter(outputFilePath))
                {
                    // Escreve o cabeçalho
                    var columnNames = dtTransformado.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
                    sw.WriteLine(string.Join(";", columnNames));

                    // Escreve as linhas do DataTable transformado
                    foreach (DataRow row in dtTransformado.Rows)
                    {
                        var values = row.ItemArray.Select(v => v.ToString());
                        sw.WriteLine(string.Join(";", values));
                    }
                }

                MessageBox.Show($"Arquivo transformado salvo em: {outputFilePath}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar arquivo: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_TRANSFORMARMODELO_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Arquivos CSV (*.csv)|*.csv";
                openFileDialog.Title = "Selecione o arquivo modelo CSV";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    DataTable dtArquivo = new DataTable();

                    try
                    {
                        using (StreamReader sr = new StreamReader(filePath))
                        {
                            string delimiter = ",";
                            string firstLine = sr.ReadLine();
                            if (firstLine != null)
                            {
                                if (firstLine.Contains(";") && !firstLine.Contains(","))
                                    delimiter = ";";
                                var colunas = firstLine.Split(new string[] { delimiter }, StringSplitOptions.None);
                                for (int i = 0; i < colunas.Length; i++)
                                {
                                    dtArquivo.Columns.Add("Col" + i);
                                }
                            }

                            while (!sr.EndOfStream)
                            {
                                string line = sr.ReadLine();
                                if (string.IsNullOrWhiteSpace(line))
                                    continue;
                                var values = line.Split(new string[] { delimiter }, StringSplitOptions.None);
                                dtArquivo.Rows.Add(values);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao ler o arquivo CSV: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DataTable dtTransformado = new DataTable();
                    dtTransformado.Columns.Add("CODIGO");
                    dtTransformado.Columns.Add("EAN");
                    dtTransformado.Columns.Add("DESCRICAO");
                    dtTransformado.Columns.Add("PRECO");
                    dtTransformado.Columns.Add("CATEGORIA");
                    dtTransformado.Columns.Add("COD_CATEGORA");

                    int codigo = 1;

                    for (int i = 1; i < dtArquivo.Rows.Count; i++) // Começa de 1 para ignorar a primeira linha
                    {
                        DataRow row = dtArquivo.Rows[i];
                        DataRow newRow = dtTransformado.NewRow();

                        newRow["CODIGO"] = codigo.ToString();
                        newRow["EAN"] = codigo.ToString();
                        newRow["DESCRICAO"] = row.Table.Columns.Count > 8 ? row[8].ToString().Trim() : "";

                        string preco = row.Table.Columns.Count > 17 ? row[17].ToString().Trim() : "";
                        if (string.IsNullOrWhiteSpace(preco))
                            preco = "0";
                        newRow["PRECO"] = preco;

                        newRow["CATEGORIA"] = "ACESSORIOS"; // Força "ACESSORIOS" como categoria fixa
                        newRow["COD_CATEGORA"] = "1";

                        dtTransformado.Rows.Add(newRow);
                        codigo++;
                    }

                    dtTransformado = RemoverDuplicatas(dtTransformado);

                    dataGridView2.DataSource = dtTransformado;
                    MessageBox.Show("Transformação concluída!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }

        private DataTable RemoverDuplicatas(DataTable dt)
        {
            var distinctRows = dt.AsEnumerable()
                .GroupBy(row => row["DESCRICAO"].ToString().Trim())
                .Select(g => g.First())
                .CopyToDataTable();
            return distinctRows;
        }

        private void btnImportarModelo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Arquivos CSV (*.csv)|*.csv";
                openFileDialog.Title = "Selecione um arquivo CSV";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    dtImportado = new DataTable();

                    try
                    {
                        using (StreamReader sr = new StreamReader(filePath))
                        {
                            bool isHeader = true;
                            string delimiter = ",";

                            while (!sr.EndOfStream)
                            {
                                var line = sr.ReadLine();
                                if (line.Contains(";") && !line.Contains(","))
                                    delimiter = ";";

                                var values = line.Split(new string[] { delimiter }, StringSplitOptions.None);

                                // Adiciona as colunas apenas na primeira linha (cabeçalho)
                                if (isHeader)
                                {
                                    foreach (var col in values)
                                    {
                                        dtImportado.Columns.Add(col.Trim());
                                    }
                                    isHeader = false;
                                }
                                else
                                {
                                    // Adiciona as linhas de dados
                                    dtImportado.Rows.Add(values);
                                }
                            }
                        }

                        dataGridView1.DataSource = dtImportado;
                        MessageBox.Show("Modelo importado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao ler o arquivo CSV: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Método para transformar o arquivo CSV fora do padrão para um modelo novo
        private void btnTransformarArquivopraModeloImportado_Click(object sender, EventArgs e)
        {
            if (dtImportado == null || dtImportado.Rows.Count == 0)
            {
                MessageBox.Show("Por favor, importe o modelo primeiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Arquivos CSV (*.csv)|*.csv";
                openFileDialog.Title = "Selecione um arquivo CSV para transformação";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string arquivoParaTransformar = openFileDialog.FileName;
                    DataTable dtNovo = new DataTable();

                    try
                    {
                        using (StreamReader sr = new StreamReader(arquivoParaTransformar))
                        {
                            bool isHeader = true;
                            string delimiter = ",";

                            while (!sr.EndOfStream)
                            {
                                var line = sr.ReadLine();
                                if (line.Contains(";") && !line.Contains(","))
                                    delimiter = ";";

                                var values = line.Split(new string[] { delimiter }, StringSplitOptions.None);

                                // Adiciona as colunas de forma flexível, sem validação específica
                                if (isHeader)
                                {
                                    foreach (var col in values)
                                    {
                                        dtNovo.Columns.Add(col.Trim());
                                    }
                                    isHeader = false;
                                }
                                else
                                {
                                    // Adiciona as linhas de dados
                                    dtNovo.Rows.Add(values);
                                }
                            }
                        }

                        // Criação de um novo DataTable com um modelo simples de 3 colunas, sem dependência de colunas específicas
                        dtTransformado = new DataTable();
                        dtTransformado.Columns.Add("CODIGO");
                        dtTransformado.Columns.Add("DESCRICAO");
                        dtTransformado.Columns.Add("PRECO");

                        foreach (DataRow row in dtNovo.Rows)
                        {
                            DataRow newRow = dtTransformado.NewRow();

                            // Atribuindo valores de forma flexível
                            newRow["CODIGO"] = Guid.NewGuid().ToString().Substring(0, 6); // Gerando um código único
                            newRow["DESCRICAO"] = row.ItemArray.Length > 0 ? row[0].ToString() : ""; // Primeira coluna é "DESCRICAO"
                            newRow["PRECO"] = row.ItemArray.Length > 1 ? row[1].ToString() : "0"; // Segunda coluna é "PRECO" (se disponível)

                            dtTransformado.Rows.Add(newRow);
                        }

                        dataGridView2.DataSource = dtTransformado;
                        MessageBox.Show("Transformação concluída!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao ler o arquivo CSV: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

    }
}