using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Variaveis
{
    class Program
    {
        enum Notas
        {
           
            Minimo = 10, 
            Media = 20, 
            Maxima = 30
        }

        struct Pessoa
        {
            public string nome;
            public int idade;
            public double altura;
            public char sexo;

        }

        static void Main(string[] args)
        {
            #region Variáveis declaradas
            //// Integral assinado (Positivos e negativos)
            //sbyte num1 = 10; //8 bits,-128 ... 127
            //short num2 = 20; //16 bits, -32.768 .. 32.767
            //int num3 = 30; //32, -2.147.483.648 a 2.147.483.647
            //long num4 = 40L;//64, -9.223.372.036.854.775.808 .... 9.223.372.036.854.775.807


            ////Integral sem sinal (Positivos)

            //byte num5 = 10; // 0 a 255
            //ushort num6 = 20; // 0 a (ssoma dos dois valores na forma positiva V.Inicial e V.final do seu tipo de variável assinada)
            //uint num7 = 20; // 0 a (soma dos dois valores na forma positivaV.Inicial e V.final do seu tipo de variável assinada)
            //ulong num8 = 20; // 0 a (soma dos dois valores na forma positiva V.Inicial e V.final do seu tipo de variável assinada)

            //sbyte numero;

            //numero = 100;
            //numero = 120;
            //numero = num1;
            #endregion

            #region Números reais
            //float real1 = 100.75f;
            //double real2 = 500.754;
            //decimal real3 = 75258.457m;
            #endregion

            #region Caractere
            //char letra = '\u0041';
            //char barrainvertida = '\\';
            //char literal = 'C';
            #endregion

            #region Boolean
            //bool verificar = false;
            //verificar = true;
            #endregion

            #region string
            //@ retirar os caracteres especiais
            //string texto = @"Lucas\n é lindo";
            //string textosemarroba = "Lucas \n é lindo";
            //string mensagem = null;
            //mensagem = texto;
            #endregion

            #region Var Tipo Implícito
            //var n = new[] { "ola","oi","tudobem:pedro" };
            //var y = new[] { 1, 2, 3 };
            //var x = new[] { 'c', 'h', 'a', 'r' };
            //var posicao = new[] { 0, 1, 2, 3, 4 };
            //Console.WriteLine(n[2][0]);
            #endregion

            #region Tipo Object (base para todos os tipos)
            //object obj = 100;
            //obj = "STRING";
            //obj = false;
            //obj = 'D';
            //obj = 100f;
            //obj = 2030330m;
            //obj = 10.34;
            //obj = new[] { 2, 3, 4, 5 };
            //obj = -20;
            //obj = 40;
            // nao podem ser utilizado como seu tipo específico e sim sao tratados como objetos
            #endregion

            #region Constantes
            //const double pi = 3.1415;
            //const string nome = "Lucas";
            #endregion

            #region Enumeração
            Notas mediaAlunos = Notas.Media;
            Console.Write(Notas.Media);
         
            #endregion

            #region Struct
            Pessoa p1 = new Pessoa();
            p1.nome = "Lucas";
            p1.idade = 19;
            p1.altura = 1.80;
            p1.sexo = 'M';


            Pessoa p2 = new Pessoa()
            {
                nome = "João",
                idade = 9,
                altura = 1.65,
                sexo = 'M'

            };
            #endregion

            





        }
    }
}
