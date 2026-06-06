using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManipularString
{
    public partial class Form1 : Form
    {
        public Form1()
        {


            InitializeComponent();


        }

        private void btnExecutar_Click(object sender, EventArgs e)
        {
            #region Contains / String
            //string frase = "Na tem pão";

            //switch (frase)
            //{
            //     case string s when s.Contains("beterraba"):
            //        label1.Text = "Contém";
            //        break;
            //    default:
            //        label1.Text = "Não contem!";
            //        break;
            //}

            //float num1 = 4.30f;
            //bool res = true;

            //label1.Text = num1.ToString("C9");
            //label1.Text = res.ToString();
            #endregion

            #region ToLower / ToUpper
            //string nome = "Lucas";
            //label1.Text = nome.ToUpper();
            //label1.Text = nome.ToLower();
            #endregion

            #region IndexOf / LastIndexOf
            //string nome = "Lucas Gabriel";
            //label1.Text = nome.IndexOf("+").ToString();// se retorna -1 ta fora odo index

            //label1.Text = nome.IndexOf("a", 5).ToString();// começa a procurar a o index da string ou char a partir do index 5.
            //label1.Text = nome.IndexOf("a", 5, 8).ToString();//procura a letra dentro do index 5 até 8 caso nao apareça retorna -1
            //label1.Text = nome.LastIndexOf("a").ToString();// retorna o ultimo index da string ou char(letra) procurada
            #endregion

            #region Insert / Replace
            //string nome = "Gabriel Correia Gomes";

            ////string nomeCompleto = nome.Insert(0, "Lucas ");//insere a string na posição que for determinada no primeiro parametro

            //string nomeCompleto = nome.Replace('a', 'y');//substitui todas as letra indicada pela letra que for passada

            //string nomeSubstituido = nome.Replace(" ", "-");//substitui a string passada pela string que for passada(ex:ali na string coloquei espaço ou seja o espaço sera substituido por traço)
            //label1.Text = nomeSubstituido;
            #endregion

            #region Length / Substring

            //string nome = "Lucas Gabriel";
            //string nomenovo = "01234567891011";

            ////int qtdCaracteres = nome.Length;//retorna a quantidade de caracteres da string
            ////for(int i =0; i < qtdCaracteres ; i++) {

            ////    label1.Text += nome[i] + "\n";
            ////    MessageBox.Show(nome[i].ToString());
            ////}

            //string parte = nome.Substring(6,7);//(parametro 1)index da letra
            //                                   //de onde que voce quer começar a buscar,
            //                                   //(parametro 2)  e quantos caracteres voce quer buscar
            //                                   //a contagem de caracteres nao pode ultrapassar o tamanho da string
            //string parte2 = nome.Substring(nome.IndexOf(" "), 8);//caso eu nao saiba o index daquela letra ou caractere utilizo indexof() :D

            //label1.Text = parte;



            #endregion

            #region Split

            //string nomes = "LucasxViniciusxRuanxBiaxAuã";//x vai ser um separador logo quando
            //                                             //o split encontrar ele ele vai deletar o x 
            //                                             //e separar os nomes

            //char[] separador = { ' ','-','x'};



            //string[] resultado = nomes.Split(separador);

            //foreach (string item in resultado)
            //{
            //    label1.Text += item+" ";
            //}












            #endregion

            #region StartsWith / EndsWith

            //string nome = "Gabriel Lucas";

            ///*bool res = nome.StartsWith("gab",StringComparison.OrdinalIgnoreCase);*///retorna true se a string começa com a string passada
            //                                                                         //stringcomparison.ordinalignorecase ignora se a letra é maiuscula ou minuscula;


            //bool res = nome.EndsWith("cas", StringComparison.OrdinalIgnoreCase);//retorna true se a string termina com a string passada
            //if (res)
            //{
            //    label1.Text = "Começa com Gabriel";
            //}
            //else
            //{
            //    label1.Text = "Não começa com Gabriel";
            //}
            #endregion

            #region Trim / TrimEnd / TrimStart


            ////Metodo Trim remove espaços ou caracteres definidos tanto do começo tanto do fim da string
            ////Metodo TrimEnd remove espaços ou caracteres definidos do final da string
            ////Metodo TrimStart remove espaços ou caracteres definidos do começo da string

            //string nome = "    @@*@*@*@*@*@*@*@**@@*@*@            Lucas Gabriel    @@@*@**@*@@*@*@*@*@   ";

            //char[] ArrayDeCaracteres = { '@', '*',' ' };

            ////label1.Text = nome.Trim(ArrayDeCaracteres);
            ////label1.Text = nome.TrimEnd(ArrayDeCaracteres);
            ////label1.Text = nome.TrimStart(ArrayDeCaracteres);




            #endregion

            #region Equals / CompareTo
            //string nome = "Gabriel";

            ////switch (nome)
            ////{
            ////    case string s when s.Equals("Gabriel"):
            ////        label1.Text = "Positivo";
            ////        break;
            ////    default:        
            ////        label1.Text = "Negativo";
            ////        break;
            ////}

            ////CompareTo - Metodo que Classifica na ordem alfabetica 
            ////1 significa que vem antes da string que foi passada
            //// 0 é igual 
            ////-1 significa que vem depois da string que foi passada

            //label1.Text = nome.CompareTo("Gabriel").ToString();
            #endregion


            #region Format

            //N numeral
            //C dinheiro reais
            decimal valor = 19.95m;
            int temp = 32;
            //string s = String.Format("O valor é do produto é {0:C2} e a temperatura é {1:N2}", valor, temp);
            string lucas = $"O valor é do produto é {null} e a temperatura é {null}";
            
            
            
            //d = date // t = time //D = data por extenso // T = hora por extenso


            //string s = String.Format("Hoje é {0:D} e são {0:T}", DateTime.Now);
            //string s = $"O valor é do produto é {valor:C2} e a temperatura é {temp:N2}";

            string s = $"Data:{DateTime.Now:d}\nHora:{DateTime.Now:t}";
            label1.Text = s;





            #endregion


        }
    }
}