using System.Drawing;
using System.Windows.Forms;
using System;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;
using System.Collections.Generic;
using System.Runtime.InteropServices;


namespace CalcMobiz5._0
{
    public partial class Form1 : Form
    {
        public static int ValorTotal { get; set; }
        public static bool SelecionouTEFGratis { get; set; }

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;
        
        [DllImportAttribute("user32.dll")]

        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]

        public static extern bool ReleaseCapture();

        public Form1()
        {
            InitializeComponent();
        }



        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AtualizarValorTotal()
        {
            lblTotal.Text = "R$ " + ValorTotal.ToString() + ",00";
        }

        private void AtualizarQuantidade(Label qtdLabel, int valorUnidade, bool isIncremento)
        {
            int quantidade = Convert.ToInt32(qtdLabel.Text);

            // Atualiza a fonte dependendo da quantidade
            qtdLabel.Font = quantidade > 9
                ? new Font("Engravers MT", 7.50f, FontStyle.Bold)
                : new Font("Engravers MT", 14.25f, FontStyle.Bold);

            // Ajusta o total corretamente somando ou subtraindo
            if (isIncremento)
                ValorTotal += valorUnidade;
            else
                ValorTotal -= valorUnidade;

            AtualizarValorTotal();
        }

        private void Incrementar(Label qtdLabel, int valorUnidade)
        {
            qtdLabel.Text = (Convert.ToInt32(qtdLabel.Text) + 1).ToString();
            AtualizarQuantidade(qtdLabel, valorUnidade, true);
        }

        private void Decrementar(Label qtdLabel, int valorUnidade)
        {
            int quantidade = Convert.ToInt32(qtdLabel.Text);
            if (quantidade > 0)
            {
                qtdLabel.Text = (quantidade - 1).ToString();
                AtualizarQuantidade(qtdLabel, valorUnidade, false);
            }
        }

        private void maislbl1_Click(object sender, EventArgs e) => Incrementar(qtdlbl1, 29);
        private void menoslbl1_Click(object sender, EventArgs e) => Decrementar(qtdlbl1, 29);
        private void maislbl2_Click(object sender, EventArgs e) => Incrementar(qtdlbl2, 10);
        private void menoslbl2_Click(object sender, EventArgs e) => Decrementar(qtdlbl2, 10);
        private void maislbl3_Click(object sender, EventArgs e) => Incrementar(qtdlbl3, 20);
        private void menoslbl3_Click(object sender, EventArgs e) => Decrementar(qtdlbl3, 20);
        private void maislbl4_Click(object sender, EventArgs e) => Incrementar(qtdlbl4, 49);
        private void menoslbl4_Click(object sender, EventArgs e) => Decrementar(qtdlbl4, 49);
        private void maislbl5_Click(object sender, EventArgs e) => Incrementar(qtdlbl5, 30);
        private void menoslbl5_Click(object sender, EventArgs e) => Decrementar(qtdlbl5, 30);
        private void maislbl6_Click(object sender, EventArgs e) => Incrementar(qtdlbl6, 20);
        private void menoslbl6_Click(object sender, EventArgs e) => Decrementar(qtdlbl6, 20);
        private void maislbl7_Click(object sender, EventArgs e) => Incrementar(qtdlbl7, 20);
        private void menoslbl7_Click(object sender, EventArgs e) => Decrementar(qtdlbl7, 20);
        private void maislbl8_Click(object sender, EventArgs e) => Incrementar(qtdlbl8, 20);
        private void menoslbl8_Click(object sender, EventArgs e) => Decrementar(qtdlbl8, 20);
        private void maislbl9_Click(object sender, EventArgs e) => Incrementar(qtdlbl9, 49);
        private void menoslbl9_Click(object sender, EventArgs e) => Decrementar(qtdlbl9, 49);
        private void maislbl10_Click(object sender, EventArgs e) => Incrementar(qtdlbl10, 49);
        private void menoslbl10_Click(object sender, EventArgs e) => Decrementar(qtdlbl10, 49);
        private void maislbl11_Click(object sender, EventArgs e) => Incrementar(qtdlbl11, 29);
        private void menoslbl11_Click(object sender, EventArgs e) => Decrementar(qtdlbl11, 29);
        private void maislbl12_Click(object sender, EventArgs e) => Incrementar(qtdlbl12, 29);
        private void menoslbl12_Click(object sender, EventArgs e) => Decrementar(qtdlbl12, 29);
        private void maislbl13_Click(object sender, EventArgs e) => Incrementar(qtdlbl13, 20);
        private void menoslbl13_Click(object sender, EventArgs e) => Decrementar(qtdlbl13, 20);
        private void maislbl14_Click(object sender, EventArgs e) => Incrementar(qtdlbl14, 49);
        private void menoslbl14_Click(object sender, EventArgs e) => Decrementar(qtdlbl14, 49);
        private void maislbl15_Click(object sender, EventArgs e) => Incrementar(qtdlbl15, 10);
        private void menoslbl15_Click(object sender, EventArgs e) => Decrementar(qtdlbl15, 10);
        private void maislbl16_Click(object sender, EventArgs e) => Incrementar(qtdlbl16, 349);
        private void menoslbl16_Click(object sender, EventArgs e) => Decrementar(qtdlbl16, 349);

        

        private void siticoneCheckBox1_MouseClick(object sender, MouseEventArgs e)
        {
            SelecionouTEFGratis = true;
        }

        private bool isUpdating = false; // Variável para evitar loops


        private int valorAnterior = 0;

        private void checkBoxPRO_CheckedChanged(object sender, SiticoneNetFrameworkUI.SiticoneCheckBox.CheckedChangedEventArgs e)
        {
            if (isUpdating) return;

            isUpdating = true;

            // Subtrai o valor anterior antes de somar o novo
            ValorTotal -= valorAnterior;

            if (checkBoxPRO.Checked)
            {
                ValorTotal += 497;
                valorAnterior = 497;
                checkBoxIDEAL.Checked = false;
                checkBoxSTART.Checked = false;
            }
            else
            {
                valorAnterior = 0;
            }

            AtualizarValorTotal();
            isUpdating = false;
        }

        private void checkBoxIDEAL_CheckedChanged(object sender, SiticoneNetFrameworkUI.SiticoneCheckBox.CheckedChangedEventArgs e)
        {
            if (isUpdating) return;

            isUpdating = true;

            // Subtrai o valor anterior antes de somar o novo
            ValorTotal -= valorAnterior;

            if (checkBoxIDEAL.Checked)
            {
                ValorTotal += 298;
                valorAnterior = 298;
                checkBoxPRO.Checked = false;
                checkBoxSTART.Checked = false;
            }
            else
            {
                valorAnterior = 0;
            }

            AtualizarValorTotal();
            isUpdating = false;
        }

        private void checkBoxSTART_CheckedChanged(object sender, SiticoneNetFrameworkUI.SiticoneCheckBox.CheckedChangedEventArgs e)
        {
            if (isUpdating) return;

            isUpdating = true;

            // Subtrai o valor anterior antes de somar o novo
            ValorTotal -= valorAnterior;

            if (checkBoxSTART.Checked)
            {
                ValorTotal += 189;
                valorAnterior = 189;
                checkBoxPRO.Checked = false;
                checkBoxIDEAL.Checked = false;
            }
            else
            {
                valorAnterior = 0;
            }

            AtualizarValorTotal();
            isUpdating = false;
        }

        private void buttonGerar_Click(object sender, EventArgs e)
        {
            // Criar uma caixa de diálogo para pedir os dados do cliente
            string nome = Microsoft.VisualBasic.Interaction.InputBox("NOME DO CLIENTE:", "DADOS DE ASSINATURA");
            string cpfCnpj = Microsoft.VisualBasic.Interaction.InputBox("CPF / CNPJ DO CLIENTE:", "DADOS DE ASSINATURA");
            string contato = Microsoft.VisualBasic.Interaction.InputBox("CONTATO / E-MAIL DO CLIENTE:", "DADOS DE ASSINATURA");
            string dataHoraCompra = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            string dataAtual = DateTime.Now.Date.ToString("dd_MM_yyyy");


            // Caixa de diálogo para selecionar o caminho e nome do arquivo PDF
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Arquivos PDF|*.pdf",
                Title = "Salvar Plano de Assinatura",
                FileName = $"PlanoDeAssinatura_{nome}_{dataAtual}.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                // Criar o PDF
                using (PdfWriter writer = new PdfWriter(filePath))
                {
                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        Document document = new Document(pdf);

                        // Título do PDF
                        document.Add(new Paragraph("Plano de Assinatura")
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetFontSize(20));
                        document.Add(new Paragraph("--------------------------------------"));
                        // Dados do cliente
                        document.Add(new Paragraph("Nome: " + nome));
                        document.Add(new Paragraph("CPF/CNPJ: " + cpfCnpj));
                        document.Add(new Paragraph("Contato/Email: " + contato));
                        document.Add(new Paragraph("Data e Hora da Compra: " + dataHoraCompra));
                        document.Add(new Paragraph("Valor Total: R$ " + ValorTotal.ToString() + ",00"));
                        document.Add(new Paragraph("--------------------------------------"));
                        // Adicionar detalhes do plano selecionado
                        document.Add(new Paragraph("Detalhes do Plano:"));

                        // Adicionar planos selecionados
                        if (checkBoxPRO.Checked)
                            document.Add(new Paragraph("- PLANO PRO: R$ 497,00"));
                        if (checkBoxIDEAL.Checked)
                            document.Add(new Paragraph("- PLANO IDEAL: R$ 298,00"));
                        if (checkBoxSTART.Checked)
                            document.Add(new Paragraph("- PLANO START: R$ 189,00"));

                        // Itens selecionados
                        
                        document.Add(new Paragraph("--------------------------------------"));
                        document.Add(new Paragraph("ADCIONAIS/TOTEM:"));
                        // Verificar e adicionar os produtos com base nas quantidades
                        if (Convert.ToInt32(qtdlbl1.Text) > 0)
                            document.Add(new Paragraph("PDV Frente de Caixa: " + qtdlbl1.Text + " unidades R$ 29,00"));
                        if (Convert.ToInt32(qtdlbl2.Text) > 0)
                            document.Add(new Paragraph("Usuário: " + qtdlbl2.Text + " unidades R$ 10,00"));
                        if (Convert.ToInt32(qtdlbl3.Text) > 0)
                            document.Add(new Paragraph("Relatório Dinâmico: " + qtdlbl3.Text + " unidades R$ 20,00"));
                        if (Convert.ToInt32(qtdlbl4.Text) > 0)
                            document.Add(new Paragraph("Produção: " + qtdlbl4.Text + " unidades R$ 49,00"));
                        if (Convert.ToInt32(qtdlbl5.Text) > 0)
                            document.Add(new Paragraph("Hub Delivery: " + qtdlbl5.Text + " unidades R$ 30,00"));
                        if (Convert.ToInt32(qtdlbl6.Text) > 0)
                            document.Add(new Paragraph("Estoque em Grade: " + qtdlbl6.Text + " unidades R$ 20,00"));
                        if (Convert.ToInt32(qtdlbl7.Text) > 0)
                            document.Add(new Paragraph("Delivery: " + qtdlbl7.Text + " unidades R$ 20,00"));
                        if (Convert.ToInt32(qtdlbl8.Text) > 0)
                            document.Add(new Paragraph("Controle de Mesas: " + qtdlbl8.Text + " unidades R$ 20,00"));
                        if (Convert.ToInt32(qtdlbl9.Text) > 0)
                            document.Add(new Paragraph("Cardápio Digital Smart: " + qtdlbl9.Text + " unidades R$ 49,00"));
                        if (Convert.ToInt32(qtdlbl10.Text) > 0)
                            document.Add(new Paragraph("Notas Fiscais Ilimitadas: " + qtdlbl10.Text + " unidades R$ 49,00"));
                        if (Convert.ToInt32(qtdlbl11.Text) > 0)
                            document.Add(new Paragraph("Facilita NFE: " + qtdlbl11.Text + " unidades R$ 29,00"));
                        if (Convert.ToInt32(qtdlbl12.Text) > 0)
                            document.Add(new Paragraph("Painel de Senha: " + qtdlbl12.Text + " unidades R$ 29,00"));
                        if (Convert.ToInt32(qtdlbl13.Text) > 0)
                            document.Add(new Paragraph("Conciliação Bancária: " + qtdlbl13.Text + " unidades R$ 20,00"));
                        if (Convert.ToInt32(qtdlbl14.Text) > 0)
                            document.Add(new Paragraph("Smart Tef (Pós Movel): " + qtdlbl14.Text + " unidades R$ 49,00"));
                        if (Convert.ToInt32(qtdlbl15.Text) > 0)
                            document.Add(new Paragraph("Contrato de Cartões e Outros: " + qtdlbl15.Text + " unidades R$ 10,00"));
                        if (Convert.ToInt32(qtdlbl16.Text) > 0)
                            document.Add(new Paragraph("Terminal AutoAtendimento: " + qtdlbl16.Text + " unidades R$ 349,00"));

                        // Verificar se o TEF Grátis foi selecionado e adicionar
                        if (SelecionouTEFGratis)
                        {
                            document.Add(new Paragraph("TEF Grátis: 1 unidade R$ 0,00"));
                        }
                        document.Add(new Paragraph("--------------------------------------"));

                        // Finalizar o documento
                        document.Close();
                    }
                }

                // Avisar ao usuário que o PDF foi gerado
                MessageBox.Show("Plano de Assinatura gerado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnResetar_Click(object sender, EventArgs e)
        {
            // Resetar as quantidades de todos os itens
            qtdlbl1.Text = "0";
            qtdlbl2.Text = "0";
            qtdlbl3.Text = "0";
            qtdlbl4.Text = "0";
            qtdlbl5.Text = "0";
            qtdlbl6.Text = "0";
            qtdlbl7.Text = "0";
            qtdlbl8.Text = "0";
            qtdlbl9.Text = "0";
            qtdlbl10.Text = "0";
            qtdlbl11.Text = "0";
            qtdlbl12.Text = "0";
            qtdlbl13.Text = "0";
            qtdlbl14.Text = "0";
            qtdlbl15.Text = "0";
            qtdlbl16.Text = "0";

            // Alterar o tamanho da fonte dependendo do valor
            Label[] labels = { qtdlbl1, qtdlbl2, qtdlbl3, qtdlbl4, qtdlbl5, qtdlbl6, qtdlbl7, qtdlbl8,
                       qtdlbl9, qtdlbl10, qtdlbl11, qtdlbl12, qtdlbl13, qtdlbl14, qtdlbl15, qtdlbl16 };

            foreach (var lbl in labels)
            {
                int quantidade = int.TryParse(lbl.Text, out int q) ? q : 0;
                lbl.Font = quantidade > 9
                    ? new Font("Engravers MT", 7.50f, FontStyle.Bold)
                    : new Font("Engravers MT", 14.25f, FontStyle.Bold);
            }

            // Resetar as opções dos planos
            checkBoxPRO.Checked = false;
            checkBoxIDEAL.Checked = false;
            checkBoxSTART.Checked = false;

            // Resetar a flag TEF grátis
            SelecionouTEFGratis = false;
            siticoneCheckBox1.Checked = false;

            // Resetar o valor total
            ValorTotal = 0;
            AtualizarValorTotal();
        }


        private void AdjustControlSizeAndPosition(ControlCollection controls, float scaleX, float scaleY)
        {
            //foreach (Control control in controls)
            //{
            //    // Ajusta a posição do controle
            //    control.Location = new Point((int)(control.Location.X * scaleX), (int)(control.Location.Y * scaleY));

            //    // Ajusta o tamanho do controle
            //    control.Size = new Size((int)(control.Width * scaleX), (int)(control.Height * scaleY));
            //}
        }
        private List<Guna.UI2.WinForms.Guna2CustomGradientPanel> guna2CustomGradientPanels;
        private void AdjustControlsForResolution()
        {
            //int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            //int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            //// Resolução base para o ajuste (1366x768)
            //int baseWidth = 1366;
            //int baseHeight = 768;

            //// Calcula os fatores de escala
            //float scaleX = (float)screenWidth / baseWidth;
            //float scaleY = (float)screenHeight / baseHeight;

            //// Ajusta o tamanho do formulário
            //this.Size = new Size((int)(baseWidth * scaleX), (int)(baseHeight * scaleY));

            // Ajusta a posição e tamanho de todos os controles no formulário
            //AdjustControlSizeAndPosition(this.Controls, scaleX, scaleY);

            // Ajusta o tamanho dos Guna2CustomGradientPanel
            //AdjustControlSizeAndPosition(guna2CustomGradientPanels, scaleX, scaleY);
        }

        

        // Inicie os painéis Guna2CustomGradientPanel
       

        private void InitializePanels()
        {
            guna2CustomGradientPanels = new List<Guna.UI2.WinForms.Guna2CustomGradientPanel>
    {
        guna2CustomGradientPanel1,
        guna2CustomGradientPanel2,
        guna2CustomGradientPanel3,
        guna2CustomGradientPanel4,
        guna2CustomGradientPanel5,
        guna2CustomGradientPanel6,
        guna2CustomGradientPanel7,
        guna2CustomGradientPanel8
    };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //string Width  = Screen.PrimaryScreen.Bounds.Width.ToString();
            //string Height = Screen.PrimaryScreen.Bounds.Height.ToString();
            //lblTotal.Text = Width + "x" + Height;
            //if(Width == "1366" && Height == "768")
            //{
            //    this.Size = new Size(1366, 768);
            //}
            //else
            //{
            //    this.Size = new Size(1920, 1080);
            //};  

        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) {

                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            
            }
        }
    }

}



