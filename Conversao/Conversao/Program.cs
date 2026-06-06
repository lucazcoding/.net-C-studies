using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversao
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Conversao implicita

            //A variavel que recebe o valor suporta a quantidade de dados
            //ex : Armazenar uma variável do tipo byte que vai de 0 a 255 em um long
            //que vai até bilhões de números obviamente vai ser válido com isso eu pego o valor de byte
            // e transformo para long
            //byte numExemplo = 200; // 0 a 255
            //long exemplo = numExemplo; // 0 a bilhões...

            //byte num1 = 100;// 0 a 255
            //ushort num2; //0 a 65.535

            //float num3 = 1250.54f;

            //double num4 = num3;

            //num3 = num1;
            //num2 = num1;

            //int numero = 'C';

            //Console.WriteLine(numero);
            #endregion

            #region Conversao explicita
            //Nesta conversão fazemos ao contrário armazenamos
            // a varíável a outra que possa não ter espaço suficiente
            // e que pode ocorrer a perda de dados
            // nisso o sistema nos bloqueia de fazer porem utilizamos
            // um codigo especial para que tenha permissao de tentar executar isso

            //neste caso ocorre erro pois o sistema nos impede que façamos isso, pois ele sabe que pode ocorrer perda de dados
            //ushort num1ex = 100;// 0 a 65.535
            //byte num2ex = num1ex;// 0 a 255;
            // para forçar que isso aconteça e nao de errado faremos um cast dessa forma forçamos esse valor a variável e o sistema nao bloqueia.
            //ushort num1 = 255; // se o valor atribuido estiver dentro de byte printará sem perda nenhuma
            //byte num2 = (byte)num1;
            //Console.WriteLine(num2);
            //ushort num3 = 256;//se o valor estiver fora da abrangencia da váriavel ex:256 pois byte abrange 0 a 255, ocorrerá a perda de dados.
            //byte num4 = (byte)num3;
            //Console.WriteLine(num4);



            //float num5 = 2500.786f;//casas decimas nao sao suportadas em int.
            //int num6 = (int)num5;// ocorrera perda de dados .786
            //Console.WriteLine(num6);

            //char letra = (char)97;
            //Console.WriteLine(letra);


            #endregion

            #region Metodo Parse()
            //Console.WriteLine("Digite o nome do vendedor");
            //string nome = Console.ReadLine();

            //Console.WriteLine("Código da peça: ");
            //string codigo = Console.ReadLine();

            //Console.WriteLine("Preço: ");
            //string preço = Console.ReadLine();
            //double.Parse(preço);

            //Console.WriteLine("Qtd vendidas: ");
            //string qtd = Console.ReadLine();
            //int.Parse(qtd);

            //double valorTotal = (double)(double.Parse(preço)* int.Parse(qtd));

            //double comissão = valorTotal * 0.05;

            //Console.WriteLine($"Sua comissão é de {comissão:2C} R$");

            //float num3 = float.Parse("990,40");
            #endregion

            #region Metodo Convert
            //string texto = Convert.ToString(2500);

            //double num1 = Convert.ToDouble(true);

            //int num2 = Convert.ToInt32('C');

            //Console.WriteLine(num2);
            #endregion


        }
    }
}
