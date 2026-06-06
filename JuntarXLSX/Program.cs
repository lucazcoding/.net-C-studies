using System;
using System.IO;
using ClosedXML.Excel;

class Program
{
    static void Main()
    {
        // Caminhos completos dos arquivos
        string file1 = @"C:\CursoC#\JuntarXLSX\Arquivo1.xlsx";
        string file2 = @"C:\CursoC#\JuntarXLSX\Arquivo2.xlsx";
        string outputFile = @"C:\CursoC#\JuntarXLSX\ArquivoUnido.xlsx";

        // Verifica se os arquivos existem antes de prosseguir
        if (!File.Exists(file1))
        {
            Console.WriteLine($"Erro: O arquivo '{file1}' não foi encontrado.");
            return;
        }
        if (!File.Exists(file2))
        {
            Console.WriteLine($"Erro: O arquivo '{file2}' não foi encontrado.");
            return;
        }

        try
        {
            MergeExcelFiles(file1, file2, outputFile);
            Console.WriteLine("Arquivos mesclados com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao mesclar arquivos: {ex.Message}");
        }
    }

    static void MergeExcelFiles(string file1, string file2, string outputFile)
    {
        using (var workbook1 = new XLWorkbook(file1))
        using (var workbook2 = new XLWorkbook(file2))
        using (var mergedWorkbook = new XLWorkbook())
        {
            // Copia todas as planilhas do primeiro arquivo
            foreach (var sheet in workbook1.Worksheets)
            {
                sheet.CopyTo(mergedWorkbook, sheet.Name);
            }

            // Copia todas as planilhas do segundo arquivo
            foreach (var sheet in workbook2.Worksheets)
            {
                string newSheetName = sheet.Name;

                // Evita duplicação de nomes de planilhas
                int count = 1;
                while (mergedWorkbook.Worksheets.Contains(newSheetName))
                {
                    newSheetName = $"{sheet.Name}_{count}";
                    count++;
                }

                sheet.CopyTo(mergedWorkbook, newSheetName);
            }

            // Salva o novo arquivo unido
            mergedWorkbook.SaveAs(outputFile);
        }
    }
}
