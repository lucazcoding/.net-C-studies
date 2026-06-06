using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Channels;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ColecoesArrayMatrizVetor
{
    class Program
    {

        static void Main(string[] args)
        {
            #region Array unidimensional(Vetores)

            //int[] numeros = new int[5];// array unimidensional // declarando vetor de numeros inteiros
            //numeros[0] = 21;
            //numeros[1] = 20;
            //numeros[2] = 34;
            //numeros[3] = 39;
            //numeros[4] = 52;

            //string[] nome = new string[30];
            //nome[0] = "matheus";

            //Console.WriteLine(nome[0][3]);

            //object[] nomes = {
            //    "Lucas",1,
            //    "Pedro",2,
            //    "Luan",3
            //};

            //Console.WriteLine(nomes[1]);




            //numeros[5] = 20; // retornará erro pois está fora do índice do vetor(matriz) o vetor so tem 5 posições ou seja do 0 ao 4 (0,1,2,3,4);
            // o erro só é mostrado após a compilação
            //Console.WriteLine(numeros);// retornou System.int32[] ou seja um tipo inteiro que armazena 32 bits dentro de um vetor 4 bytes . 8 = 32 bits
            // 1 byte = 8 bits.
            #endregion

            #region Matriz (array bidimensional)


            int[,] numeros = new int[2, 3];
            numeros[0, 0] = 20;
            numeros[0, 1] = 20;
            numeros[0, 2] = 30;

            numeros[1, 0] = 40;
            numeros[1, 1] = 50;
            numeros[1, 2] = 60;


            Console.Write("[" + numeros[0, 0] + "]");
            Console.Write("[" + numeros[0, 1] + "]");
            Console.Write("[" + numeros[0, 2] + "]");
            Console.WriteLine();
            Console.Write("[" + numeros[1, 0] + "]");
            Console.Write("[" + numeros[1, 1] + "]");
            Console.Write("[" + numeros[1, 2] + "]");

            string[,] nomes =
            {
                {"Lucas","Daniel","Arthur" },
                {"Ricado","Danilo","Fernanda" }
            };

            Console.WriteLine("\n" + nomes[0, 1]);



            #endregion

   










        }
    }
}
    #region e o pix?


            //    string[,] numeros = new string[6, 6];// 2 linhas e 3 colunas
            //                                         //linha 1 //colunas
            //    numeros[0, 0] = ".";
            //    numeros[0, 1] = ".";
            //    numeros[0, 2] = ".";
            //    numeros[0, 3] = " ";
            //    numeros[0, 4] = " ";
            //    numeros[0, 5] = ".";
            //    //linha 2 //colunas
            //    numeros[1, 0] = " ";
            //    numeros[1, 1] = ".";
            //    numeros[1, 2] = " ";
            //    numeros[1, 3] = ".";
            //    numeros[1, 4] = " ";
            //    numeros[1, 5] = " ";


            //    numeros[2, 0] = ".";
            //    numeros[2, 1] = ".";
            //    numeros[2, 2] = ".";
            //    numeros[2, 3] = " ";
            //    numeros[2, 4] = " ";
            //    numeros[2, 5] = ".";

            //    numeros[3, 0] = " ";
            //    numeros[3, 1] = " ";
            //    numeros[3, 2] = ".";
            //    numeros[3, 3] = " ";
            //    numeros[3, 4] = " ";
            //    numeros[3, 5] = " ";


            //    numeros[4, 0] = ".";
            //    numeros[4, 1] = " ";
            //    numeros[4, 2] = " ";
            //    numeros[4, 3] = " ";
            //    numeros[4, 4] = " ";
            //    numeros[4, 5] = ".";

            //    numeros[5, 0] = " ";
            //    numeros[5, 1] = ".";
            //    numeros[5, 2] = " ";
            //    numeros[5, 3] = ".";
            //    numeros[5, 4] = " ";
            //    numeros[5, 5] = " ";

            //    Console.WriteLine("E o pix?");

            //    Console.Write(numeros[0, 0]);
            //    Console.Write(numeros[0, 1]);
            //    Console.Write(numeros[0, 2]);
            //    Console.Write(numeros[0, 3]);
            //    Console.Write(numeros[0, 4]);
            //    Console.Write(numeros[0, 5]);

            //    Console.Write(numeros[1, 0]);
            //    Console.Write(numeros[1, 1]);
            //    Console.Write(numeros[1, 2]);
            //    Console.Write(numeros[1, 3]);
            //    Console.Write(numeros[1, 4]);
            //    Console.Write(numeros[1, 5]);

            //    Console.WriteLine();

            //    Console.Write(numeros[2, 0]);
            //    Console.Write(numeros[2, 1]);
            //    Console.Write(numeros[2, 2]);
            //    Console.Write(numeros[2, 3]);
            //    Console.Write(numeros[2, 4]);
            //    Console.Write(numeros[2, 5]);

            //    Console.Write(numeros[3, 0]);
            //    Console.Write(numeros[3, 1]);
            //    Console.Write(numeros[3, 2]);
            //    Console.Write(numeros[3, 3]);
            //    Console.Write(numeros[3, 4]);
            //    Console.Write(numeros[3, 5]);

            //    Console.WriteLine();

            //    Console.Write(numeros[4, 0]);
            //    Console.Write(numeros[4, 1]);
            //    Console.Write(numeros[4, 2]);
            //    Console.Write(numeros[4, 3]);
            //    Console.Write(numeros[4, 4]);
            //    Console.Write(numeros[4, 5]);

            //    Console.Write(numeros[5, 0]);
            //    Console.Write(numeros[5, 1]);
            //    Console.Write(numeros[5, 2]);
            //    Console.Write(numeros[5, 3]);
            //    Console.Write(numeros[5, 4]);
            //    Console.Write(numeros[5, 5]);



            //    Console.WriteLine();
            //
        
    #endregion
    #region Projeto codigo binário 0 a 31.
    //Console.WriteLine("Digite o num1 para fazer soma do código binário");
    //int c = int.Parse(Console.ReadLine());
    //Console.WriteLine("Digite o num2: ");
    //int y = int.Parse(Console.ReadLine());
    //if (c == 1 && y==0)
    //{
    //    Console.WriteLine(1);

    //}
    //if (c == 0 && y == 0)
    //{
    //    Console.WriteLine(0);
    //}
    //if(c==0 && y == 1)
    //{
    //    Console.WriteLine(1);
    //}
    //if(c ==1 && y == 1)
    //{
    //    Console.WriteLine(10);
    //}
    //Console.WriteLine("Digite o num1: ");
    //int c = int.Parse(Console.ReadLine());
    //Console.WriteLine("Digite o num2: ");
    //in
    //t num1 = int.Parse(Console.ReadLine());

    //int soma = num1 + c;
    //Console.WriteLine($"Numero inteiro: {soma}");
    //bool n = true;
    //while (n)
    //{
    //    Console.WriteLine($"Convertendo {soma} para Binário");
    //    Console.WriteLine("Resultado: ");
    //    Console.WriteLine(Convert.ToBoolean(soma));
    //    break;
    //}
    //Console.WriteLine("Digite o primeiro numero a ser dividido de 0 a 31: ");
    //int num1 = int.Parse(Console.ReadLine());
    //Console.WriteLine("---------------------------------------------");
    //int res = 0;
    //int resto = 0;
    //int c = 0;
    //int zero = 0;
    //int[] array = new int[5];
    //while (res != 1)
    //{

    //    Console.WriteLine($"Dividindo {num1} por 2 ficou {res = num1 / 2}");
    //    Console.WriteLine($"restou {resto = num1 % 2}");
    //    array[c] = resto;
    //    Console.WriteLine("------------------------------------------");
    //    Console.WriteLine($"Valor armazenado foi: {array[c]} na Posição {c} do Array");

    //    c++;

    //    num1 = res; // todos os quocientes
    //    if (res % 2 == 0 && res == 1)
    //    {
    //        break;
    //    }


    //}
    //Console.WriteLine($"A posição {c} do Array receberá o Menor Quociente Possível {array[c] = res}");
    //inverter(array, 5);
    //Console.WriteLine($"Código Binário: {mostrar(array,5)}");








    #endregion




